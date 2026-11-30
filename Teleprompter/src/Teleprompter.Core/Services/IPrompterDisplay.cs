namespace Teleprompter.Services;

/// <summary>
/// What a head does to the display while the prompter runs. On Android the head keeps the
/// screen awake and hides the status and navigation bars; the desktop heads, whose prompter is an
/// ordinary sizeable window, use <see cref="NullPrompterDisplay"/>.
/// </summary>
public interface IPrompterDisplay
{
    /// <summary>Called when the prompter view appears.</summary>
    void EnterPrompter();

    /// <summary>Called when the prompter view goes back to the editor.</summary>
    void ExitPrompter();
}
