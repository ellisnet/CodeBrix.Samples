using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Teleprompter.Script.Parsing;
using Teleprompter.Script.Playback;
using Teleprompter.ViewModels;
using Windows.Foundation;

namespace Teleprompter.Views;

/// <summary>
/// The second view. Only the page can lay text out, so this code-behind does the platform part
/// of playback: it turns the timeline's lines into text blocks, measures where every directive
/// line lands, reports that to the view model, and moves the text to the view model's
/// <see cref="MainViewModel.ContentTop"/> on every frame. Everything else - when directives take
/// effect, the speed, the countdown - is the view model's and the timeline's.
/// </summary>
public sealed partial class PrompterView : UserControl
{
    //The text column leaves this share of the width free on each side
    private const double SideMarginShare = 0.05;

    private static readonly Brush TextBrush = new SolidColorBrush(Colors.White);

    private MainViewModel _wiredViewModel;
    private PrompterTimeline _builtFor;
    private Size _laidOutFor;

    public PrompterView()
    {
        DataContextChanged += (_, _) => WireViewModel();
        Unloaded += (_, _) => UnwireViewModel();

        this.InitializeComponent(); //Leave this line last

        Surface.SizeChanged += (_, _) => LayOut(force: true);
    }

    private MainViewModel ViewModel => DataContext as MainViewModel;

    /// <summary>Gives the back arrow the keyboard focus, so Escape and Enter reach the prompter at once.</summary>
    public void FocusBackButton() => BackArrow.Focus(FocusState.Programmatic);

    #region | Watching the view model |

    private void WireViewModel()
    {
        var viewModel = ViewModel;
        if (ReferenceEquals(viewModel, _wiredViewModel)) { return; }

        UnwireViewModel();
        if (viewModel == null) { return; }

        _wiredViewModel = viewModel;
        _wiredViewModel.PropertyChanged += OnViewModelPropertyChanged;
        _wiredViewModel.FrameAdvanced += OnFrameAdvanced;
        Build();
    }

    private void UnwireViewModel()
    {
        if (_wiredViewModel == null) { return; }

        _wiredViewModel.PropertyChanged -= OnViewModelPropertyChanged;
        _wiredViewModel.FrameAdvanced -= OnFrameAdvanced;
        _wiredViewModel = null;
    }

    private void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(MainViewModel.Timeline)) { Build(); }
    }

    private void OnFrameAdvanced(object sender, EventArgs args)
    {
        //The view is collapsed until Start shows it, so the first layout waits for its first frame
        //  with a real size
        if (ViewModel?.Phase == PrompterPhase.WaitingForLayout) { LayOut(force: false); }

        ApplyPosition();
    }

    #endregion

    #region | Building and laying out the text |

    /// <summary>One element per script line: a text block, a blank line's spacer, or a directive's zero-height marker.</summary>
    private void Build()
    {
        var timeline = ViewModel?.Timeline;
        if (ReferenceEquals(timeline, _builtFor)) { return; }

        _builtFor = timeline;
        _laidOutFor = default;
        TextPanel.Children.Clear();
        if (timeline == null) { return; }

        foreach (var line in timeline.Lines)
        {
            if (line.IsDirective)
            {
                TextPanel.Children.Add(new Border { Height = 0, Tag = line });
            }
            else if (line.IsBlank)
            {
                TextPanel.Children.Add(new Border { Tag = line });
            }
            else
            {
                TextPanel.Children.Add(new TextBlock
                {
                    Text = line.Text,
                    Tag = line,
                    Foreground = TextBrush,
                    TextWrapping = TextWrapping.WrapWholeWords,
                    TextAlignment = TextAlignment.Center,
                    LineStackingStrategy = LineStackingStrategy.BlockLineHeight,
                    IsTextScaleFactorEnabled = false,
                });
            }
        }

        LayOut(force: true);
    }

    /// <summary>
    /// Sizes every line for the prompter's current size (the text size follows the height, the
    /// wrapping follows the width), measures where each directive line lands, and hands the
    /// result to the view model.
    /// </summary>
    private void LayOut(bool force)
    {
        var viewModel = ViewModel;
        var timeline = viewModel?.Timeline;
        var width = Surface.ActualWidth;
        var height = Surface.ActualHeight;

        CountdownNumber.FontSize = MainViewModel.CountdownFontSizeFor(height);
        if (timeline == null || width <= 0 || height <= 0) { return; }

        var size = new Size(width, height);
        if (!force && size == _laidOutFor) { return; }
        _laidOutFor = size;

        var columnWidth = width * (1 - 2 * SideMarginShare);
        Canvas.SetLeft(TextPanel, width * SideMarginShare);
        TextPanel.Width = columnWidth;
        Surface.Clip = new RectangleGeometry { Rect = new Rect(0, 0, width, height) };

        foreach (var child in TextPanel.Children)
        {
            var line = (ScriptLine)((FrameworkElement)child).Tag;
            var lineHeight = MainViewModel.LineHeightFor(line.FontLevel, height);

            switch (child)
            {
                case TextBlock text:
                    text.FontSize = MainViewModel.FontSizeFor(line.FontLevel, height);
                    text.LineHeight = lineHeight;
                    break;

                case Border spacer when !line.IsDirective:
                    spacer.Height = lineHeight;
                    break;
            }
        }

        //Measuring here, rather than waiting for the next layout pass, gives every line its
        //  wrapped height at once
        TextPanel.Measure(new Size(columnWidth, double.PositiveInfinity));

        var tops = new List<double>();
        var y = 0.0;
        foreach (var child in TextPanel.Children)
        {
            if (((FrameworkElement)child).Tag is ScriptLine { IsDirective: true }) { tops.Add(y); }
            y += child.DesiredSize.Height;
        }

        viewModel.SetLayout(height, y, tops);
    }

    private void ApplyPosition()
    {
        var viewModel = ViewModel;
        if (viewModel == null) { return; }

        //Before the first layout the text waits off screen, below the bottom edge
        TextShift.Y = Math.Min(viewModel.ContentTop, Math.Max(Surface.ActualHeight, 1) * 4);
    }

    #endregion
}
