using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using System;
using Windows.Foundation;

namespace SimpleCbxVideoPlayer.Video;

/// <summary>
/// The element the video is drawn on: the window's own Skia canvas, which is on the graphics device
/// whenever the window is and in processor memory when the window is drawn by the software renderer.
/// </summary>
/// <remarks>
/// It carries no drawing of its own. It exists so the XAML can name the element, and so the page can be
/// handed what only an <see cref="SKCanvasElement" /> may read, and only while it is being painted: the
/// Graphite context of the device the window is drawn with - and the notice that this device is going away.
/// </remarks>
public sealed partial class VideoCanvas : SKCanvasElement
{
    /// <summary>
    /// Raised on the user-interface thread while the window is being painted, with the canvas, the size to
    /// fill in device-independent pixels, and the window's graphics context - null when the window is drawn
    /// on the processor.
    /// </summary>
    /// <remarks>
    /// The framework owns the context: never dispose it. It is a different object, or null, after a lost
    /// graphics device, so compare it on every paint. Nothing bound may change inside a handler, because the
    /// framework is in the middle of recording the window; queue such work instead.
    /// </remarks>
    public event Action<SKCanvas, Size, SKGraphiteContext> Paint;

    /// <summary>
    /// Raised on the user-interface thread, between two frames, before the graphics device behind a context
    /// goes away: after it was lost, and when the application ends.
    /// </summary>
    /// <remarks>
    /// When the handler returns, the framework disposes the context, so whatever uses it on another thread has to
    /// have STOPPED by then. The window may have been painted with a new device already: compare the context
    /// with the one in use. Nothing is raised once the element is unloaded, so let go there too.
    /// </remarks>
    public event Action<SKGraphiteContext> GraphicsContextGoingAway;

    /// <inheritdoc />
    protected override void RenderOverride(SKCanvas canvas, Size area) => Paint?.Invoke(canvas, area, GraphiteContext);

    /// <inheritdoc />
    protected override void OnGraphiteContextGoingAway(SKGraphiteContext context) => GraphicsContextGoingAway?.Invoke(context);
}
