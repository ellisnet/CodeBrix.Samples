namespace Teleprompter.Script.Parsing;

/// <summary>One problem with a directive line, reported before scrolling is allowed to start.</summary>
public sealed class ScriptError
{
    /// <summary>Creates an error.</summary>
    /// <param name="lineNumber">The 1-based line number in the pasted text.</param>
    /// <param name="lineText">The offending line, trimmed.</param>
    /// <param name="message">What is wrong, as one sentence.</param>
    public ScriptError(int lineNumber, string lineText, string message)
    {
        LineNumber = lineNumber;
        LineText = lineText ?? string.Empty;
        Message = message ?? string.Empty;
    }

    /// <summary>The 1-based line number in the pasted text.</summary>
    public int LineNumber { get; }

    /// <summary>The offending line, trimmed.</summary>
    public string LineText { get; }

    /// <summary>What is wrong, as one sentence.</summary>
    public string Message { get; }

    /// <summary>The error as the editor shows it, for example <c>Line 12: [Speed:14]: Speed must be a whole number from 1 to 10.</c></summary>
    public override string ToString() => $"Line {LineNumber}: {LineText}: {Message}";
}
