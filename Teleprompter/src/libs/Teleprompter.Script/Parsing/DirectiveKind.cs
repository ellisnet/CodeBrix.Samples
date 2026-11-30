namespace Teleprompter.Script.Parsing;

/// <summary>The four directives a script line can carry.</summary>
public enum DirectiveKind
{
    /// <summary><c>[Fontsize:N]</c> - the text size, 1 (smallest) to 10 (largest), from this line on.</summary>
    Fontsize,

    /// <summary><c>[Speed:N]</c> - the scrolling speed, 1 (slowest) to 10 (fastest), from this line on.</summary>
    Speed,

    /// <summary><c>[Pause:N]</c> - stop scrolling for N seconds (N at least 1).</summary>
    Pause,

    /// <summary><c>[Countdown:N]</c> - hide the text and count N, N-1 ... 1 down, one second each (N at least 1).</summary>
    Countdown,
}
