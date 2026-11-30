using SilverAssertions;
using Teleprompter.Script.Playback;
using Xunit;

namespace Teleprompter.Script.Tests;

public class PrompterScaleTests
{
    [Fact]
    public void FontShare_runs_from_the_smallest_to_the_largest_share()
    {
        //Assert
        PrompterScale.FontShare(1).Should().BeApproximately(PrompterScale.SmallestFontShare, 1e-12);
        PrompterScale.FontShare(10).Should().BeApproximately(PrompterScale.LargestFontShare, 1e-12);
    }

    [Fact]
    public void FontShare_grows_with_every_level()
    {
        //Assert
        for (var level = 2; level <= 10; level++)
        {
            PrompterScale.FontShare(level).Should().BeGreaterThan(PrompterScale.FontShare(level - 1));
        }
    }

    [Fact]
    public void FontShare_clamps_levels_outside_the_range()
    {
        //Assert
        PrompterScale.FontShare(0).Should().Be(PrompterScale.FontShare(1));
        PrompterScale.FontShare(42).Should().Be(PrompterScale.FontShare(10));
    }

    [Fact]
    public void FontPixels_follows_the_screen_height() =>
        PrompterScale.FontPixels(5, 2000).Should().BeApproximately(2 * PrompterScale.FontPixels(5, 1000), 1e-9);

    [Fact]
    public void FontPixels_is_zero_for_a_negative_height() =>
        PrompterScale.FontPixels(5, -10).Should().Be(0);

    [Fact]
    public void LineHeight_is_the_font_size_times_the_line_height_factor() =>
        PrompterScale.LineHeight(7, 800).Should().BeApproximately(PrompterScale.FontPixels(7, 800) * PrompterScale.LineHeightFactor, 1e-9);

    [Fact]
    public void LinesPerSecond_runs_from_slowest_to_fastest()
    {
        //Assert
        PrompterScale.LinesPerSecond(1).Should().BeApproximately(PrompterScale.SlowestLinesPerSecond, 1e-12);
        PrompterScale.LinesPerSecond(10).Should().BeApproximately(PrompterScale.FastestLinesPerSecond, 1e-12);
        for (var level = 2; level <= 10; level++)
        {
            PrompterScale.LinesPerSecond(level).Should().BeGreaterThan(PrompterScale.LinesPerSecond(level - 1));
        }
    }

    [Fact]
    public void PixelsPerSecond_is_lines_per_second_times_the_line_height() =>
        PrompterScale.PixelsPerSecond(3, 8, 900).Should().BeApproximately(
            PrompterScale.LinesPerSecond(3) * PrompterScale.LineHeight(8, 900), 1e-9);
}
