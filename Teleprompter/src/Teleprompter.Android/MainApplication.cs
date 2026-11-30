using System;
using Android.App;
using Android.Runtime;
using CodeBrix.Android.UI.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Teleprompter.Services;

namespace Teleprompter;

/// <summary>
/// The Android application. CodeBrixApplication sets up logging (logcat) and the Android
/// implementation of CodeBrix.Platform; the first activity then starts the shared App
/// (App.xaml.cs runs unchanged: OnLaunched, Window, Frame navigation).
/// </summary>
[Application]
public class MainApplication : CodeBrixApplication
{
    public MainApplication(IntPtr handle, JniHandleOwnership transfer)
        : base(handle, transfer)
    {
        //The soft keyboard pans the window by default (SoftInputAdjust.Pan); the editor's text box fills
        //  the page, so the page is laid out again above the keyboard instead and the caret stays in view
        SoftInputAdjust = SoftInputAdjust.Resize;
    }

    //The only Android-specific service: keep the screen awake and hide the system bars while prompting
    protected override Microsoft.UI.Xaml.Application CreateApp() =>
        new App(services => services.AddSingleton<IPrompterDisplay, AndroidPrompterDisplay>());
}
