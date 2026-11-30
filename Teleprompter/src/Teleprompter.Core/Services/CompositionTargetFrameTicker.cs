using System;
using System.Diagnostics;
using Microsoft.UI.Xaml.Media;

namespace Teleprompter.Services;

/// <summary>
/// The frame ticker every head uses: <see cref="CompositionTarget.Rendering"/>, which the platform
/// raises once per display frame only while something subscribes, so a stopped prompter costs no frames.
/// </summary>
public sealed class CompositionTargetFrameTicker : IFrameTicker
{
    private readonly Stopwatch _clock = new();
    private Action<TimeSpan> _onFrame;
    private TimeSpan _last;

    /// <inheritdoc />
    public bool IsRunning => _onFrame != null;

    /// <inheritdoc />
    public void Start(Action<TimeSpan> onFrame)
    {
        ArgumentNullException.ThrowIfNull(onFrame);

        Stop();
        _onFrame = onFrame;
        _clock.Restart();
        _last = TimeSpan.Zero;
        CompositionTarget.Rendering += OnRendering;
    }

    /// <inheritdoc />
    public void Stop()
    {
        if (_onFrame == null) { return; }

        CompositionTarget.Rendering -= OnRendering;
        _onFrame = null;
        _clock.Stop();
    }

    private void OnRendering(object sender, object args)
    {
        var now = _clock.Elapsed;
        var elapsed = now - _last;
        _last = now;
        _onFrame?.Invoke(elapsed);
    }
}
