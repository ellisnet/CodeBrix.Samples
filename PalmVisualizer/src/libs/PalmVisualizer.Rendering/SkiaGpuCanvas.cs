using System;
using System.Diagnostics;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using Microsoft.UI.Xaml;
using Windows.Foundation;

namespace PalmVisualizer.Rendering;

/// <summary>
/// A continuously animating Skia canvas whose frames are rasterized on the GPU: an
/// <see cref="SKCanvasElement"/>, so each frame is drawn straight into the frame the window is
/// composed from - on the GPU whenever the window is drawn on the GPU, with no surface of its own
/// and no copy per frame - and it clips, overlaps and lays out like any other XAML content.
/// Handle <see cref="RenderFrame"/> to draw.
/// </summary>
/// <remarks>
/// <para>
/// Frames are drawn in physical pixels, whatever the display scale. A dispatcher timer on the UI
/// thread asks for them at <see cref="TargetFrameRate"/>; a frame that takes longer than the
/// interval simply delays the next tick, so a slow frame costs frame rate, never a backlog.
/// </para>
/// <para>
/// When the window is drawn on the CPU the same frames are too, and <see cref="GpuUnavailable"/>
/// says so. With <see cref="UseGpu"/> off they are drawn on the CPU into a raster surface, and the
/// window only shows the finished picture.
/// </para>
/// </remarks>
public sealed partial class SkiaGpuCanvas : SKCanvasElement
{
    private readonly DispatcherTimer _timer;
    private readonly SkiaGpuFrameEventArgs _frameArgs = new();

    private bool? _isOnGpu;

    //The latest frame in processor memory - only with UseGpu off
    private SKBitmap _frame;

    private bool _isPaused;
    private double _targetFrameRate = 60;

    /// <summary>Initializes a new instance of the <see cref="SkiaGpuCanvas"/> class.</summary>
    public SkiaGpuCanvas()
    {
        _timer = new DispatcherTimer { Interval = FrameInterval(_targetFrameRate) };
        _timer.Tick += (_, _) => Invalidate();

        Loaded += (_, _) => UpdateTimer();
        Unloaded += (_, _) =>
        {
            _timer.Stop();
            _isOnGpu = null;
            _frame?.Dispose();
            _frame = null;
        };
    }

    /// <summary>
    /// Raised to draw a frame, on the UI thread: once per timer tick, and whenever the window has
    /// to paint the canvas again. Fill the whole <see cref="SkiaGpuFrameEventArgs.Info"/> area:
    /// the frame is presented as drawn. The args object is reused; keep nothing from it.
    /// </summary>
    public event EventHandler<SkiaGpuFrameEventArgs> RenderFrame;

    /// <summary>
    /// Raised once, on the UI thread, when frames are drawn on the CPU although
    /// <see cref="UseGpu"/> is on; the message says why.
    /// </summary>
    public event EventHandler<string> GpuUnavailable;

    /// <summary>
    /// Whether frames should be drawn on the GPU. Defaults to <see langword="true"/>; set
    /// <see langword="false"/> before the first frame to draw on the CPU instead.
    /// </summary>
    public bool UseGpu { get; set; } = true;

    /// <summary>
    /// Whether frames are drawn on the GPU: <see langword="null"/> until the first frame,
    /// <see langword="false"/> when they are drawn on the CPU.
    /// </summary>
    public bool? IsGpuInitialized => _isOnGpu;

    /// <summary>Frames per second to draw at. Defaults to 60.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is not a finite
    /// positive number.</exception>
    public double TargetFrameRate
    {
        get => _targetFrameRate;
        set
        {
            if (!double.IsFinite(value) || value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "The frame rate must be a finite positive number.");
            }
            _targetFrameRate = value;
            _timer.Interval = FrameInterval(value);
        }
    }

    /// <summary>
    /// Stops asking for frames while <see langword="true"/>; the last frame stays on screen and
    /// a paused canvas costs nothing per frame.
    /// </summary>
    public bool IsPaused
    {
        get => _isPaused;
        set
        {
            _isPaused = value;
            UpdateTimer();
        }
    }

    private static TimeSpan FrameInterval(double framesPerSecond) => TimeSpan.FromSeconds(1.0 / framesPerSecond);

    private void UpdateTimer()
    {
        if (IsLoaded && !_isPaused)
        {
            _timer.Start();
        }
        else
        {
            _timer.Stop();
        }
    }

    /// <inheritdoc />
    protected override void RenderOverride(SKCanvas canvas, Size area)
    {
        double scale = XamlRoot?.RasterizationScale ?? 1.0;
        int width = (int)Math.Round(area.Width * scale);
        int height = (int)Math.Round(area.Height * scale);
        if (width <= 0 || height <= 0 || RenderFrame == null) { return; }

        NoteWhereFramesAreDrawn(UseGpu && GraphiteRecorder != null);

        //The canvas works in layout units; the frame is drawn in pixels
        canvas.Scale((float)(area.Width / width), (float)(area.Height / height));

        var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
        try
        {
            if (UseGpu)
            {
                DrawFrame(canvas, info, scale);
            }
            else
            {
                if (_frame == null || _frame.Width != width || _frame.Height != height)
                {
                    _frame?.Dispose();
                    _frame = new SKBitmap(info);
                }
                using (var surface = SKSurface.Create(info, _frame.GetPixels(), _frame.RowBytes))
                {
                    DrawFrame(surface.Canvas, info, scale);
                }
                canvas.DrawBitmap(_frame, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
            }
        }
        catch (Exception e)
        {
            Debug.WriteLine($"SkiaGpuCanvas: the frame failed: {e}");
        }
    }

    private void DrawFrame(SKCanvas canvas, SKImageInfo info, double scale)
    {
        _frameArgs.Set(canvas, info, (float)scale);
        RenderFrame?.Invoke(this, _frameArgs);
        _frameArgs.Set(null, default, 1f);
    }

    //The first frame decides what is reported; it is reported after the paint, because a handler may
    //  change the page and this runs while the window is being painted
    private void NoteWhereFramesAreDrawn(bool onGpu)
    {
        bool isFirstFrame = _isOnGpu == null;
        _isOnGpu = onGpu;
        if (isFirstFrame && UseGpu && !onGpu)
        {
            DispatcherQueue?.TryEnqueue(() => GpuUnavailable?.Invoke(this, "this window is not drawn on the GPU"));
        }
    }
}

/// <summary>Provides data for the <see cref="SkiaGpuCanvas.RenderFrame"/> event.</summary>
public sealed class SkiaGpuFrameEventArgs : EventArgs
{
    /// <summary>The canvas to draw the frame on: the window's, or a raster surface's with
    /// <see cref="SkiaGpuCanvas.UseGpu"/> off.</summary>
    public SKCanvas Canvas { get; private set; }

    /// <summary>The frame's size in pixels (the canvas's layout size times <see cref="PixelScale"/>).</summary>
    public SKImageInfo Info { get; private set; }

    /// <summary>Pixels per layout unit: the window's rasterization scale.</summary>
    public float PixelScale { get; private set; }

    internal void Set(SKCanvas canvas, SKImageInfo info, float pixelScale)
    {
        Canvas = canvas;
        Info = info;
        PixelScale = pixelScale;
    }
}
