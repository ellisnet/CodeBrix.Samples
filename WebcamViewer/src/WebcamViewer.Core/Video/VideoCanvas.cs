using System;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using WebcamViewer.ViewModels;
using Windows.Foundation;

namespace WebcamViewer.Video;

/// <summary>
/// The Skia video element the page hosts, so the XAML can say
/// <c>&lt;video:VideoCanvas /&gt;</c>. It is an <see cref="SKCanvasElement"/> subclass that carries
/// no drawing of its own - the hosting page's code-behind wires <see cref="Paint"/> to
/// <see cref="VideoCanvasHelper.RenderFrame"/>.
/// </summary>
public partial class VideoCanvas : SKCanvasElement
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
/// Renders the most recent webcam frame onto a Skia canvas, aspect-fit and centered on a
/// black background. The frame comes from an <see cref="IVideoFrameSource"/>, so nothing here
/// knows which view model produced it. Called from the canvas's Paint handler (always on
/// the UI thread, so the cached buffers need no locking of their own).
/// </summary>
public static class VideoCanvasHelper
{
    private static byte[] _frameBuffer;
    private static SKBitmap _bitmap;

    /// <summary>
    /// Renders the most recent frame; leaves the canvas black when no frame is available.
    /// </summary>
    /// <param name="canvas">The Skia canvas to render onto.</param>
    /// <param name="area">The size to fill, in the canvas's units.</param>
    /// <param name="frameSource">The frame source to pull from; nothing renders when null.</param>
    public static void RenderFrame(SKCanvas canvas, Size area, IVideoFrameSource frameSource)
    {
        canvas.Clear(SKColors.Black);

        if (frameSource == null
            || !frameSource.TryGetLatestFrame(ref _frameBuffer, out int width, out int height)
            || width <= 0 || height <= 0)
        {
            return;
        }

        if (_bitmap == null || _bitmap.Width != width || _bitmap.Height != height)
        {
            _bitmap?.Dispose();
            _bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Opaque));
        }
        Marshal.Copy(_frameBuffer, 0, _bitmap.GetPixels(), width * height * 4);

        float scale = Math.Min((float)area.Width / width, (float)area.Height / height);
        float destWidth = width * scale;
        float destHeight = height * scale;
        float destX = ((float)area.Width - destWidth) / 2f;
        float destY = ((float)area.Height - destHeight) / 2f;
        canvas.DrawBitmap(_bitmap, new SKRect(destX, destY, destX + destWidth, destY + destHeight),
            new SKSamplingOptions(SKFilterMode.Linear));
    }
}
