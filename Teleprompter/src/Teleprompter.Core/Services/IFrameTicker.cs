using System;

namespace Teleprompter.Services;

/// <summary>
/// Calls back once per display frame with the time since the previous frame. The view model
/// drives playback from it; the tests replace it with one they step by hand.
/// </summary>
public interface IFrameTicker
{
    /// <summary>Whether the ticker is calling back.</summary>
    bool IsRunning { get; }

    /// <summary>Starts calling back once per frame (the first call reports no elapsed time).</summary>
    /// <param name="onFrame">Called on the UI thread with the time since the previous frame.</param>
    void Start(Action<TimeSpan> onFrame);

    /// <summary>Stops calling back. Safe to call when not running.</summary>
    void Stop();
}
