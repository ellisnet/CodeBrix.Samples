using CodeBrix.GraphicsCore.Skia;
using SilverAssertions;
using System;
using Windows.Foundation;
using Xunit;

namespace WebcamPainter.Painting.Tests;

public class PaintCanvasHelperTests
{
    private const int PhotoWidth = 64;
    private const int PhotoHeight = 48;
    private const float DisplayScale = 1.5f;

    //A 4:3 photo in a 200x182 element is 200x150 with 16 above and below; at scale 1.5 that is
    //  a 300x225 picture in a 300x273 element, all whole pixels
    private static readonly Size Area = new Size(200, 182);

    //Left half red, right half blue (tightly packed BGRA)
    private static PaintingSession CreateSession()
    {
        var pixels = new byte[PhotoWidth * PhotoHeight * 4];
        for (int i = 0; i < PhotoWidth * PhotoHeight; i++)
        {
            pixels[(i * 4) + (i % PhotoWidth < PhotoWidth / 2 ? 2 : 0)] = 255;
            pixels[(i * 4) + 3] = 255;
        }
        return PaintingSession.Create(pixels, PhotoWidth, PhotoHeight, mirrorHorizontally: false);
    }

    //Renders into the middle of a 400x400 bitmap through a turned and scaled canvas, clipped to
    //  the element as the framework does it
    private static SKBitmap RenderTurned(float degrees)
    {
        var bitmap = new SKBitmap(new SKImageInfo(400, 400, SKColorType.Bgra8888, SKAlphaType.Premul));
        using PaintingSession session = CreateSession();
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);
        canvas.Translate(200, 200);
        canvas.RotateDegrees(degrees);
        canvas.Scale(DisplayScale);
        canvas.Translate((float)-Area.Width / 2f, (float)-Area.Height / 2f);
        canvas.ClipRect(new SKRect(0, 0, (float)Area.Width, (float)Area.Height));

        PaintCanvasHelper.Render(canvas, Area, session, null, null, isPainting: false);
        canvas.Flush();
        return bitmap;
    }

    private static bool IsRed(SKColor pixel) => pixel.Red > 200 && pixel.Green < 60 && pixel.Blue < 60;
    private static bool IsBlue(SKColor pixel) => pixel.Blue > 200 && pixel.Red < 60 && pixel.Green < 60;

    //The size of the rectangle that holds every pixel of the photo; empty when none was drawn
    private static SKSizeI MeasurePicture(SKBitmap bitmap)
    {
        int left = bitmap.Width, top = bitmap.Height, right = -1, bottom = -1;
        for (int y = 0; y < bitmap.Height; y++)
        {
            for (int x = 0; x < bitmap.Width; x++)
            {
                SKColor pixel = bitmap.GetPixel(x, y);
                if (!IsRed(pixel) && !IsBlue(pixel)) { continue; }
                left = Math.Min(left, x);
                top = Math.Min(top, y);
                right = Math.Max(right, x);
                bottom = Math.Max(bottom, y);
            }
        }
        return right < 0 ? SKSizeI.Empty : new SKSizeI(right - left + 1, bottom - top + 1);
    }

    [Fact]
    public void Render_fills_the_scaled_size_on_an_upright_canvas()
    {
        //Arrange / Act
        using SKBitmap bitmap = RenderTurned(0);

        //Assert
        MeasurePicture(bitmap).Should().Be(new SKSizeI(300, 225));
        IsRed(bitmap.GetPixel(100, 200)).Should().Be(true);
        IsBlue(bitmap.GetPixel(300, 200)).Should().Be(true);
    }

    [Fact]
    public void Render_fills_the_scaled_size_on_a_canvas_turned_by_90_degrees()
    {
        //Arrange / Act
        using SKBitmap bitmap = RenderTurned(90);

        //Assert - width and height change places, and the photo's left side is at the top
        MeasurePicture(bitmap).Should().Be(new SKSizeI(225, 300));
        IsRed(bitmap.GetPixel(200, 100)).Should().Be(true);
        IsBlue(bitmap.GetPixel(200, 300)).Should().Be(true);
    }

    [Fact]
    public void Render_fills_the_scaled_size_on_a_canvas_turned_by_180_degrees()
    {
        //Arrange / Act
        using SKBitmap bitmap = RenderTurned(180);

        //Assert - the photo's left side is on the right
        MeasurePicture(bitmap).Should().Be(new SKSizeI(300, 225));
        IsRed(bitmap.GetPixel(300, 200)).Should().Be(true);
        IsBlue(bitmap.GetPixel(100, 200)).Should().Be(true);
    }
}
