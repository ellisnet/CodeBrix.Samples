using System;
using System.Collections.Generic;
using System.Linq;
using CodeBrix.Platform.Extensions;
using CodeBrix.Platform.Simple;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.UI.Xaml;
using Teleprompter.Script.Parsing;
using Teleprompter.Script.Playback;
using Teleprompter.Services;
using Windows.System;

namespace Teleprompter.ViewModels;

/// <summary>
/// The whole application: the editor the script is pasted into, and the prompter that scrolls it.
/// The page shows one view or the other from <see cref="IsPrompting"/>; while prompting, a frame
/// ticker moves the <see cref="Timeline"/> on and the page places the text at <see cref="ContentTop"/>.
/// </summary>
[Microsoft.UI.Xaml.Data.Bindable]
public class MainViewModel : SimpleViewModel
{
    /// <summary>The longest step one frame may take; a stall (a window drag, the app in the background) is not caught up in one jump.</summary>
    public static readonly TimeSpan LongestFrame = TimeSpan.FromMilliseconds(250);

    /// <summary>The line above the list of directive problems.</summary>
    public const string ErrorHeading = "Scrolling did not start. Please fix these directives:";

    private readonly IFrameTicker _ticker = new CompositionTargetFrameTicker();
    private readonly IPrompterDisplay _display = new NullPrompterDisplay();
    private readonly ILogger _log = NullLogger.Instance;

    public MainViewModel()
    {
        if (IsDesignMode(true)) { return; } //Leave as the first line of constructor

        //The logger factory App.InitializeLogging() wired into the platform, when there is one
        var loggerFactory = LogExtensionPoint.AmbientLoggerFactory;
        if (loggerFactory != null) { _log = loggerFactory.CreateLogger<MainViewModel>(); }

        _ticker = GetService<IFrameTicker>() ?? _ticker;
        _display = GetService<IPrompterDisplay>() ?? _display;
    }

    #region | Editor |

    /// <summary>The pasted script, directives and all.</summary>
    [AffectsAllCommands]
    public string ScriptText
    {
        get;
        set => SetProperty(ref field, value ?? string.Empty);
    } = string.Empty;

    /// <summary>The directive problems Start found, one per line under <see cref="ErrorHeading"/>; empty when there are none.</summary>
    [AffectsProperties(nameof(ErrorsVisibility))]
    public string ErrorText
    {
        get;
        private set => SetProperty(ref field, value ?? string.Empty);
    } = string.Empty;

    /// <summary>The problems Start found, one entry per directive line.</summary>
    public IReadOnlyList<ScriptError> Errors { get; private set; } = [];

    /// <summary>Shows the error list only when there is something in it.</summary>
    public Visibility ErrorsVisibility => ErrorText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;

    #endregion

    #region | Prompter |

    /// <summary>Whether the prompter view is showing (otherwise the editor is).</summary>
    [AffectsAllCommands]
    [AffectsProperties(nameof(EditorVisibility), nameof(PrompterVisibility))]
    public bool IsPrompting
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <summary>The editor shows while the prompter does not.</summary>
    public Visibility EditorVisibility => IsPrompting ? Visibility.Collapsed : Visibility.Visible;

    /// <summary>The prompter shows once Start has accepted the script.</summary>
    public Visibility PrompterVisibility => IsPrompting ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>
    /// The playback of the accepted script; null in the editor. The page builds the text from its
    /// <see cref="PrompterTimeline.Lines"/> when this changes, and reports the layout back through <see cref="SetLayout"/>.
    /// </summary>
    public PrompterTimeline Timeline
    {
        get;
        private set => SetProperty(ref field, value);
    }

    /// <summary>
    /// Where the top of the text goes, in pixels from the top of the prompter. It changes every frame,
    /// so it is announced through <see cref="FrameAdvanced"/> rather than a property-change notification.
    /// </summary>
    public double ContentTop { get; private set; }

    /// <summary>Raised after every frame and every layout, when <see cref="ContentTop"/> may have moved.</summary>
    public event EventHandler FrameAdvanced;

    /// <summary>The text is hidden while a countdown runs.</summary>
    public Visibility TextVisibility
    {
        get;
        private set => SetEnumProperty(ref field, value);
    } = Visibility.Visible;

    /// <summary>The number a countdown is showing; empty when none is running.</summary>
    [AffectsProperties(nameof(CountdownVisibility))]
    public string CountdownText
    {
        get;
        private set => SetProperty(ref field, value ?? string.Empty);
    } = string.Empty;

    /// <summary>Shows the countdown number only while a countdown runs.</summary>
    public Visibility CountdownVisibility => CountdownText.Length > 0 ? Visibility.Visible : Visibility.Collapsed;

