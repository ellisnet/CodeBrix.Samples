#if HAS_CODEBRIXPLATFORM
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using System;
#else
using SkiaSharp;
#endif

namespace CodeBrix.Imaging.Drawing;

/// <summary>
/// Skia-based drawing surface, abstracted so a single control name -
/// <c>&lt;drawing:DrawingCanvas /&gt;</c> - can be used in the XAML of every head. This one
/// linked source file is compiled into each head's assembly and resolves to the correct
/// base control for that head via conditional compilation:
/// <list type="bullet">
///   <item>CodeBrix.Platform Skia heads (which should have HAS_CODEBRIXPLATFORM defined on
///   their shared assembly): CodeBrix.Platform.UI.Graphics.SKCanvasElement, which draws
///   straight into the window's frame.</item>
///   <item>native WinUI 3 (which should have HAS_WINUI defined):
///   SkiaSharp.Views.Windows.SKXamlCanvas.</item>
///   <item>native WPF (neither symbol): SkiaSharp.Views.WPF.SKElement.</item>
/// </list>
/// On the two native heads it is a plain subclass that carries no extra behavior. An
/// SKCanvasElement is painted by overriding a method instead of handling an event, so on the
/// CodeBrix.Platform heads it renders the session that <see cref="DrawingCanvasBinder"/> gives it.
/// </summary>
#if HAS_CODEBRIXPLATFORM
public class DrawingCanvas : SKCanvasElement
{
    /// <summary>
    /// Returns the drawing session to render, or <c>null</c> when there is not one yet; set by
    /// <see cref="DrawingCanvasBinder.BindToSession"/>.
    /// </summary>
    internal Func<DrawingSession> SessionGetter { get; set; }

    /// <inheritdoc/>
    protected override void RenderOverride(SKCanvas canvas, Windows.Foundation.Size area)
    {
        var session = SessionGetter?.Invoke();
        if (session == null) { return; }

        //The canvas is in the page's units, but a session renders through a bitmap of the size it
        //  is told: tell it the size in screen pixels, so the drawing stays sharp on a scaled display
        var scale = XamlRoot?.RasterizationScale ?? 1.0;
        var info = new SKImageInfo(
            Math.Max(1, (int)Math.Round(area.Width * scale)),
            Math.Max(1, (int)Math.Round(area.Height * scale)));

        canvas.Save();
        canvas.Scale((float)(1 / scale));
        //clearCanvas: false - this canvas is the window's own; the session's picture covers the
        //  whole area in its SurfaceClearColor anyway
        session.Render(canvas, info, clearCanvas: false);
        canvas.Restore();
    }
}
#elif HAS_WINUI
public class DrawingCanvas : SkiaSharp.Views.Windows.SKXamlCanvas { }
#else
public class DrawingCanvas : SkiaSharp.Views.WPF.SKElement { }
#endif

public static class DrawCanvasHelper
{
    public static SKSize GetViewSize(this DrawingCanvas canvas) =>
        (canvas == null)
        ? default
        : new SKSize((float)canvas.ActualWidth, (float)canvas.ActualHeight);

#if (HAS_CODEBRIXPLATFORM || HAS_WINUI)
    public static SKPoint GetPointFromPosition(Windows.Foundation.Point point) =>
        new ((float)point.X, (float)point.Y);
#else
    public static SKPoint GetPointFromPosition(System.Windows.Point point) =>
        new ((float)point.X, (float)point.Y);
#endif
}
