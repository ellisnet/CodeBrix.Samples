using System;
using System.Collections.Generic;
using SilverAssertions;
using Teleprompter.Script.Parsing;
using Teleprompter.Script.Playback;
using Xunit;

namespace Teleprompter.Script.Tests;

public class PrompterTimelineTests
{
    private const double Viewport = 1000;
    private const double LineHeight = 100;

    //Lays a script out as the page would, with every text line LineHeight tall and directives taking no room
    private static PrompterTimeline Start(string text, double viewport = Viewport, double lineHeight = LineHeight)
    {
        var timeline = new PrompterTimeline(ScriptParser.Parse(text));
        Layout(timeline, viewport, lineHeight);
        return timeline;
    }

    private static void Layout(PrompterTimeline timeline, double viewport, double lineHeight)
    {
        var tops = new List<double>();
        var y = 0.0;
        foreach (var line in timeline.Lines)
        {
            if (line.IsDirective) { tops.Add(y); }
            else { y += lineHeight; }
        }

        timeline.SetLayout(viewport, y, tops);
    }

    private static void Run(PrompterTimeline timeline, double seconds) => timeline.Advance(TimeSpan.FromSeconds(seconds));

    //Scrolls exactly to an offset (or until something stops the scrolling first) and returns the seconds it took
    private static double ScrollTo(PrompterTimeline timeline, double offset)
    {
        var seconds = 0.0;
        Run(timeline, 0);
        while (timeline.Phase == PrompterPhase.Scrolling && timeline.Offset < offset - 1e-9)
        {
            //A TimeSpan counts whole ticks, so round up: a marker on the way stops the scroll exactly anyway
            var step = TimeSpan.FromTicks((long)Math.Ceiling((offset - timeline.Offset) / timeline.PixelsPerSecond * TimeSpan.TicksPerSecond));
            timeline.Advance(step);
            seconds += step.TotalSeconds;
        }

        return seconds;
    }

    [Fact]
    public void a_script_with_errors_cannot_be_played() =>
        FluentActions.Invoking(() => new PrompterTimeline(ScriptParser.Parse("[Speed:99]")))
            .Should().Throw<ArgumentException>();

