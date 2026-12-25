using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CodeBrix.GraphicsCore.WebGpu.Native;
using CodeBrix.GraphicsCore.WebGpu.Native.Interop;
using GpuBuffer = CodeBrix.GraphicsCore.WebGpu.Native.Buffer;

namespace PolyHavenBrowser.Rendering;

/// <summary>
/// The offscreen colour target the two WebGPU renderers draw their frames into, with the plain
/// read-back that brings a frame to CPU memory: the pass renders into an RGBA texture, the texture
/// is copied into a mappable buffer in the same submit, and the buffer is mapped and its rows are
/// copied out. One target serves one frame size; the renderers make a new one on a size change.
/// </summary>
internal sealed unsafe class WebGpuOffscreenTarget : IDisposable
{
    /// <summary>The colour format every target has: 8-bit RGBA, straight from the fragment shader.</summary>
    internal const TextureFormat Format = TextureFormat.RGBA8Unorm;

    private const uint BytesPerPixel = 4;

    // WebGPU wants the rows of a texture-to-buffer copy to start at multiples of 256 bytes.
    private const uint RowAlignment = 256;

    private readonly WebGpuDevice _gpu;
    private readonly uint _paddedRowBytes;
    private readonly nuint _bufferSize;
    private Texture _texture;
    private GpuBuffer _readback;
    private bool _disposed;

    /// <summary>Creates a target of the given pixel size on the renderer's device.</summary>
    internal WebGpuOffscreenTarget(WebGpuDevice gpu, int width, int height)
    {
        _gpu = gpu;
        Width = width;
        Height = height;
        _paddedRowBytes = ((uint)width * BytesPerPixel + RowAlignment - 1) / RowAlignment * RowAlignment;
        _bufferSize = (nuint)_paddedRowBytes * (nuint)height;

        _texture = WebGpuSupport.CreateTexture(gpu.Device, (uint)width, (uint)height, Format,
            TextureUsage.RenderAttachment | TextureUsage.CopySrc);
        var descriptor = new BufferDescriptor { Usage = BufferUsage.MapRead | BufferUsage.CopyDst, Size = _bufferSize };
        _readback = WebGpu.DeviceCreateBuffer(gpu.Device, &descriptor);
        if (_texture.IsNull || _readback.IsNull)
        {
            Dispose();
            throw new InvalidOperationException($"WebGPU render target unavailable ({width} x {height}).");
        }
        View = WebGpu.TextureCreateView(_texture, null);
    }

    /// <summary>The target's width in pixels.</summary>
    internal int Width { get; }

    /// <summary>The target's height in pixels.</summary>
    internal int Height { get; }

    /// <summary>The view a render pass uses as its colour attachment.</summary>
    internal TextureView View { get; private set; }

    /// <summary>Starts a frame: the caller records its passes into the returned encoder and hands it back to <see cref="Submit"/>.</summary>
    internal CommandEncoder BeginFrame() => WebGpu.DeviceCreateCommandEncoder(_gpu.Device, null);

    /// <summary>Ends a frame: adds the copy into the read-back buffer, submits everything and releases the encoder.</summary>
    internal void Submit(CommandEncoder encoder)
    {
        var source = new TexelCopyTextureInfo { Texture = _texture, Aspect = TextureAspect.All };
        var destination = new TexelCopyBufferInfo
        {
            Buffer = _readback,
            Layout = new TexelCopyBufferLayout { BytesPerRow = _paddedRowBytes, RowsPerImage = (uint)Height },
        };
        var size = new Extent3D { Width = (uint)Width, Height = (uint)Height, DepthOrArrayLayers = 1 };
        WebGpu.CommandEncoderCopyTextureToBuffer(encoder, &source, &destination, &size);

        var commands = WebGpu.CommandEncoderFinish(encoder, null);
        WebGpu.QueueSubmit(_gpu.Queue, 1, &commands);
        WebGpu.CommandBufferRelease(commands);
        WebGpu.CommandEncoderRelease(encoder);
    }

    /// <summary>
    /// Waits for the submitted frame and copies its pixels - RGBA, top row first - to
    /// <paramref name="destination"/>, whose rows are <paramref name="rowBytes"/> bytes apart.
    /// Throws when the frame cannot be read back (a lost device, a rejected frame).
    /// </summary>
    internal void ReadPixels(byte* destination, int rowBytes)
    {
        var mapState = 0;
        var callback = new BufferMapCallbackInfo
        {
            Mode = CallbackMode.AllowProcessEvents,
            Callback = &OnMapped,
            Userdata1 = &mapState,
        };
        WebGpu.BufferMapAsync(_readback, MapMode.Read, 0, _bufferSize, callback);

        while (Volatile.Read(ref mapState) == 0)
        {
            var poll = WebGpu.PollDevice(_gpu.Device, wait: true, TimeSpan.Zero);
            if (Volatile.Read(ref mapState) == 0 && poll is CodebrixPollResult.DeviceLost or CodebrixPollResult.Error)
            {
                // Nothing more will finish: destroying the buffer aborts the map, so its callback
                // runs now, while the state it writes to is still here.
                WebGpu.BufferDestroy(_readback);
                WebGpu.InstanceProcessEvents(_gpu.Instance);
                break;
            }
        }

        if (mapState != MapSucceeded)
        {
            throw new InvalidOperationException("WebGPU readback failed: " + (_gpu.LostReason ?? "the frame could not be mapped."));
        }

        var mapped = WebGpu.BufferGetConstMappedRange(_readback, 0, _bufferSize);
        if (mapped != null)
        {
            FastMemory.CopyRows(mapped, _paddedRowBytes, destination, (nuint)rowBytes, (nuint)Width * BytesPerPixel, (nuint)Height);
        }
        WebGpu.BufferUnmap(_readback);
        if (mapped == null)
        {
            throw new InvalidOperationException("WebGPU readback failed: the mapped frame has no memory.");
        }
    }

    private const int MapSucceeded = 1;
    private const int MapFailed = -1;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static void OnMapped(MapAsyncStatus status, StringView message, void* userdata1, void* userdata2) =>
        Volatile.Write(ref *(int*)userdata1, status == MapAsyncStatus.Success ? MapSucceeded : MapFailed);

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed) { return; }
        _disposed = true;

        if (!View.IsNull) { WebGpu.TextureViewRelease(View); View = default; }
        if (!_texture.IsNull) { WebGpu.TextureRelease(_texture); _texture = default; }
        if (!_readback.IsNull) { WebGpu.BufferRelease(_readback); _readback = default; }
    }
}
