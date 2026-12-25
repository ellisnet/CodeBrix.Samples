using System;
using System.Linq;
using System.Threading.Tasks;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.PlayTest;
using CodeBrix.Samples.PlayTests;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using SilverAssertions;
using Teleprompter.Script.Playback;
using Teleprompter.ViewModels;
using Teleprompter.Views;
using Xunit;

namespace Teleprompter.PlayTests;

public sealed class ApplicationTests(AppFixture fixture) : SampleTest<AppFixture, MainPage>(fixture)
{
    private const string LongLine =
        "This line is deliberately long enough that it has to wrap onto several lines across the prompter, whatever the window's width.";

    private Locator Script => Page.GetByTestId("ScriptText");
    private Locator Start => Page.GetByTestId("Start");
    private Locator Back => Page.GetByTestId("Back");
    private Locator Errors => Page.GetByTestId("ErrorText");
    private Locator Countdown => Page.GetByTestId("Countdown");

    // Pastes a script and presses Start; the prompter (when Start accepts it) is shown and laid out.
    private async Task StartAsync(string script)
    {
        await Script.FillAsync(script);
        await Start.ClickAsync();
    }

    private async Task StartPrompterAsync(string script)
    {
        await StartAsync(script);
        await Expect(Back).ToBeVisibleAsync();
        await StepAsync(0);
        (await Page.EvaluateAsync(() => Fixture.Model.Phase)).Should().NotBe(PrompterPhase.WaitingForLayout);
    }

    // One frame of the given length (the view model caps a frame at MainViewModel.LongestFrame).
    private Task FrameAsync(double seconds) => Page.EvaluateAsync(() =>
    {
        Fixture.Ticker.Step(TimeSpan.FromSeconds(seconds));
        return true;
    });

    // Lets the given time pass in frames of at most a fifth of a second.
    private async Task StepAsync(double seconds)
    {
        do
        {
            var frame = Math.Min(seconds, 0.2);
            await FrameAsync(frame);
            seconds -= frame;
        }
        while (seconds > 1e-9);
    }

    // Steps frame by frame (at most one long frame's worth each) until playback reaches a phase.
    private async Task StepUntilAsync(PrompterPhase phase, double frameSeconds = 0.05)
    {
        for (var i = 0; i < 20_000; i++)
        {
            if (await Page.EvaluateAsync(() => Fixture.Model.Phase) == phase) { return; }
            await StepAsync(frameSeconds);
        }

        throw new TimeoutException($"Playback never reached {phase}.");
    }

    private Task<double> ContentTopAsync() => Page.EvaluateAsync(() => Fixture.Model.ContentTop);

    [Fact]
    public async Task Editor_shows_an_empty_text_box_and_start_needs_text()
    {
        await Expect(Script).ToBeVisibleAsync();
        await Expect(Script).ToHaveTextAsync("");
        await Expect(Start).ToBeDisabledAsync();
        await Expect(Errors).ToBeHiddenAsync();
        await Expect(Back).ToBeHiddenAsync();

        await Script.FillAsync("Hello");
        await Expect(Start).ToBeEnabledAsync();
        await Script.FillAsync("   ");
        await Expect(Start).ToBeDisabledAsync();
    }

    [Fact]
    public async Task Start_with_bad_directives_lists_every_problem_and_does_not_scroll()
    {
        await StartAsync("Hello\n[Speed:14]\n[Speeed:5]\nWorld\n[pause : 0]\n[Countdown]\nNow [Pause:3] is just text");

        await Expect(Errors).ToBeVisibleAsync();
        await Expect(Errors).ToHaveTextAsync(string.Join(Environment.NewLine,
            MainViewModel.ErrorHeading,
            "Line 2: [Speed:14]: Speed must be a whole number from 1 to 10.",
            "Line 3: [Speeed:5]: \"Speeed\" is not a directive; the directives are Fontsize, Speed, Pause and Countdown.",
            "Line 5: [pause : 0]: Pause must be a whole number of seconds, 1 or more.",
            "Line 6: [Countdown]: Countdown needs a value, for example [Countdown:10]."));
        await Expect(Back).ToBeHiddenAsync();
        await Expect(Script).ToBeVisibleAsync();
        (await Page.EvaluateAsync(() => Fixture.Model.IsPrompting)).Should().BeFalse();
        Fixture.Ticker.IsRunning.Should().BeFalse();
        Fixture.Display.EnterCount.Should().Be(0);
    }

