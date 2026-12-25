using CodeBrix.GraphicsCore.Skia;
using CodeBrix.Platform.UI.Graphics;
using System;
using System.Runtime.InteropServices;
using Windows.Foundation;

namespace PalmVisualizer.Camera;

/// <summary>
/// The Skia canvas control that displays live webcam video - a plain <see cref="SKCanvasElement"/>
/// subclass so the XAML can say <c>&lt;camera:CameraCanvas /&gt;</c>; the hosting page's
/// code-behind wires <see cref="Paint"/> to a <see cref="WebcamFrameRenderer"/>.
/// </summary>
public partial class CameraCanvas : SKCanvasElement
{
    /// <summary>
    /// Draws the canvas's current content, given the canvas and the size of its area in layout
    /// units; called on the UI thread whenever the canvas is painted.
    /// </summary>
    public Action<SKCanvas, Size> Paint { get; set; }

    /// <inheritdoc />
    protected override void RenderOverride(SKCanvas canvas, Size area) => Paint?.Invoke(canvas, area);
}

/// <summary>
/// Renders a frame source's most recent webcam frame onto a Skia canvas - aspect-fit,
/// centered on a black background, and optionally mirrored (selfie-style). Create one
/// renderer per canvas; the frame buffers it caches are reused across paints and are only
/// touched on the UI thread.
/// </summary>
public sealed class WebcamFrameRenderer
{
    private readonly SKPaint _background = new() { Color = SKColors.Black };
    private byte[] _frameBuffer;
    private SKBitmap _bitmap;

    /// <summary>
    /// Renders the most recent frame; leaves the area black when no frame is available.
    /// </summary>
    /// <param name="canvas">The Skia canvas to render onto.</param>
    /// <param name="area">The size of the area to fill, from (0, 0).</param>
    /// <param name="frameSource">The frame source to pull the frame from; nothing renders when null.</param>
    /// <param name="mirror"><c>true</c> to flip the video left-to-right, like a mirror.</param>
    public void Render(SKCanvas canvas, Size area, IWebcamFrameSource frameSource, bool mirror)
    {
        float areaWidth = (float)area.Width;
        float areaHeight = (float)area.Height;
        canvas.DrawRect(0, 0, areaWidth, areaHeight, _background);

        if (frameSource == null
            || !frameSource.TryCopyLatestFrame(ref _frameBuffer, out int width, out int height)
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

        float scale = Math.Min(areaWidth / width, areaHeight / height);
        float destWidth = width * scale;
        float destHeight = height * scale;
        float destX = (areaWidth - destWidth) / 2f;
        float destY = (areaHeight - destHeight) / 2f;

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
