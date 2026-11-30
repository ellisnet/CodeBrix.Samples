using Android.App;
using Android.OS;
using CodeBrix.Android.UI.Hosting;

namespace Teleprompter;

/// <summary>
/// The launcher activity that shows the app's XAML window. HandledConfigurationChanges keeps the
/// activity alive when the window is resized, docked, rotated or switched to dark mode.
/// </summary>
[Activity(
    Label = "Teleprompter",
    MainLauncher = true,
    Theme = "@style/Theme.Material3.DayNight.NoActionBar",
    ConfigurationChanges = CodeBrixActivity.HandledConfigurationChanges)]
public class MainActivity : CodeBrixActivity
{
    /// <summary>The activity showing the window, for <see cref="AndroidPrompterDisplay"/>; null while there is none.</summary>
    internal static MainActivity Current { get; private set; }

    protected override void OnCreate(Bundle savedInstanceState)
    {
        Current = this;
        base.OnCreate(savedInstanceState);
    }

    protected override void OnResume()
    {
        Current = this;
        base.OnResume();

        //Android shows the bars again when an app comes back to the front, so the prompter hides them again
        AndroidPrompterDisplay.Reapply(this);
    }

    protected override void OnDestroy()
    {
        if (ReferenceEquals(Current, this)) { Current = null; }
        base.OnDestroy();
    }
}