    [Fact]
    public async Task Fixing_the_directives_clears_the_list_and_starts_the_prompter()
    {
        await StartAsync("Hello\n[Speed:14]");
        await Expect(Errors).ToBeVisibleAsync();

        await StartPrompterAsync("Hello\n[Speed:4]");
        await Expect(Errors).ToBeHiddenAsync();
        await Expect(Script).ToBeHiddenAsync();
        Fixture.Ticker.IsRunning.Should().BeTrue();
        Fixture.Display.EnterCount.Should().Be(1);
    }

    [Fact]
    public async Task Prompter_starts_black_with_the_text_just_below_the_bottom_edge()
    {
        await StartPrompterAsync("Hello\nWorld");

        var height = await Page.EvaluateAsync(() => Fixture.Surface.ActualHeight);
        (await ContentTopAsync()).Should().BeApproximately(height, 0.001);
        (await Page.EvaluateAsync(() => Fixture.TextShift.Y)).Should().BeApproximately(height, 0.001);

        //Nothing but black (and the back arrow in its corner) until the text arrives
        using var bitmap = SKBitmap.Decode(await Page.ScreenshotAsync());
        LitShare(bitmap, 0.2, 0.2, 0.8, 0.95).Should().Be(0);
        await SnapshotAsync("Teleprompter-start");
    }

    [Fact]
    public async Task Text_scrolls_up_as_frames_pass()
    {
        await StartPrompterAsync("Hello\nWorld");
        var start = await ContentTopAsync();

        await StepAsync(0.2);
        await StepAsync(0.2);
        var after = await ContentTopAsync();
        var speed = await Page.EvaluateAsync(() => Fixture.Model.Timeline.PixelsPerSecond);

        after.Should().BeApproximately(start - 0.4 * speed, 0.001);
        (await Page.EvaluateAsync(() => Fixture.TextShift.Y)).Should().BeApproximately(after, 0.001);
    }

    [Fact]
    public async Task A_long_frame_is_capped_so_a_stall_does_not_jump_the_text()
    {
        await StartPrompterAsync("Hello");
        var start = await ContentTopAsync();
        var speed = await Page.EvaluateAsync(() => Fixture.Model.Timeline.PixelsPerSecond);

        await FrameAsync(5);

        (await ContentTopAsync()).Should().BeApproximately(start - speed * MainViewModel.LongestFrame.TotalSeconds, 0.001);
    }

    [Fact]
    public async Task Countdown_hides_the_text_and_shows_each_number_for_a_second()
    {
        await StartPrompterAsync("[Countdown:3]\nHello");

        await Expect(Countdown).ToHaveTextAsync("3");
        await Expect(Countdown).ToBeVisibleAsync();
        (await Page.EvaluateAsync(() => Fixture.TextCanvas.Visibility)).Should().Be(Visibility.Collapsed);
        using (var bitmap = SKBitmap.Decode(await Page.ScreenshotAsync()))
        {
            //A large white number in the middle of the black screen
            LitShare(bitmap, 0.3, 0.25, 0.7, 0.75).Should().BeGreaterThan(0.02);
        }
        await SnapshotAsync("Teleprompter-countdown");

        await StepAsync(0.99);
        await Expect(Countdown).ToHaveTextAsync("3");
        await StepAsync(0.02);
        await Expect(Countdown).ToHaveTextAsync("2");
        await StepAsync(1);
        await Expect(Countdown).ToHaveTextAsync("1");
        (await ContentTopAsync()).Should().BeApproximately(await Page.EvaluateAsync(() => Fixture.Surface.ActualHeight), 0.001);

        await StepAsync(1);
        await Expect(Countdown).ToBeHiddenAsync();
        (await Page.EvaluateAsync(() => Fixture.TextCanvas.Visibility)).Should().Be(Visibility.Visible);
        (await Page.EvaluateAsync(() => Fixture.Model.Phase)).Should().Be(PrompterPhase.Scrolling);
    }

    [Fact]
    public async Task Pause_stops_the_text_when_its_line_reaches_the_middle()
    {
        await StartPrompterAsync("One\nTwo\n[Pause:2]\nThree");

        await StepUntilAsync(PrompterPhase.Paused);
        var held = await ContentTopAsync();
        var height = await Page.EvaluateAsync(() => Fixture.Surface.ActualHeight);

        //The directive sits below the two lines above it; that point is now on the middle line
        var twoLines = await Page.EvaluateAsync(() =>
            Fixture.TextPanel.Children.Take(2).Sum(child => child.DesiredSize.Height));
        (held + twoLines).Should().BeApproximately(height / 2, 0.5);

        await StepAsync(0.25);
        await StepAsync(0.25);
        await StepAsync(0.25);
        (await ContentTopAsync()).Should().Be(held);
        (await Page.EvaluateAsync(() => Fixture.Model.Phase)).Should().Be(PrompterPhase.Paused);

        await StepUntilAsync(PrompterPhase.Scrolling, 0.25);
        await StepAsync(0.25);
        (await ContentTopAsync()).Should().BeLessThan(held);
    }

