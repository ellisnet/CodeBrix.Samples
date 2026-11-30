using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Teleprompter.Script.Parsing;

/// <summary>
/// Turns pasted teleprompter text into <see cref="ScriptLine"/>s and reports every directive
/// problem at once, so the user can fix them all before scrolling starts.
/// </summary>
/// <remarks>
/// A directive is a line that, once trimmed, is wholly in square brackets: <c>[Name:Value]</c>.
/// White space anywhere inside the brackets is ignored and the name is not case-sensitive, so
/// <c>[ speed : 6 ]</c> is <c>[Speed:6]</c>. Bracketed text that shares its line with anything else
/// is ordinary text to show. A bracketed line is reported as an error (rather than shown) when it
/// looks like an attempt at a directive: a known name with a bad or missing value, or any name made
/// only of letters followed by a colon (a misspelt <c>[Speeed:5]</c>). Anything else in brackets,
/// such as <c>[Applause]</c> or <c>[Scene 2: The Kitchen]</c>, is text.
/// </remarks>
public static class ScriptParser
{
    /// <summary>The font size level in effect before any <c>[Fontsize]</c> line.</summary>
    public const int DefaultFontLevel = 5;

    /// <summary>The speed level in effect before any <c>[Speed]</c> line.</summary>
    public const int DefaultSpeedLevel = 5;

    /// <summary>The smallest Fontsize and Speed level.</summary>
    public const int MinimumLevel = 1;

    /// <summary>The largest Fontsize and Speed level.</summary>
    public const int MaximumLevel = 10;

    /// <summary>Parses pasted text.</summary>
    /// <param name="text">The whole script; null is treated as empty.</param>
    /// <returns>Every line and every directive problem.</returns>
    public static ScriptParseResult Parse(string text)
    {
        var lines = new List<ScriptLine>();
        var errors = new List<ScriptError>();
        var fontLevel = DefaultFontLevel;

        var rawLines = (text ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        //A trailing newline at the very end of the paste is not a blank line of its own
        var count = rawLines.Length;
        if (count > 1 && rawLines[count - 1].Length == 0) { count--; }

        for (var i = 0; i < count; i++)
        {
            var lineNumber = i + 1;
            var raw = rawLines[i];

            switch (ClassifyLine(raw, out var directive, out var message))
            {
                case LineKind.Directive:
                    if (directive.Kind == DirectiveKind.Fontsize) { fontLevel = directive.Value; }
                    lines.Add(ScriptLine.ForDirective(lineNumber, directive, fontLevel));
                    break;

                case LineKind.Error:
                    errors.Add(new ScriptError(lineNumber, raw.Trim(), message));
                    break;

                default:
                    lines.Add(ScriptLine.ForText(lineNumber, raw.TrimEnd(), fontLevel));
                    break;
            }
        }

        return new ScriptParseResult(lines, errors);
    }

    private enum LineKind { Text, Directive, Error }

    private static LineKind ClassifyLine(string raw, out ScriptDirective directive, out string message)
    {
        directive = null;
        message = null;

        var trimmed = raw.Trim();
        if (trimmed.Length < 2 || trimmed[0] != '[' || trimmed[^1] != ']') { return LineKind.Text; }

        var inner = RemoveWhiteSpace(trimmed.Substring(1, trimmed.Length - 2));
        var colon = inner.IndexOf(':');
        var name = colon < 0 ? inner : inner.Substring(0, colon);
        var known = TryGetKind(name, out var kind);

        if (colon < 0)
        {
            //[Applause] is text; [Speed] is a directive with its value left out
            if (!known) { return LineKind.Text; }

            message = $"{kind} needs a value, for example {Example(kind)}.";
            return LineKind.Error;
        }

        if (!known)
        {
            //[Speeed:5] is a directive spelt wrongly; [Scene2:TheKitchen] (a name with digits) is text
            if (!IsAllLetters(name)) { return LineKind.Text; }

            message = $"\"{name}\" is not a directive; the directives are Fontsize, Speed, Pause and Countdown.";
            return LineKind.Error;
        }

        var valueText = inner.Substring(colon + 1);
        if (valueText.Length == 0)
        {
            message = $"{kind} needs a value, for example {Example(kind)}.";
            return LineKind.Error;
        }

        if (!TryParseValue(kind, valueText, out var value))
        {
            message = RangeMessage(kind);
            return LineKind.Error;
        }

        directive = new ScriptDirective(kind, value);
        return LineKind.Directive;
    }

    private static bool TryParseValue(DirectiveKind kind, string valueText, out int value)
    {
        //Digits only: no sign, no decimal point, no thousands separator
        if (!int.TryParse(valueText, NumberStyles.None, CultureInfo.InvariantCulture, out value)) { return false; }

        return IsLevel(kind)
            ? value >= MinimumLevel && value <= MaximumLevel
            : value >= 1;
    }

    private static bool IsLevel(DirectiveKind kind) => kind is DirectiveKind.Fontsize or DirectiveKind.Speed;

    private static string RangeMessage(DirectiveKind kind) => IsLevel(kind)
        ? $"{kind} must be a whole number from {MinimumLevel} to {MaximumLevel}."
        : $"{kind} must be a whole number of seconds, 1 or more.";

    private static string Example(DirectiveKind kind) => kind switch
    {
        DirectiveKind.Fontsize => "[Fontsize:5]",
        DirectiveKind.Speed => "[Speed:5]",
        DirectiveKind.Pause => "[Pause:4]",
        _ => "[Countdown:10]",
    };

    private static bool TryGetKind(string name, out DirectiveKind kind)
    {
        foreach (var candidate in Enum.GetValues<DirectiveKind>())
        {
            if (string.Equals(name, candidate.ToString(), StringComparison.OrdinalIgnoreCase))
            {
                kind = candidate;
                return true;
            }
        }

        kind = default;
        return false;
    }

    private static bool IsAllLetters(string name)
    {
        if (name.Length == 0) { return false; }

        foreach (var c in name)
        {
            if (!char.IsLetter(c)) { return false; }
        }

        return true;
    }

    private static string RemoveWhiteSpace(string value)
    {
        var builder = new StringBuilder(value.Length);
        foreach (var c in value)
        {
            if (!char.IsWhiteSpace(c)) { builder.Append(c); }
        }

        return builder.ToString();
    }
}
