using System;
using System.Collections.Generic;
using System.Linq;
using Teleprompter.Script.Parsing;

namespace Teleprompter.Script.Playback;

/// <summary>
/// The playback of one valid script: how far the text has scrolled, and the Pause, Countdown,
/// Speed and Fontsize directives taking effect as their lines reach the middle of the screen.
/// </summary>
/// <remarks>
/// The timeline knows nothing about controls or clocks. The page lays the text out and reports,
/// through <see cref="SetLayout"/>, how tall the screen and the text are and where each directive
/// line sits; a frame source then calls <see cref="Advance"/> with the time since the last frame.
/// <para>
/// Scrolling starts with the first line just below the bottom edge. A directive takes effect
/// when its position in the text reaches a horizontal line across the middle of the screen,
/// except the directives above the first visible line, which take effect at once when playback
/// starts (so a script that opens with <c>[Countdown:5]</c> counts down straight away). Directives
/// on consecutive lines take effect one after the other, in order: a Pause or Countdown runs to
/// its end before the next directive is looked at.
/// </para>
/// </remarks>
public sealed class PrompterTimeline
{
    private readonly ScriptLine[] _markers;
    private readonly bool[] _isLeading;
    private double[] _markerTops = [];
    private int _nextMarker;
    private double _pauseRemaining;
    private double _countdownRemaining;

    /// <summary>Creates the playback of a script.</summary>
    /// <param name="script">A parsed script with no errors.</param>
    /// <exception cref="ArgumentException">The script has errors.</exception>
    public PrompterTimeline(ScriptParseResult script)
    {
        ArgumentNullException.ThrowIfNull(script);
        if (!script.IsValid) { throw new ArgumentException("A script with errors cannot be played.", nameof(script)); }

        Lines = script.Lines;
        _markers = Lines.Where(line => line.IsDirective).ToArray();
        _isLeading = new bool[_markers.Length];

        //A directive is "leading" when no visible text comes before it
        var seenText = false;
        var index = 0;
        foreach (var line in Lines)
        {
            if (line.IsDirective) { _isLeading[index++] = !seenText; }
            else if (!line.IsBlank) { seenText = true; }
        }
    }

    /// <summary>Every line of the script, in order.</summary>
    public IReadOnlyList<ScriptLine> Lines { get; }

    /// <summary>The directive lines, in order; <see cref="SetLayout"/> takes one position for each.</summary>
    public IReadOnlyList<ScriptLine> Markers => _markers;

    /// <summary>What the timeline is doing.</summary>
    public PrompterPhase Phase { get; private set; } = PrompterPhase.WaitingForLayout;

    /// <summary>The height of the prompter screen, in pixels; 0 until the first layout.</summary>
    public double ViewportHeight { get; private set; }

    /// <summary>The height of all the laid-out text, in pixels; 0 until the first layout.</summary>
    public double ContentHeight { get; private set; }

    /// <summary>How far the text has scrolled up, in pixels, since it started just below the bottom edge.</summary>
    public double Offset { get; private set; }

    /// <summary>Where the top of the text is on screen, in pixels from the top edge.</summary>
    public double ContentTop => ViewportHeight - Offset;

    /// <summary>The Speed level in effect.</summary>
    public int SpeedLevel { get; private set; } = ScriptParser.DefaultSpeedLevel;

    /// <summary>The Fontsize level the speed is measured in: that of the last <c>[Fontsize]</c> to reach the middle line.</summary>
    public int FontLevel { get; private set; } = ScriptParser.DefaultFontLevel;

    /// <summary>The number a countdown is showing (it shows each number for one whole second); 0 when no countdown is running.</summary>
    public int CountdownNumber => Phase == PrompterPhase.Countdown
        ? Math.Max(1, (int)Math.Ceiling(_countdownRemaining - 1e-9))
        : 0;

    /// <summary>The seconds left in the running pause; 0 when no pause is running.</summary>
    public double PauseSecondsRemaining => Phase == PrompterPhase.Paused ? _pauseRemaining : 0;

    /// <summary>Whether the text should be on screen: it is hidden while a countdown runs.</summary>
    public bool IsTextVisible => Phase != PrompterPhase.Countdown;

    /// <summary>How many directives have taken effect so far.</summary>
    public int MarkersReached => _nextMarker;

    /// <summary>The scrolling speed in pixels per second at the current Speed and Fontsize levels.</summary>
    public double PixelsPerSecond => PrompterScale.PixelsPerSecond(SpeedLevel, FontLevel, ViewportHeight);

    /// <summary>The offset at which the last line has left the top of the screen.</summary>
    public double EndOffset => ViewportHeight + ContentHeight;

    /// <summary>The offset at which the directive at <paramref name="markerIndex"/> takes effect.</summary>
    /// <param name="markerIndex">An index into <see cref="Markers"/>.</param>
    public double TriggerOffset(int markerIndex) => _isLeading[markerIndex]
        ? 0
        : _markerTops[markerIndex] + ViewportHeight / 2;

