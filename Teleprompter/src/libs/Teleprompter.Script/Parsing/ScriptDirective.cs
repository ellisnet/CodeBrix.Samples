namespace Teleprompter.Script.Parsing;

/// <summary>One valid directive: what it does and its whole-number value.</summary>
public sealed class ScriptDirective
{
    /// <summary>Creates a directive.</summary>
    /// <param name="kind">Which directive it is.</param>
    /// <param name="value">Its value, already checked against the directive's range.</param>
    public ScriptDirective(DirectiveKind kind, int value)
    {
        Kind = kind;
        Value = value;
    }

    /// <summary>Which directive it is.</summary>
    public DirectiveKind Kind { get; }

    /// <summary>The directive's value: a level from 1 to 10, or a number of seconds of at least 1.</summary>
    public int Value { get; }

    /// <summary>The directive as it would be written in a script, for example <c>[Pause:4]</c>.</summary>
    public override string ToString() => $"[{Kind}:{Value}]";
}
