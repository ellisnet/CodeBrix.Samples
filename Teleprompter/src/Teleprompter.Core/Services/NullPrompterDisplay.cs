namespace Teleprompter.Services;

/// <summary>The desktop heads' <see cref="IPrompterDisplay"/>: the window is left as it is.</summary>
public sealed class NullPrompterDisplay : IPrompterDisplay
{
    /// <inheritdoc />
    public void EnterPrompter() { }

    /// <inheritdoc />
    public void ExitPrompter() { }
}
