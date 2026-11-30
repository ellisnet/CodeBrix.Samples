namespace Teleprompter.Script.Playback;

/// <summary>What a <see cref="PrompterTimeline"/> is doing.</summary>
public enum PrompterPhase
{
    /// <summary>Waiting for the page to measure the text and report its layout.</summary>
    WaitingForLayout,

    /// <summary>The text is moving up the screen.</summary>
    Scrolling,

    /// <summary>A <c>[Pause]</c> is holding the text still.</summary>
    Paused,

    /// <summary>A <c>[Countdown]</c> has hidden the text and is counting down.</summary>
    Countdown,

    /// <summary>The last line has left the top of the screen; the screen stays black.</summary>
    Finished,
}
