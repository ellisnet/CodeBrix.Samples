using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using Microsoft.UI.Xaml;
using Windows.Foundation;

namespace KenneyAssetBrowser.Rendering;

/// <summary>
/// The 2D viewer's drawing surface: a <see cref="SKCanvasElement"/> that paints whatever its
/// bound <see cref="Painter"/> holds, straight into the window's frame. All drawing lives in the
/// painter; call <c>Invalidate()</c> after changing the painter's state.
/// </summary>
public sealed class ImagePainterCanvas : SKCanvasElement
{
    /// <summary>Identifies the <see cref="Painter"/> dependency property.</summary>
    public static readonly DependencyProperty PainterProperty =
        DependencyProperty.Register(
            nameof(Painter),
            typeof(ImageCanvasPainter),
            typeof(ImagePainterCanvas),
            new PropertyMetadata(null, OnPainterChanged));

    /// <summary>The painter to draw with, or <see langword="null"/> to draw nothing.</summary>
    public ImageCanvasPainter? Painter
    {
        get => (ImageCanvasPainter?)GetValue(PainterProperty);
        set => SetValue(PainterProperty, value);
    }

    private static void OnPainterChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) =>
        ((ImagePainterCanvas)d).Invalidate();

    /// <inheritdoc />
    protected override void RenderOverride(SKCanvas canvas, Size area)
    {
        if (Painter is not { } painter) { return; }

        // The canvas is in the page's units, but the painter works in screen pixels (an image at
        // 100% covers one screen pixel per image pixel), so undo the display scale and tell the
        // painter the size in screen pixels.
        var scale = XamlRoot?.RasterizationScale ?? 1.0;
        canvas.Scale((float)(1 / scale));
        painter.Paint(canvas, (int)(area.Width * scale), (int)(area.Height * scale));
    }
}
