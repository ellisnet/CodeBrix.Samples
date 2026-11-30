using System;
using System.Threading.Tasks;
using CodeBrix.Samples.PlayTests;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Teleprompter.Services;
using Teleprompter.ViewModels;
using Teleprompter.Views;

namespace Teleprompter.PlayTests;

public sealed class AppFixture : SampleFixture<MainPage>
{
    // Time moves only when a test steps it, so a countdown or a pause can be checked to the frame.
    public ManualFrameTicker Ticker { get; } = new();
    public RecordingPrompterDisplay Display { get; } = new();

    public MainViewModel Model => (MainViewModel)View.DataContext;
    public PrompterView Prompter => (PrompterView)View.FindName("Prompter");
    public Grid Surface => (Grid)Prompter.FindName("Surface");
    public StackPanel TextPanel => (StackPanel)Prompter.FindName("TextPanel");
    public Canvas TextCanvas => (Canvas)Prompter.FindName("TextCanvas");
    public TranslateTransform TextShift => (TranslateTransform)TextPanel.RenderTransform;

    // The services are replaced at the application's DI boundary, before any view model exists.
    protected override Application CreateApplication() => new App(services =>
    {
        services.AddSingleton<IFrameTicker>(Ticker);
        services.AddSingleton<IPrompterDisplay>(Display);
    });

    protected override Task BeforeResetAsync()
    {
        Ticker.Stop();
        Display.Clear();
        return Task.CompletedTask;
    }
}

public sealed class ManualFrameTicker : IFrameTicker
{
    private Action<TimeSpan> _onFrame;

    public bool IsRunning => _onFrame != null;

    public void Start(Action<TimeSpan> onFrame) => _onFrame = onFrame;

    public void Stop() => _onFrame = null;

    // One frame of the given length, as CompositionTarget.Rendering would deliver it.
    public void Step(TimeSpan elapsed) => _onFrame?.Invoke(elapsed);
}

public sealed class RecordingPrompterDisplay : IPrompterDisplay
{
    public int EnterCount { get; private set; }
    public int ExitCount { get; private set; }

    public void EnterPrompter() => EnterCount++;

    public void ExitPrompter() => ExitCount++;

    public void Clear()
    {
        EnterCount = 0;
        ExitCount = 0;
    }
}
