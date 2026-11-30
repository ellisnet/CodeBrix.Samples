using System.Collections.Generic;

namespace Teleprompter.Script.Parsing;

/// <summary>What <see cref="ScriptParser.Parse"/> found: every line, and every problem with a directive.</summary>
public sealed class ScriptParseResult
{
    /// <summary>Creates a result.</summary>
    /// <param name="lines">Every line of the script, in order.</param>
    /// <param name="errors">Every directive problem, in line order; empty when the script is valid.</param>
    public ScriptParseResult(IReadOnlyList<ScriptLine> lines, IReadOnlyList<ScriptError> errors)
    {
        Lines = lines ?? [];
        Errors = errors ?? [];
    }

    /// <summary>Every line of the script, in order: text lines (blank ones included) and directive lines.</summary>
    public IReadOnlyList<ScriptLine> Lines { get; }

    /// <summary>Every directive problem, in line order; empty when the script is valid.</summary>
    public IReadOnlyList<ScriptError> Errors { get; }

    /// <summary>Whether the script has no directive problems, so it may be played.</summary>
    public bool IsValid => Errors.Count == 0;
}
