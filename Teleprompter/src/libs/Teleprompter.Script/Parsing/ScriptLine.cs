namespace Teleprompter.Script.Parsing;

/// <summary>
/// One line of a parsed script: either text to show (possibly blank) or a directive. Directive
/// lines are never shown; they mark the point in the text where the directive takes effect.
/// </summary>
public sealed class ScriptLine
{
    private ScriptLine(int lineNumber, string text, int fontLevel, ScriptDirective directive)
    {
        LineNumber = lineNumber;
        Text = text;
        FontLevel = fontLevel;
        Directive = directive;
    }

    /// <summary>Creates a line of text to show.</summary>
    /// <param name="lineNumber">The 1-based line number in the pasted text.</param>
    /// <param name="text">The text, with trailing white space removed; empty for a blank line.</param>
    /// <param name="fontLevel">The font size level (1 to 10) in effect for this line.</param>
    public static ScriptLine ForText(int lineNumber, string text, int fontLevel) =>
        new(lineNumber, text ?? string.Empty, fontLevel, null);

    /// <summary>Creates a directive line.</summary>
    /// <param name="lineNumber">The 1-based line number in the pasted text.</param>
    /// <param name="directive">The directive the line carries.</param>
    /// <param name="fontLevel">The font size level (1 to 10) in effect after this line.</param>
    public static ScriptLine ForDirective(int lineNumber, ScriptDirective directive, int fontLevel) =>
        new(lineNumber, string.Empty, fontLevel, directive);

    /// <summary>The 1-based line number in the pasted text.</summary>
    public int LineNumber { get; }

    /// <summary>The text to show; empty for a blank line and for a directive line.</summary>
    public string Text { get; }

    /// <summary>
    /// The font size level (1 to 10) for this line: the level of the last <c>[Fontsize]</c> above it,
    /// or the default. For a <c>[Fontsize]</c> line it is that line's own new level.
    /// </summary>
    public int FontLevel { get; }

    /// <summary>The directive this line carries, or null for a line of text.</summary>
    public ScriptDirective Directive { get; }

    /// <summary>Whether this line is a directive rather than text.</summary>
    public bool IsDirective => Directive != null;

    /// <summary>Whether this is a text line with nothing visible on it (kept as spacing).</summary>
    public bool IsBlank => Directive == null && string.IsNullOrWhiteSpace(Text);
}