    /// <summary>
    /// Takes the measured layout: called once the text is laid out, and again whenever the screen
    /// is resized (the text size follows the screen height, so the text is laid out again). On a
    /// later call the text keeps its place: the same point in the text stays on the middle line.
    /// </summary>
    /// <param name="viewportHeight">The height of the prompter screen, in pixels (ignored unless greater than 0).</param>
    /// <param name="contentHeight">The height of all the laid-out text, in pixels.</param>
    /// <param name="markerTops">For each of <see cref="Markers"/>, in order, its distance from the top of the text, in pixels.</param>
    /// <exception cref="ArgumentException">The number of positions does not match the number of directives.</exception>
    public void SetLayout(double viewportHeight, double contentHeight, IReadOnlyList<double> markerTops)
    {
        ArgumentNullException.ThrowIfNull(markerTops);
        if (markerTops.Count != _markers.Length)
        {
            throw new ArgumentException($"Expected {_markers.Length} directive positions, got {markerTops.Count}.", nameof(markerTops));
        }
        if (!(viewportHeight > 0)) { return; }

        var oldViewport = ViewportHeight;
        var oldContent = ContentHeight;
        var oldOffset = Offset;

        ViewportHeight = viewportHeight;
        ContentHeight = Math.Max(0, contentHeight);
        _markerTops = markerTops.ToArray();

        if (Phase == PrompterPhase.WaitingForLayout)
        {
            Offset = 0;
            Phase = PrompterPhase.Scrolling;
            return;
        }

        if (Phase == PrompterPhase.Finished)
        {
            Offset = EndOffset;
            return;
        }

        //Keep the same point of the text on the middle line; before the text reaches the middle,
        //  keep the same share of the screen scrolled
        var oldMiddle = oldOffset - oldViewport / 2;
        Offset = oldMiddle > 0 && oldContent > 0
            ? Math.Min(oldMiddle / oldContent, 1) * ContentHeight + ViewportHeight / 2
            : oldViewport > 0 ? oldOffset * ViewportHeight / oldViewport : 0;
        Offset = Math.Clamp(Offset, 0, EndOffset);
    }

    /// <summary>Moves playback on by the time since the last frame.</summary>
    /// <param name="elapsed">The time since the last call; negative values are ignored.</param>
    public void Advance(TimeSpan elapsed)
    {
        var remaining = Math.Max(0, elapsed.TotalSeconds);

        while (true)
        {
            switch (Phase)
            {
                case PrompterPhase.Scrolling:
                    if (_nextMarker < _markers.Length && Offset >= TriggerOffset(_nextMarker) - 1e-9)
                    {
                        Reach(_markers[_nextMarker++].Directive);
                        continue;
                    }

                    if (Offset >= EndOffset - 1e-9)
                    {
                        Offset = EndOffset;
                        Phase = PrompterPhase.Finished;
                        return;
                    }

                    if (remaining <= 0) { return; }

                    var stop = _nextMarker < _markers.Length ? Math.Min(TriggerOffset(_nextMarker), EndOffset) : EndOffset;
                    var speed = PixelsPerSecond;
                    var secondsToStop = (stop - Offset) / speed;

                    if (secondsToStop <= remaining)
                    {
                        Offset = stop;
                        remaining -= secondsToStop;
                    }
                    else
                    {
                        Offset += speed * remaining;
                        remaining = 0;
                    }
                    continue;

                case PrompterPhase.Paused:
                    if (remaining <= 0) { return; }
                    if (_pauseRemaining <= remaining)
                    {
                        remaining -= _pauseRemaining;
                        _pauseRemaining = 0;
                        Phase = PrompterPhase.Scrolling;
                    }
                    else
                    {
                        _pauseRemaining -= remaining;
                        remaining = 0;
                    }
                    continue;

                case PrompterPhase.Countdown:
                    if (remaining <= 0) { return; }
                    if (_countdownRemaining <= remaining)
                    {
                        remaining -= _countdownRemaining;
                        _countdownRemaining = 0;
                        Phase = PrompterPhase.Scrolling;
                    }
                    else
                    {
                        _countdownRemaining -= remaining;
                        remaining = 0;
                    }
                    continue;

                default:
                    //Waiting for a layout, or finished
                    return;
            }
        }
    }

    private void Reach(ScriptDirective directive)
    {
        switch (directive.Kind)
        {
            case DirectiveKind.Fontsize:
                FontLevel = directive.Value;
                break;

            case DirectiveKind.Speed:
                SpeedLevel = directive.Value;
                break;

            case DirectiveKind.Pause:
                _pauseRemaining = directive.Value;
                Phase = PrompterPhase.Paused;
                break;

            case DirectiveKind.Countdown:
                _countdownRemaining = directive.Value;
                Phase = PrompterPhase.Countdown;
                break;
        }
    }
}
