using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using System;
using System.Runtime.InteropServices;
using Windows.Foundation;

namespace WebcamPainter.Webcam;

/// <summary>
/// The Skia canvas element that displays live webcam video - an <see cref="SKCanvasElement"/>
/// subclass so the XAML can say <c>&lt;webcam:CameraCanvas /&gt;</c>; the hosting page's
/// code-behind wires <see cref="Paint"/> to a <see cref="WebcamFrameRenderer"/>.
/// </summary>
public partial class CameraCanvas : SKCanvasElement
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
/// Renders a camera source's most recent webcam frame onto a Skia canvas - aspect-fit,
/// centered on a black background, and optionally mirrored (selfie-style). Create one
/// renderer per canvas; the frame buffers it caches are reused across paints and are only
/// touched on the UI thread.
/// </summary>
public sealed class WebcamFrameRenderer
{
    private byte[] _frameBuffer;
    private SKBitmap _bitmap;

    /// <summary>
    /// Renders the most recent frame; leaves the canvas black when no frame is available.
    /// </summary>
    /// <param name="canvas">The Skia canvas to render onto.</param>
    /// <param name="area">The size to fill, in the canvas's units.</param>
    /// <param name="service">The camera source to pull the frame from; nothing renders when null.</param>
    /// <param name="mirror"><c>true</c> to flip the video left-to-right, like a mirror.</param>
    public void Render(SKCanvas canvas, Size area, ICameraSource service, bool mirror)
    {
        canvas.Clear(SKColors.Black);

        if (service == null
            || !service.TryCopyLatestFrame(ref _frameBuffer, out int width, out int height)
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

        int restoreTo = canvas.Save();
        if (mirror)
        {
            canvas.Scale(-1, 1, destX + (destWidth / 2f), 0);
        }
        canvas.DrawBitmap(_bitmap, new SKRect(destX, destY, destX + destWidth, destY + destHeight),
            new SKSamplingOptions(SKFilterMode.Linear));
        canvas.RestoreToCount(restoreTo);
    }
}
