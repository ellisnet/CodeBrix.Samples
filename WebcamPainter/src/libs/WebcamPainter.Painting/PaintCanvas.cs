using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using System;
using Windows.Foundation;

namespace WebcamPainter.Painting;

/// <summary>
/// The Skia canvas element that displays the captured still being painted - an
/// <see cref="SKCanvasElement"/> subclass so the XAML can say <c>&lt;painting:PaintCanvas /&gt;</c>;
/// the hosting page's code-behind wires <see cref="Paint"/> to <see cref="PaintCanvasHelper.Render"/>.
/// </summary>
public partial class PaintCanvas : SKCanvasElement
{
    /// <summary>
    /// Raised on the UI thread when the canvas is drawn, with the window's own Skia canvas and
    /// the size to fill, in device-independent pixels.
    /// </summary>
    public event Action<SKCanvas, Size> Paint;

    /// <inheritdoc />
    protected override void RenderOverride(SKCanvas canvas, Size area) => Paint?.Invoke(canvas, area);
}

/// <summary>
/// Renders a <see cref="PaintingSession"/> (the still plus its highlighter strokes) and the
/// hand-position crosshair cursor onto a Skia canvas. Called from the canvas's Paint
/// handler, always on the UI thread.
/// </summary>
public static class PaintCanvasHelper
{
    /// <summary>
    /// Renders the painting and, when a hand position is known, an unobtrusive crosshair
    /// ring sized to the brush.
    /// </summary>
    /// <param name="canvas">The Skia canvas to render onto.</param>
    /// <param name="area">The size to fill, in device-independent pixels.</param>
    /// <param name="session">The painting session; nothing renders when null.</param>
    /// <param name="crosshairNormX">The hand's horizontal position, 0..1 across the still; null hides the crosshair.</param>
    /// <param name="crosshairNormY">The hand's vertical position, 0..1 down the still; null hides the crosshair.</param>
    /// <param name="isPainting"><c>true</c> while the open palm is actively painting (the crosshair shows in the active ink color).</param>
    public static void Render(SKCanvas canvas, Size area, PaintingSession session,
        float? crosshairNormX, float? crosshairNormY, bool isPainting)
    {
        if (canvas == null || session == null) { return; }

        //The drawing session composes its picture in a bitmap of the size it is given, so work in
        //  physical pixels: the display scale the canvas carries would magnify a smaller bitmap
        float displayScale = GetDisplayScale(canvas.TotalMatrix);
        var info = new SKImageInfo(
            (int)Math.Round(area.Width * displayScale), (int)Math.Round(area.Height * displayScale));
        using var restore = new SKAutoCanvasRestore(canvas);
        canvas.Scale(1f / displayScale);

        session.Session.Render(canvas, info);

        if (!crosshairNormX.HasValue || !crosshairNormY.HasValue) { return; }

        CodeBrix.Imaging.PointF center = session.NormalizedToView(
            crosshairNormX.Value, crosshairNormY.Value, info.Width, info.Height);
        float radius = session.GetBrushRadiusInView(info.Width, info.Height);
        if (radius <= 0) { return; }

        SKColor ringColor = isPainting ? new SKColor(80, 255, 80) : SKColors.White;

        //A dark halo behind the ring keeps the cursor visible over any photo content
        using (var halo = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 4f,
            Color = new SKColor(0, 0, 0, 140),
            IsAntialias = true,
        })
        {
            canvas.DrawCircle(center.X, center.Y, radius, halo);
        }

        using (var ring = new SKPaint
        {
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2f,
            Color = ringColor,
            IsAntialias = true,
        })
        {
            canvas.DrawCircle(center.X, center.Y, radius, ring);

            float arm = Math.Max(8f, radius * 0.35f);
            canvas.DrawLine(center.X - arm, center.Y, center.X + arm, center.Y, ring);
            canvas.DrawLine(center.X, center.Y - arm, center.X, center.Y + arm, ring);
        }
    }

    //The length of the transformed x unit vector: ScaleX alone is 0 on a canvas turned by 90
    //  degrees and negative on one turned by 180 (a rotated frame buffer, a render transform)
    private static float GetDisplayScale(SKMatrix matrix)
    {
        float scale = MathF.Sqrt((matrix.ScaleX * matrix.ScaleX) + (matrix.SkewY * matrix.SkewY));
        return float.IsFinite(scale) && scale > 0f ? scale : 1f;
    }
}