    [Fact]
    public async Task Fontsize_sets_the_size_of_the_lines_after_it_from_the_screen_height()
    {
        await StartPrompterAsync("Default\n[Fontsize:1]\nSmall\n[FONTSIZE: 10]\nLarge");

        var height = await Page.EvaluateAsync(() => Fixture.Surface.ActualHeight);
        var sizes = await Page.EvaluateAsync(() =>
            Fixture.TextPanel.Children.OfType<TextBlock>().Select(text => text.FontSize).ToArray());

        sizes.Should().HaveCount(3);
        sizes[0].Should().BeApproximately(PrompterScale.FontPixels(5, height), 0.001);
        sizes[1].Should().BeApproximately(PrompterScale.FontPixels(1, height), 0.001);
        sizes[2].Should().BeApproximately(PrompterScale.FontPixels(10, height), 0.001);
        (await Page.EvaluateAsync(() => Fixture.TextPanel.Children.OfType<TextBlock>().First().Foreground is Microsoft.UI.Xaml.Media.SolidColorBrush { Color: var c } && c == Microsoft.UI.Colors.White))
            .Should().BeTrue();
    }

    [Fact]
    public async Task Long_lines_wrap_to_the_width_of_the_screen()
    {
        await StartPrompterAsync(LongLine);

        var width = await Page.EvaluateAsync(() => Fixture.Surface.ActualWidth);
        var block = await Page.EvaluateAsync(() =>
        {
            var text = Fixture.TextPanel.Children.OfType<TextBlock>().Single();
            return new[] { text.DesiredSize.Width, text.DesiredSize.Height, text.LineHeight };
        });

        block[0].Should().BeLessThanOrEqualTo(width);
        block[1].Should().BeGreaterThanOrEqualTo(2 * block[2] - 0.5);
    }

    [Fact]
    public async Task Lines_are_centred_across_the_screen()
    {
        await StartPrompterAsync("Short\n" + LongLine);

        var width = await Page.EvaluateAsync(() => Fixture.Surface.ActualWidth);
        (await Page.EvaluateAsync(() => Fixture.TextPanel.Children.OfType<TextBlock>().All(text => text.TextAlignment == TextAlignment.Center)))
            .Should().BeTrue();

        //The short line's ink sits in the middle: as much black to its left as to its right
        await StepUntilTextReachesMiddleAsync();
        var band = await Page.EvaluateAsync(() =>
        {
            var first = Fixture.TextPanel.Children.OfType<TextBlock>().First();
            return new[] { Fixture.Model.ContentTop, Fixture.Model.ContentTop + first.DesiredSize.Height, Fixture.Surface.ActualHeight };
        });
        using var bitmap = SKBitmap.Decode(await Page.ScreenshotAsync());
        var scale = bitmap.Height / band[2];
        var (left, right) = InkExtent(bitmap, (int)(band[0] * scale), (int)(band[1] * scale));
        right.Should().BeGreaterThan(left, "the short line is on screen");
        (right - left).Should().BeLessThan(bitmap.Width / 2, "only the short line is measured");
        (bitmap.Width - 1 - right).Should().BeInRange(left - bitmap.Width / 50, left + bitmap.Width / 50);
        width.Should().BeGreaterThan(0);
    }

    // Scrolls until the top of the text has reached the middle line.
    private async Task StepUntilTextReachesMiddleAsync()
    {
        var height = await Page.EvaluateAsync(() => Fixture.Surface.ActualHeight);
        while (await ContentTopAsync() > height / 2) { await StepAsync(0.2); }
    }

