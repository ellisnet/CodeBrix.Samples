using Android.Views;
using Teleprompter.Services;

namespace Teleprompter;

/// <summary>
/// The Android head's <see cref="IPrompterDisplay"/>: while the prompter shows, the screen is kept
/// awake (a long script would otherwise outlast the screen timeout) and the status and navigation
/// bars are hidden, so the prompter has the whole screen. A swipe from the edge shows the bars for
/// a moment; Back returns to the editor, which gets both back.
/// </summary>
internal sealed class AndroidPrompterDisplay : IPrompterDisplay
{
    private static bool _isPrompting;

    /// <inheritdoc />
    public void EnterPrompter()
    {
        _isPrompting = true;
        Reapply(MainActivity.Current);
    }

    /// <inheritdoc />
    public void ExitPrompter()
    {
        _isPrompting = false;
        Reapply(MainActivity.Current);
    }

    /// <summary>Applies the prompter's display state to an activity's window.</summary>
    internal static void Reapply(MainActivity activity)
    {
        var window = activity?.Window;
        if (window == null) { return; }

        var controller = window.InsetsController;

        if (_isPrompting)
        {
            window.AddFlags(WindowManagerFlags.KeepScreenOn);
            if (controller != null)
            {
                controller.SystemBarsBehavior = (int)WindowInsetsControllerBehavior.ShowTransientBarsBySwipe;
                controller.Hide(WindowInsets.Type.SystemBars());
            }
        }
        else
        {
            window.ClearFlags(WindowManagerFlags.KeepScreenOn);
            controller?.Show(WindowInsets.Type.SystemBars());
        }
    }
}
