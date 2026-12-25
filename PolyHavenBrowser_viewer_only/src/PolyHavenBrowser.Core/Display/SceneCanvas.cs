using System;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using Windows.Foundation;

namespace PolyHavenBrowser.Display;

/// <summary>
/// The app's drawing surface: an <see cref="SKCanvasElement"/>, which draws straight on the window,
/// that hands its painting to whoever subscribed to <see cref="PaintScene"/>. An
/// <see cref="IScenePainter"/> works in screen pixels (it renders a frame of exactly that size), so
/// the canvas is scaled from the page's units to pixels for the handler, and the picture stays sharp
/// on a scaled display.
/// </summary>
public sealed partial class SceneCanvas : SKCanvasElement
{
    /// <summary>
    /// Raised on the UI thread to paint the current scene, with the canvas and its size in pixels.
    /// The canvas is the window's own: it is not cleared, and nothing is drawn outside the element.
    /// </summary>
    public event Action<SKCanvas, SKImageInfo> PaintScene;

    /// <summary>How many screen pixels one of the page's units is, on each axis.</summary>
    public double PixelScale => XamlRoot?.RasterizationScale ?? 1.0;

    /// <inheritdoc />
    protected override void RenderOverride(SKCanvas canvas, Size area)
    {
        var scale = PixelScale;
        var info = new SKImageInfo(
            (int)Math.Round(area.Width * scale),
            (int)Math.Round(area.Height * scale));

        canvas.Save();
        canvas.Scale((float)(1 / scale));
        PaintScene?.Invoke(canvas, info);
        canvas.Restore();
    }
}