    [Fact]
    public void Phase_waits_for_the_first_layout()
    {
        //Arrange
        var timeline = new PrompterTimeline(ScriptParser.Parse("Hello"));

        //Act
        Run(timeline, 5);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.WaitingForLayout);
        timeline.Offset.Should().Be(0);
    }

    [Fact]
    public void SetLayout_starts_with_the_text_just_below_the_bottom_edge()
    {
        //Act
        var timeline = Start("Hello\nWorld");

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Scrolling);
        timeline.ContentTop.Should().Be(Viewport);
        timeline.ContentHeight.Should().Be(200);
    }

    [Fact]
    public void SetLayout_ignores_a_screen_with_no_height()
    {
        //Arrange
        var timeline = new PrompterTimeline(ScriptParser.Parse("Hello"));

        //Act
        timeline.SetLayout(0, 100, []);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.WaitingForLayout);
    }

    [Fact]
    public void SetLayout_needs_one_position_per_directive() =>
        FluentActions.Invoking(() => new PrompterTimeline(ScriptParser.Parse("[Pause:1]\nA")).SetLayout(100, 100, []))
            .Should().Throw<ArgumentException>();

    [Fact]
    public void Advance_scrolls_at_the_default_speed_in_lines_per_second()
    {
        //Arrange
        var timeline = Start("Hello");

        //Act
        Run(timeline, 2);

        //Assert
        var expected = 2 * PrompterScale.PixelsPerSecond(ScriptParser.DefaultSpeedLevel, ScriptParser.DefaultFontLevel, Viewport);
        timeline.Offset.Should().BeApproximately(expected, 1e-9);
        timeline.ContentTop.Should().BeApproximately(Viewport - expected, 1e-9);
    }

    [Fact]
    public void Advance_ignores_negative_time()
    {
        //Arrange
        var timeline = Start("Hello");

        //Act
        timeline.Advance(TimeSpan.FromSeconds(-3));

        //Assert
        timeline.Offset.Should().Be(0);
    }

    [Fact]
    public void Advance_finishes_once_the_last_line_has_left_the_top_and_stays_there()
    {
        //Arrange
        var timeline = Start("One\nTwo");

        //Act
        Run(timeline, 10_000);
        Run(timeline, 10);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Finished);
        timeline.Offset.Should().Be(Viewport + 200);
        timeline.ContentTop.Should().Be(-200);
    }

    [Fact]
    public void a_leading_countdown_starts_at_once_and_hides_the_text()
    {
        //Arrange
        var timeline = Start("[Countdown:3]\nHello");

        //Act
        Run(timeline, 0);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Countdown);
        timeline.CountdownNumber.Should().Be(3);
        timeline.IsTextVisible.Should().BeFalse();
        timeline.Offset.Should().Be(0);
    }

    [Fact]
    public void CountdownNumber_shows_each_number_for_one_whole_second()
    {
        //Arrange
        var timeline = Start("[Countdown:3]\nHello");

        //Act + Assert
        Run(timeline, 0.999);
        timeline.CountdownNumber.Should().Be(3);
        Run(timeline, 0.002);
        timeline.CountdownNumber.Should().Be(2);
        Run(timeline, 0.998);
        timeline.CountdownNumber.Should().Be(2);
        Run(timeline, 0.002);
        timeline.CountdownNumber.Should().Be(1);
        Run(timeline, 0.997);
        timeline.CountdownNumber.Should().Be(1);
        timeline.Offset.Should().Be(0);
    }

    [Fact]
    public void scrolling_resumes_after_a_countdown_with_the_time_left_over()
    {
        //Arrange
        var timeline = Start("[Countdown:2]\nHello");

        //Act
        Run(timeline, 2.5);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Scrolling);
        timeline.CountdownNumber.Should().Be(0);
        timeline.IsTextVisible.Should().BeTrue();
        timeline.Offset.Should().BeApproximately(0.5 * timeline.PixelsPerSecond, 1e-9);
    }

    [Fact]
    public void leading_directives_after_blank_lines_still_start_at_once()
    {
        //Arrange
        var timeline = Start("\n\n[Pause:2]\nHello");

        //Act
        Run(timeline, 0.5);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Paused);
        timeline.PauseSecondsRemaining.Should().BeApproximately(1.5, 1e-9);
    }

    [Fact]
    public void a_pause_waits_until_its_line_reaches_the_middle_of_the_screen()
    {
        //Arrange
        var timeline = Start("One\nTwo\n[Pause:4]\nThree");
        var trigger = 200 + Viewport / 2;

        //Act
        ScrollTo(timeline, trigger - 1);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Scrolling);
        timeline.TriggerOffset(0).Should().Be(trigger);

        //Act
        ScrollTo(timeline, trigger);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Paused);
        timeline.Offset.Should().Be(trigger);
    }

    [Fact]
    public void a_pause_holds_the_text_still_for_its_seconds()
    {
        //Arrange
        var timeline = Start("One\n[Pause:4]\nTwo");
        ScrollTo(timeline, timeline.TriggerOffset(0));
        var held = timeline.Offset;

        //Act
        Run(timeline, 3.9);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Paused);
        timeline.Offset.Should().Be(held);
        timeline.IsTextVisible.Should().BeTrue();

        //Act
        Run(timeline, 0.2);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Scrolling);
        timeline.Offset.Should().BeApproximately(held + 0.1 * timeline.PixelsPerSecond, 1e-4);
    }

    [Fact]
    public void one_long_frame_crosses_a_marker_exactly()
    {
        //Arrange
        var timeline = Start("One\n[Pause:3]\nTwo");
        var trigger = timeline.TriggerOffset(0);
        var secondsToTrigger = trigger / timeline.PixelsPerSecond;

        //Act
        Run(timeline, secondsToTrigger + 1);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Paused);
        timeline.Offset.Should().BeApproximately(trigger, 1e-9);
        timeline.PauseSecondsRemaining.Should().BeApproximately(2, 1e-6);
    }

    [Fact]
    public void consecutive_directives_run_one_after_the_other_in_order()
    {
        //Arrange
        var timeline = Start("One\n[Pause:2]\n[Countdown:3]\n[Speed:10]\nTwo");
        ScrollTo(timeline, timeline.TriggerOffset(0));

        //Assert: the pause first
        timeline.Phase.Should().Be(PrompterPhase.Paused);
        timeline.MarkersReached.Should().Be(1);

        //Act + Assert: then the countdown, with the text where the pause left it
        Run(timeline, 2.5);
        timeline.Phase.Should().Be(PrompterPhase.Countdown);
        timeline.CountdownNumber.Should().Be(3);
        timeline.MarkersReached.Should().Be(2);
        timeline.SpeedLevel.Should().Be(ScriptParser.DefaultSpeedLevel);

        //Act + Assert: then the speed change, and scrolling again
        Run(timeline, 2.6);
        timeline.Phase.Should().Be(PrompterPhase.Scrolling);
        timeline.MarkersReached.Should().Be(3);
        timeline.SpeedLevel.Should().Be(10);
    }

    [Fact]
    public void a_speed_directive_changes_the_speed_from_its_line_on()
    {
        //Arrange
        var timeline = Start("One\n[Speed:1]\nTwo\nThree");
        var normal = timeline.PixelsPerSecond;

        //Act
        ScrollTo(timeline, timeline.TriggerOffset(0));
        Run(timeline, 0.001);

        //Assert
        timeline.SpeedLevel.Should().Be(1);
        timeline.PixelsPerSecond.Should().BeLessThan(normal);
        timeline.PixelsPerSecond.Should().BeApproximately(PrompterScale.PixelsPerSecond(1, 5, Viewport), 1e-9);
    }

    [Fact]
    public void a_fontsize_directive_changes_the_size_the_speed_is_measured_in()
    {
        //Arrange
        var timeline = Start("[Speed:4]\nOne\n[Fontsize:10]\nTwo\nThree");
        Run(timeline, 0);
        var before = timeline.PixelsPerSecond;

        //Act
        ScrollTo(timeline, timeline.TriggerOffset(1));
        Run(timeline, 0.001);

        //Assert
        timeline.FontLevel.Should().Be(10);
        timeline.PixelsPerSecond.Should().BeApproximately(PrompterScale.PixelsPerSecond(4, 10, Viewport), 1e-9);
        timeline.PixelsPerSecond.Should().BeGreaterThan(before);
    }

    [Fact]
    public void trailing_directives_run_before_the_text_finishes()
    {
        //Arrange
        var timeline = Start("One\n[Pause:2]");

        //Act
        ScrollTo(timeline, timeline.TriggerOffset(0));

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Paused);

        //Act
        Run(timeline, 10_000);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Finished);
    }

    [Fact]
    public void a_script_of_only_directives_runs_them_and_finishes()
    {
        //Arrange
        var timeline = Start("[Countdown:1]\n[Pause:1]");

        //Act
        Run(timeline, 0.5);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Countdown);

        //Act
        Run(timeline, 1);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Paused);

        //Act
        Run(timeline, 10_000);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Finished);
    }

    [Fact]
    public void SetLayout_after_a_resize_keeps_the_same_text_on_the_middle_line()
    {
        //Arrange
        var timeline = Start("1\n2\n3\n4\n5\n6\n7\n8\n9\n10");
        ScrollTo(timeline, Viewport / 2 + 300);
        var shareOfText = (timeline.Offset - Viewport / 2) / timeline.ContentHeight;

        //Act: twice the height, so every line is twice as tall
        Layout(timeline, 2 * Viewport, 2 * LineHeight);

        //Assert
        timeline.ViewportHeight.Should().Be(2 * Viewport);
        ((timeline.Offset - Viewport) / timeline.ContentHeight).Should().BeApproximately(shareOfText, 1e-9);
        timeline.Phase.Should().Be(PrompterPhase.Scrolling);
    }

    [Fact]
    public void SetLayout_before_the_text_reaches_the_middle_keeps_the_share_of_the_screen_scrolled()
    {
        //Arrange
        var timeline = Start("Hello");
        ScrollTo(timeline, 200);
        var offset = timeline.Offset;

        //Act
        Layout(timeline, Viewport / 2, LineHeight / 2);

        //Assert
        timeline.Offset.Should().BeApproximately(offset / 2, 1e-9);
    }

    [Fact]
    public void SetLayout_after_finishing_stays_finished_below_the_new_end()
    {
        //Arrange
        var timeline = Start("Hello");
        Run(timeline, 10_000);

        //Act
        Layout(timeline, 500, 50);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Finished);
        timeline.Offset.Should().Be(timeline.EndOffset);
    }

    [Fact]
    public void SetLayout_keeps_a_running_pause()
    {
        //Arrange
        var timeline = Start("One\n[Pause:5]\nTwo");
        ScrollTo(timeline, timeline.TriggerOffset(0));
        Run(timeline, 1);

        //Act
        Layout(timeline, 800, 80);

        //Assert
        timeline.Phase.Should().Be(PrompterPhase.Paused);
        timeline.PauseSecondsRemaining.Should().BeApproximately(4, 1e-6);
        timeline.MarkersReached.Should().Be(1);
    }
}