    // The leftmost and rightmost lit columns in a band of rows.
    private static (int Left, int Right) InkExtent(SKBitmap bitmap, int top, int bottom)
    {
        int left = bitmap.Width, right = -1;
        for (var y = Math.Max(0, top); y < Math.Min(bitmap.Height, bottom); y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.Red + pixel.Green + pixel.Blue <= 3 * 60) { continue; }
                left = Math.Min(left, x);
                right = Math.Max(right, x);
            }
        }

        return (left, right);
    }

    [Fact]
    public async Task Directive_lines_are_not_shown_and_blank_lines_keep_their_space()
    {
        await StartPrompterAsync("First\n\n[Speed:3]\nNow [Pause:3] is shown\nLast");

        var texts = await Page.EvaluateAsync(() =>
            Fixture.TextPanel.Children.OfType<TextBlock>().Select(text => text.Text).ToArray());
        texts.Should().Equal("First", "Now [Pause:3] is shown", "Last");

        var heights = await Page.EvaluateAsync(() =>
            Fixture.TextPanel.Children.Select(child => child.DesiredSize.Height).ToArray());
        heights[1].Should().BeApproximately(heights[0], 0.5);
        heights[2].Should().Be(0);
    }

    [Fact]
    public async Task The_back_arrow_returns_to_the_editor_with_the_text_kept()
    {
        const string script = "[Countdown:5]\nHello";
        await StartPrompterAsync(script);
        await Expect(Countdown).ToBeVisibleAsync();

        //The arrow works during a countdown too
        await Back.ClickAsync();

        await Expect(Script).ToBeVisibleAsync();
        await Expect(Script).ToHaveTextAsync(script);
        await Expect(Back).ToBeHiddenAsync();
        Fixture.Ticker.IsRunning.Should().BeFalse();
        Fixture.Display.ExitCount.Should().Be(1);
        (await Page.EvaluateAsync(() => Fixture.TextPanel.Children.Count)).Should().Be(0);
    }

    [Fact]
    public async Task Escape_returns_to_the_editor()
    {
        await StartPrompterAsync("Hello");

        await Page.Keyboard.PressAsync("Escape");

        await Expect(Script).ToBeVisibleAsync();
        (await Page.EvaluateAsync(() => Fixture.Model.IsPrompting)).Should().BeFalse();
        Fixture.Ticker.IsRunning.Should().BeFalse();
    }

    [Fact]
    public async Task Starting_again_after_going_back_starts_from_the_beginning()
    {
        await StartPrompterAsync("Hello");
        await StepAsync(0.25);
        await Back.ClickAsync();
        await Expect(Script).ToBeVisibleAsync();

        await StartPrompterAsync("Hello again");

        (await ContentTopAsync()).Should().BeApproximately(await Page.EvaluateAsync(() => Fixture.Surface.ActualHeight), 0.001);
        Fixture.Display.EnterCount.Should().Be(2);
    }

    [Fact]
    public async Task After_the_last_line_the_screen_stays_black()
    {
        await StartPrompterAsync("[Speed:10]\nShort");

        await StepUntilAsync(PrompterPhase.Finished, 0.25);

        Fixture.Ticker.IsRunning.Should().BeFalse();
        await Expect(Back).ToBeVisibleAsync();
        using var bitmap = SKBitmap.Decode(await Page.ScreenshotAsync());
        LitShare(bitmap, 0.1, 0.1, 0.9, 0.9).Should().Be(0);
    }

    [Fact]
    [PlayTestOrientation(ScreenOrientation.Portrait)]
    public async Task Portrait_text_size_follows_the_taller_screen_and_wraps_to_its_width()
    {
        await StartPrompterAsync(LongLine + "\n[Countdown:2]\nAfter");

        var size = await Page.EvaluateAsync(() => new[] { Fixture.Surface.ActualWidth, Fixture.Surface.ActualHeight });
        size[1].Should().BeGreaterThan(size[0]);
        var font = await Page.EvaluateAsync(() => Fixture.TextPanel.Children.OfType<TextBlock>().First().FontSize);
        font.Should().BeApproximately(PrompterScale.FontPixels(5, size[1]), 0.001);

        await StepAsync(3);
        await SnapshotAsync("Teleprompter-portrait");
    }

    // The share of pixels in a region (as fractions of the screenshot) that are not near black.
    private static double LitShare(SKBitmap bitmap, double left, double top, double right, double bottom)
    {
        int x0 = (int)(bitmap.Width * left), x1 = (int)(bitmap.Width * right);
        int y0 = (int)(bitmap.Height * top), y1 = (int)(bitmap.Height * bottom);
        var lit = 0;
        for (var y = y0; y < y1; y++)
        {
            for (var x = x0; x < x1; x++)
            {
                var pixel = bitmap.GetPixel(x, y);
                if (pixel.Red + pixel.Green + pixel.Blue > 3 * 60) { lit++; }
            }
        }

        return (double)lit / ((x1 - x0) * (y1 - y0));
    }
}
