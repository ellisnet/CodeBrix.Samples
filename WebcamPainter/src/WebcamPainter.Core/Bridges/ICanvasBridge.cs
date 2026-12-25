using System;
using CodeBrix.GraphicsCore.Skia;
using Windows.Foundation;

namespace WebcamPainter.Bridges;

/// <summary>
/// The main and self-view canvas contract between the hosting page and the view model, in
/// both directions. The page hands the view model the invalidate (repaint) delegates for the
/// two Skia canvases; frames and tracking results arrive on capture/worker threads, so the
/// page's delegates are responsible for marshalling their invalidates onto the UI thread.
/// The other direction is <see cref="RenderMainCanvas"/>: the page's paint handler forwards
/// the canvas, so what the main canvas shows stays the view model's decision.
/// </summary>
public interface ICanvasBridge
{
    /// <summary>Invalidates the main canvas (live preview in Capture Mode; the painting in Paint Mode).</summary>
    Action InvalidateMainCanvas { get; set; }

    /// <summary>Invalidates the small self-view canvas shown beside the painting in Paint Mode.</summary>
    Action InvalidateSelfView { get; set; }

    /// <summary>
    /// Draws whatever the main canvas should be showing right now - the mirrored live preview
    /// in Capture Mode, the painting and its crosshair in Paint Mode. Called from the page's
    /// <c>Paint</c> handler, so always on the UI thread.
    /// </summary>
    /// <param name="canvas">The Skia canvas to render onto.</param>
    /// <param name="area">The size to fill, in device-independent pixels.</param>
    void RenderMainCanvas(SKCanvas canvas, Size area);
}
