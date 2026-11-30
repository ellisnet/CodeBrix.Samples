using System;

namespace Teleprompter.Script.Playback;

/// <summary>
/// The arithmetic that turns the 1-to-10 Fontsize and Speed levels into pixels. The text size
/// is a share of the screen height, so the same level shows about the same number of lines on a
/// phone and on a large monitor; the speed is measured in lines per second, so a level feels the
/// same at every text size and screen size.
/// </summary>
public static class PrompterScale
{
    /// <summary>The text size at Fontsize 1, as a share of the screen height.</summary>
    public const double SmallestFontShare = 0.035;

    /// <summary>The text size at Fontsize 10, as a share of the screen height.</summary>
    public const double LargestFontShare = 0.22;

    /// <summary>The height of a line of text, as a multiple of the text size.</summary>
    public const double LineHeightFactor = 1.25;

    /// <summary>Lines per second at Speed 1.</summary>
    public const double SlowestLinesPerSecond = 0.15;

    /// <summary>Lines per second at Speed 10.</summary>
    public const double FastestLinesPerSecond = 2.0;

    /// <summary>The text size for a level, as a share of the screen height (steps of equal ratio from 1 to 10).</summary>
    /// <param name="fontLevel">The Fontsize level; values outside 1 to 10 are clamped.</param>
    public static double FontShare(int fontLevel) => Step(fontLevel, SmallestFontShare, LargestFontShare);

    /// <summary>The text size in pixels for a level on a screen of the given height.</summary>
    /// <param name="fontLevel">The Fontsize level, 1 to 10.</param>
    /// <param name="viewportHeight">The height of the prompter screen, in pixels.</param>
    public static double FontPixels(int fontLevel, double viewportHeight) =>
        Math.Max(0, viewportHeight) * FontShare(fontLevel);

    /// <summary>The height of one line of text in pixels for a level on a screen of the given height.</summary>
    /// <param name="fontLevel">The Fontsize level, 1 to 10.</param>
    /// <param name="viewportHeight">The height of the prompter screen, in pixels.</param>
    public static double LineHeight(int fontLevel, double viewportHeight) =>
        FontPixels(fontLevel, viewportHeight) * LineHeightFactor;

    /// <summary>How many lines of text pass per second at a speed level (steps of equal ratio from 1 to 10).</summary>
    /// <param name="speedLevel">The Speed level; values outside 1 to 10 are clamped.</param>
    public static double LinesPerSecond(int speedLevel) => Step(speedLevel, SlowestLinesPerSecond, FastestLinesPerSecond);

    /// <summary>The scrolling speed in pixels per second.</summary>
    /// <param name="speedLevel">The Speed level, 1 to 10.</param>
    /// <param name="fontLevel">The Fontsize level the speed is measured in lines of.</param>
    /// <param name="viewportHeight">The height of the prompter screen, in pixels.</param>
    public static double PixelsPerSecond(int speedLevel, int fontLevel, double viewportHeight) =>
        LinesPerSecond(speedLevel) * LineHeight(fontLevel, viewportHeight);

    private static double Step(int level, double first, double last)
    {
        var clamped = Math.Clamp(level, 1, 10);
        return first * Math.Pow(last / first, (clamped - 1) / 9.0);
    }
}