    /// <summary>What playback is doing; <see cref="PrompterPhase.WaitingForLayout"/> in the editor.</summary>
    public PrompterPhase Phase
    {
        get;
        private set => SetEnumProperty(ref field, value);
    } = PrompterPhase.WaitingForLayout;

    #endregion

    #region | Commands and their implementations |

    /// <summary>Checks every directive and, when they are all valid, shows the prompter and starts scrolling.</summary>
    public SimpleCommand StartCommand => field ??=
        new SimpleCommand(() => !IsPrompting && !string.IsNullOrWhiteSpace(ScriptText), Start);

    /// <summary>Stops scrolling and goes back to the editor (the back arrow, Escape and Android's Back).</summary>
    public SimpleCommand BackCommand => field ??= new SimpleCommand(() => IsPrompting, Back);

    private void Start()
    {
        var script = ScriptParser.Parse(ScriptText);
        Errors = script.Errors;
        NotifyPropertyChanged(nameof(Errors));

        if (!script.IsValid)
        {
            _log.LogInformation("Start refused: {Count} directive problem(s).", script.Errors.Count);
            ErrorText = ErrorHeading + Environment.NewLine +
                string.Join(Environment.NewLine, script.Errors.Select(error => error.ToString()));
            return;
        }

        ErrorText = string.Empty;
        Timeline = new PrompterTimeline(script);
        ApplyTimeline();
        IsPrompting = true;

        _display.EnterPrompter();
        _ticker.Start(OnFrame);
        _log.LogInformation("Prompter started: {Lines} line(s), {Directives} directive(s).", script.Lines.Count, Timeline.Markers.Count);
    }

    private void Back()
    {
        _ticker.Stop();
        _display.ExitPrompter();

        IsPrompting = false;
        Timeline = null;
        ApplyTimeline();
    }

    #endregion

    #region | Driven by the page and the frame ticker |

    /// <summary>
    /// Takes the layout the page measured: the prompter's height, the height of all the text, and
    /// the distance of each directive line from the top of the text. Called once the text is laid
    /// out and again after every resize.
    /// </summary>
    public void SetLayout(double viewportHeight, double contentHeight, IReadOnlyList<double> markerTops)
    {
        if (Timeline == null) { return; }

        Timeline.SetLayout(viewportHeight, contentHeight, markerTops);
        ApplyTimeline();
    }

    /// <summary>Handles a key the page did not: Escape goes back to the editor.</summary>
    /// <returns>Whether the key was used.</returns>
    public bool HandleKey(VirtualKey key)
    {
        if (key != VirtualKey.Escape || !BackCommand.CanExecute(null)) { return false; }

        BackCommand.Execute(null);
        return true;
    }

    /// <summary>Moves playback on by one frame (the frame ticker calls it; so can a test).</summary>
    public void OnFrame(TimeSpan elapsed)
    {
        if (Timeline == null) { return; }

        Timeline.Advance(elapsed > LongestFrame ? LongestFrame : elapsed);
        ApplyTimeline();

        //A finished prompter stays black and needs no more frames
        if (Timeline.Phase == PrompterPhase.Finished) { _ticker.Stop(); }
    }

    /// <summary>The text size in pixels for a Fontsize level on a prompter of the given height.</summary>
    public static double FontSizeFor(int fontLevel, double viewportHeight) => PrompterScale.FontPixels(fontLevel, viewportHeight);

    /// <summary>The line height in pixels for a Fontsize level on a prompter of the given height.</summary>
    public static double LineHeightFor(int fontLevel, double viewportHeight) => PrompterScale.LineHeight(fontLevel, viewportHeight);

    /// <summary>The countdown number's size: most of the prompter's height.</summary>
    public static double CountdownFontSizeFor(double viewportHeight) => Math.Max(1, viewportHeight * 0.6);

    private void ApplyTimeline()
    {
        var timeline = Timeline;

        Phase = timeline?.Phase ?? PrompterPhase.WaitingForLayout;
        TextVisibility = timeline == null || timeline.IsTextVisible ? Visibility.Visible : Visibility.Collapsed;
        CountdownText = timeline?.CountdownNumber > 0 ? timeline.CountdownNumber.ToString() : string.Empty;

        //Before the first layout the text waits below the bottom edge
        ContentTop = timeline == null || timeline.Phase == PrompterPhase.WaitingForLayout ? double.MaxValue / 4 : timeline.ContentTop;
        FrameAdvanced?.Invoke(this, EventArgs.Empty);
    }

    #endregion

    /// <summary>Stops the frame ticker.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing) { _ticker.Stop(); }

        base.Dispose(disposing);
    }
}
