# CodeBrix.Samples Blueprints: Graphics and rendering

These recipes cover everything a sample draws for itself, from a
hardware-accelerated 3D scene hosted in an ordinary page to two-dimensional
painting on a canvas element. They keep renderers, cameras and decoders in
a headless library behind small interfaces, so the view model owns a painter
and never a graphics API, and they show how to select or gate a GPU backend
per head, render off screen, and composite the resulting pixels back with
the right orientation and blending. A second group is about images rather
than scenes: rasterizing vector art, decoding raster and high-dynamic-range
files, honoring stored photo orientation, and turning raw pixel buffers into
something a XAML element can show. Reach for this file when the view has to
produce pixels rather than arrange controls, whether that is a 3D preview,
a zoomable document canvas, a freehand drawing session, a procedural shader
or an animated overlay.

This file is one of the CodeBrix.Samples blueprints. The [index](BLUEPRINTS-Index.md)
lists every recipe across all of the blueprint files and explains the
conventions the code blocks follow.

## Recipes in this file

- [Host an OpenGL scene in XAML with a GLCanvasElement subclass](#host-an-opengl-scene-in-xaml-with-a-glcanvaselement-subclass)
- [Keep the GL renderer framework-free behind an interface](#keep-the-gl-renderer-framework-free-behind-an-interface)
- [Pick the shader version header for desktop GL or GLES at runtime](#pick-the-shader-version-header-for-desktop-gl-or-gles-at-runtime)
- [Share one camera and one matrix convention across graphics APIs](#share-one-camera-and-one-matrix-convention-across-graphics-apis)
- [Frame the camera automatically on each newly bound model](#frame-the-camera-automatically-on-each-newly-bound-model)
- [Draw translucent surfaces in a second pass with depth writes off](#draw-translucent-surfaces-in-a-second-pass-with-depth-writes-off)
- [Render off screen product shots on the head own GL context](#render-off-screen-product-shots-on-the-head-own-gl-context)
- [Generate scene set dressing as ordinary geometry](#generate-scene-set-dressing-as-ordinary-geometry)
- [Swap the 3D graphics backend at run time from a dropdown](#swap-the-3d-graphics-backend-at-run-time-from-a-dropdown)
- [Gate an optional graphics backend to specific heads with an allow list](#gate-an-optional-graphics-backend-to-specific-heads-with-an-allow-list)
- [Render an OpenGL scene off screen and composite it onto a Skia canvas](#render-an-opengl-scene-off-screen-and-composite-it-onto-a-skia-canvas)
- [Add a self contained Vulkan renderer that needs no shader toolchain](#add-a-self-contained-vulkan-renderer-that-needs-no-shader-toolchain)
- [Add a direct to Metal renderer with no NuGet package or Apple bindings](#add-a-direct-to-metal-renderer-with-no-nuget-package-or-apple-bindings)
- [Composite engine pixels onto Skia with the right vertical orientation](#composite-engine-pixels-onto-skia-with-the-right-vertical-orientation)
- [Paint a CPU ray traced panorama into an SKBitmap](#paint-a-cpu-ray-traced-panorama-into-an-skbitmap)
- [Decode HDR images and tone map them for display](#decode-hdr-images-and-tone-map-them-for-display)
- [Build a textured cube mesh from a bitmap for previewing a flat material](#build-a-textured-cube-mesh-from-a-bitmap-for-previewing-a-flat-material)
- [Paint a zoomable image on an SKCanvasElement from the view model](#paint-a-zoomable-image-on-an-skcanvaselement-from-the-view-model)
- [Spotlight one region of an image on the canvas](#spotlight-one-region-of-an-image-on-the-canvas)
- [Play a baked animation clip in a preview canvas](#play-a-baked-animation-clip-in-a-preview-canvas)
- [Rasterize SVG art with the CodeBrix GraphicsCore Svg library](#rasterize-svg-art-with-the-codebrix-graphicscore-svg-library)
- [Decode raster images with the CodeBrix Imaging library into a Skia bitmap](#decode-raster-images-with-the-codebrix-imaging-library-into-a-skia-bitmap)
- [Normalize a downloaded image before embedding it in a document](#normalize-a-downloaded-image-before-embedding-it-in-a-document)
- [Create a drawing session with named color layers](#create-a-drawing-session-with-named-color-layers)
- [Export a drawing at a chosen pixel size](#export-a-drawing-at-a-chosen-pixel-size)
- [Drive strokes in normalized image coordinates from a sensor](#drive-strokes-in-normalized-image-coordinates-from-a-sensor)
- [Keep a mirrored preview and a mirrored drawing consistent](#keep-a-mirrored-preview-and-a-mirrored-drawing-consistent)
- [Draw a brush sized cursor over a rendered drawing session](#draw-a-brush-sized-cursor-over-a-rendered-drawing-session)
- [Draw an animated SkSL shader onto a GPU or raster Skia canvas](#draw-an-animated-sksl-shader-onto-a-gpu-or-raster-skia-canvas)
- [Animate Skia drawing on the GPU with an SKCanvasElement subclass](#animate-skia-drawing-on-the-gpu-with-an-skcanvaselement-subclass)
- [Draw a scene with WebGpuRenderView and raw WGSL](#draw-a-scene-with-webgpurenderview-and-raw-wgsl)
- [Run a WebGPU compute pass over ping-ponged storage buffers before the render pass](#run-a-webgpu-compute-pass-over-ping-ponged-storage-buffers-before-the-render-pass)
- [Ray-march an SDF solid in a full-screen WGSL fragment shader](#ray-march-an-sdf-solid-in-a-full-screen-wgsl-fragment-shader)
- [Draw many instanced quads over a full-screen backdrop in one WebGPU render pass](#draw-many-instanced-quads-over-a-full-screen-backdrop-in-one-webgpu-render-pass)
- [Share one formula between a C# simulation and a WGSL shader and pin it with a test](#share-one-formula-between-a-c-simulation-and-a-wgsl-shader-and-pin-it-with-a-test)
- [Compute a frame once and let two graphics APIs draw it](#compute-a-frame-once-and-let-two-graphics-apis-draw-it)
- [Let a rendering session put its own view into the page's panel](#let-a-rendering-session-put-its-own-view-into-the-pages-panel)
- [Smooth worker rate data into frame rate animation](#smooth-worker-rate-data-into-frame-rate-animation)
- [Keep a pipeline and a renderer decoupled by a normalized seam](#keep-a-pipeline-and-a-renderer-decoupled-by-a-normalized-seam)
- [Offer a CPU fallback for a GPU rendering path behind one switch](#offer-a-cpu-fallback-for-a-gpu-rendering-path-behind-one-switch)
- [Choose the render resolution from the zoom level](#choose-the-render-resolution-from-the-zoom-level)
- [Draw a zoomable document canvas on an SKCanvasElement subclass](#draw-a-zoomable-document-canvas-on-an-skcanvaselement-subclass)
- [Repaint only the dirty rectangle of a cached composite](#repaint-only-the-dirty-rectangle-of-a-cached-composite)
- [Animate an overlay with a timer that stops when unloaded](#animate-an-overlay-with-a-timer-that-stops-when-unloaded)
- [Host a canvas in a scroll viewer and drive zoom and scroll from an interface](#host-a-canvas-in-a-scroll-viewer-and-drive-zoom-and-scroll-from-an-interface)
- [Draw in physical pixels on a canvas that works in logical units](#draw-in-physical-pixels-on-a-canvas-that-works-in-logical-units)
- [Turn raw pixel surfaces into XAML image sources](#turn-raw-pixel-surfaces-into-xaml-image-sources)
- [Honor EXIF orientation when decoding with Skia codecs](#honor-exif-orientation-when-decoding-with-skia-codecs)
- [Combine selection polygons with the CodeBrix PolygonTools library](#combine-selection-polygons-with-the-codebrix-polygontools-library)
- [Give a headless library a drawing facade over Skia](#give-a-headless-library-a-drawing-facade-over-skia)
- [Play a Lottie animation on a Skia head and on native WinUI](#play-a-lottie-animation-on-a-skia-head-and-on-native-winui)
- [Decimate incoming samples to a fixed point budget so redraw cost stays flat](#decimate-incoming-samples-to-a-fixed-point-budget-so-redraw-cost-stays-flat)
- [Tell the view model what its canvas is drawn on after the first paint](#tell-the-view-model-what-its-canvas-is-drawn-on-after-the-first-paint)
- [Hand a video presenter the window's graphics context on every paint](#hand-a-video-presenter-the-windows-graphics-context-on-every-paint)
- [Let go of the graphics context before its device goes away](#let-go-of-the-graphics-context-before-its-device-goes-away)
- [Rebuild an expensive effect chain only when its signature changes](#rebuild-an-expensive-effect-chain-only-when-its-signature-changes)
- [Deliver a frame capture from inside the paint handler to the command that asked for it](#deliver-a-frame-capture-from-inside-the-paint-handler-to-the-command-that-asked-for-it)

## Related blueprints

- [BLUEPRINTS-ViewsAndControls.md](BLUEPRINTS-ViewsAndControls.md) - the pages, custom controls and canvas hosts these renderers are placed in
- [BLUEPRINTS-MVVM.md](BLUEPRINTS-MVVM.md) - the view-model side: owning a painter, moving decode and bake work off the UI thread, and alerting then reverting when a backend fails
- [BLUEPRINTS-MediaAndVision.md](BLUEPRINTS-MediaAndVision.md) - when the pixels come from a camera or a tracker instead of a model file
- [BLUEPRINTS-Testing.md](BLUEPRINTS-Testing.md) - headless tests that pin camera math, matrix conventions and per-head gating

---

## Graphics and rendering

### Host an OpenGL scene in XAML with a GLCanvasElement subclass

**When you want this.** You want hardware-accelerated 3D, or any OpenGL drawing,
inside an ordinary page, on every head that can give you a GL context, without
writing native GL, EGL, WGL or GLX code of your own.

**The MVVM shape.** The control is self-contained and lives in a library: it
exposes dependency properties, drives a renderer through the base class's
GL-thread lifecycle, and turns pointer input into camera motion itself. The page
places it and binds. The view model holds the loaded scene object and the play
state and knows nothing about GL.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/ModelSceneGlCanvas.cs
public sealed class ModelSceneGlCanvas : GLCanvasElement
{
    // Orbit sensitivity: how many degrees the camera turns per pixel (DIP) of drag. The base
    // renders at the element's logical size, so drag deltas are measured in the same units.
    private const float OrbitDegreesPerPixel = 0.25f;

    // The dark solid clear colour behind the model (linear RGBA in [0, 1]).
    private static readonly (float R, float G, float B, float A) SolidBackground = (0.13f, 0.13f, 0.15f, 1f);

    // The framework-free shader renderer. It owns the OrbitCamera and knows nothing about the
    // element, the framebuffer, or pointer input; this control drives it through the
    // GLCanvasElement lifecycle (Init/RenderOverride/OnDestroy) on the GL thread.
    private readonly IModelSceneRenderer _renderer = new GlModelSceneRenderer();

    private bool _dragging;
    private double _lastX;
    private double _lastY;

    /// <summary>Creates the preview control and wires its pointer (rotate/zoom) input.</summary>
    // getWindowFunc is only used on WinUI; on CodeBrix.Platform heads it is null.
    public ModelSceneGlCanvas() : base(null)
    {
        _renderer.BackgroundColor = SolidBackground;

        PointerPressed += OnPointerPressed;
        PointerMoved += OnPointerMoved;
        PointerReleased += OnPointerReleased;
        PointerCaptureLost += OnPointerCaptureLost;
        PointerWheelChanged += OnPointerWheelChanged;
    }

    /// <summary>
    /// Identifies the <see cref="Model"/> dependency property — the 3D model to preview, or
    /// <see langword="null"/> to clear it.
    /// </summary>
    public static readonly DependencyProperty ModelProperty =
        DependencyProperty.Register(
            nameof(Model),
            typeof(LoadedModel),
            typeof(ModelSceneGlCanvas),
            new PropertyMetadata(null, OnModelChanged));

    /// <summary>
    /// The 3D model to preview, or <see langword="null"/> to show an empty scene. Set this
    /// (typically via a binding); the camera re-frames to each new model automatically.
    /// </summary>
    public LoadedModel? Model
    {
        get => (LoadedModel?)GetValue(ModelProperty);
        set => SetValue(ModelProperty, value);
    }

    private static void OnModelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var canvas = (ModelSceneGlCanvas)d;

        // Re-frame each new model from the same default angle/margins the app has always used,
        // even if the user had orbited/zoomed the previous one.
        ApplyDefaultFraming(canvas._renderer.Camera);
        canvas._renderer.SetModel(e.NewValue as LoadedModel, frameCamera: true);
        canvas.Invalidate();
        // ...
    }

    private bool _rendererInitialized;

    /// <inheritdoc />
    protected override void Init(GL gl) => EnsureInitialized(gl);

    // Compiles the renderer's GL resources exactly once. Called from both Init and RenderOverride
    // so it does not matter which the host invokes first: GLCanvasElement does not guarantee Init
    // runs before the first RenderOverride on every head (e.g. a canvas that starts collapsed).
    private void EnsureInitialized(GL gl)
    {
        if (_rendererInitialized)
        {
            return;
        }
        _renderer.Initialize(gl);
        _rendererInitialized = true;
    }

    /// <inheritdoc />
    protected override void RenderOverride(GL gl)
    {
        // Defensive: GLCanvasElement calls Init before the first RenderOverride, but initializing
        // here too (idempotent) keeps the control robust against any host lifecycle ordering.
        EnsureInitialized(gl);

        // Every OpenGL element of the window shares this GL context, so save the
        // state we touch and restore it afterwards (the GLCanvasElement contract). The base has
        // already bound the off-screen framebuffer and set the viewport before calling us.
        var depthWasEnabled = gl.IsEnabled(EnableCap.DepthTest);
        var cullWasEnabled = gl.IsEnabled(EnableCap.CullFace);
        try
        {
            _renderer.Render(gl, (uint)RenderSize.Width, (uint)RenderSize.Height);
        }
        finally
        {
            if (depthWasEnabled) { gl.Enable(EnableCap.DepthTest); } else { gl.Disable(EnableCap.DepthTest); }
            if (cullWasEnabled) { gl.Enable(EnableCap.CullFace); } else { gl.Disable(EnableCap.CullFace); }
            gl.BindVertexArray(0);
            gl.UseProgram(0);
        }
    }

    /// <inheritdoc />
    protected override void OnDestroy(GL gl)
    {
        _renderer.Uninitialize(gl);
        _rendererInitialized = false;
    }
    // ...
}
```

```xml
<!-- From CodeBrix.Samples/KenneyAssetBrowser/src/KenneyAssetBrowser.UI/Views/MainPage.xaml -->
<!-- 3D models: a self-contained GL canvas that draws the bound model
     and handles rotate/zoom itself; animated models additionally
     bind their baked clip and play state -->
<render:ModelSceneGlCanvas x:Name="ModelCanvas"
                           Model="{d:Binding CurrentModel}"
                           AnimationClip="{d:Binding CurrentAnimationClip}"
                           IsAnimationPlaying="{d:Binding IsAnimationPlaying}"
                           Visibility="{d:Binding ModelViewerVisibility}" />
```

The view-model side is a plain property plus a change notification, with the parse
done off the UI thread by a loader the view model resolved rather than
constructed:

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs
/// <summary>The model shown in the 3D preview (null while browsing); the preview control binds to this.</summary>
public LoadedModel CurrentModel => _currentModel;
// ...
private async Task OpenModelViewAsync(PolyHavenAsset asset, DownloadedModel downloaded)
{
    DownloadStatusText = $"Loading “{asset.Name ?? downloaded.Slug}”…";

    //Parse the glTF and gather its stats off the UI thread; GPU upload happens lazily
    //at first paint.
    var (model, stats) = await Task.Run(() =>
    {
        var loaded = _modelLoader.LoadFile(downloaded.GltfPath);
        return (loaded, ModelFileStats.FromLoadedModel(loaded, downloaded.ModelFolder));
    });

    // Hand the model to the preview control via its bound CurrentModel; the control frames
    // the camera and repaints itself. The GPU upload happens lazily at its first render.
    _currentModel = model;
    // ...
    NotifyPropertyChanged(nameof(CurrentModel));
    IsModelViewActive = true;
}
```

**Where to look.**
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/ModelSceneGlCanvas.cs`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/ModelSceneGlCanvas.cs`
`PolyHavenBrowser/src/PolyHavenBrowser.UI/Views/MainPage.xaml` and
`PolyHavenBrowser/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Models/IModelLoader.cs`

**Sharp edges.**
- Initialization must be idempotent and called from both `Init` and
  `RenderOverride`, because the base does not guarantee `Init` runs first on every
  head. A canvas that starts collapsed is the case the code calls out.
- All the OpenGL elements of a window share one GL context, so every state the
  render touches - depth test, face culling, the bound vertex array, the program -
  is saved and restored in a `finally`. That is the element's contract, and the
  `finally` matters so a renderer exception cannot leave the context in a state the
  next element did not choose. The head's own drawing does not use this context.
- The base binds the off-screen framebuffer and sets the viewport before calling
  the render override; do not do it again. `RenderSize` is the size to render at.
- The base constructor takes a window accessor that only matters on WinUI; pass
  null on the platform heads.
- `Invalidate()` coalesces to one paint per frame, so calling it from every
  pointer move is fine.
- When GL initialization fails outright, tell the user rather than showing an
  empty pane; see the bridge area.
- The loader is an interface the view model asks the resolver for, so the parse
  step can be stood in for; the control, the renderer and the GL context stay out
  of that seam entirely.

### Keep the GL renderer framework-free behind an interface

**When you want this.** You want the drawing code unit-testable, swappable and
readable without a XAML type in sight, and the control to be nothing but lifecycle
and input.

**The MVVM shape.** The renderer interface mirrors the canvas lifecycle exactly
and says which thread each member is called on. The control owns the interface;
the concrete shader renderer knows nothing about the element, the framebuffer or
pointer input, which is what also lets an off-screen pipeline drive the same
renderer.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/IModelSceneRenderer.cs
/// <summary>
/// A framework-free OpenGL renderer for previewing one <see cref="LoadedModel"/> with an
/// orbit camera. The lifecycle mirrors the Graphics3DGL <c>GLCanvasElement</c> contract:
/// the host element calls <see cref="Initialize"/> from its <c>Init(GL)</c>,
/// <see cref="Render"/> from <c>RenderOverride(GL)</c>, and <see cref="Uninitialize"/>
/// from <c>OnDestroy(GL)</c> — all on the GL thread. <see cref="SetModel"/> may be called
/// from any thread; the model is uploaded on the next render.
/// </summary>
public interface IModelSceneRenderer
{
    /// <summary>The orbit camera driven by the host's pointer/scroll input.</summary>
    OrbitCamera Camera { get; }

    /// <summary>The background clear color as linear RGBA in [0, 1].</summary>
    (float R, float G, float B, float A) BackgroundColor { get; set; }

    /// <summary>
    /// Sets the model to display (or <see langword="null"/> to clear). Takes effect on the
    /// next <see cref="Render"/>; when <paramref name="frameCamera"/> is true the camera is
    /// re-framed to the model's bounds at that time.
    /// </summary>
    void SetModel(LoadedModel? model, bool frameCamera = true);

    /// <summary>
    /// Queues one baked animation frame's vertex data (aligned with the current model's
    /// primitives) to overwrite the vertex buffers at the next render, or <see langword="null"/>
    /// to leave them as they are. May be called from any thread.
    /// </summary>
    void SetFrameVertices(IReadOnlyList<ModelFramePrimitive>? frame);

    /// <summary>Compiles shaders and creates GL resources. Call once, on the GL thread.</summary>
    void Initialize(GL gl);

    /// <summary>Renders the scene into the currently bound framebuffer at the given pixel size.</summary>
    void Render(GL gl, uint width, uint height);

    /// <summary>Deletes all GL resources. Call once when the canvas is destroyed, on the GL thread.</summary>
    void Uninitialize(GL gl);
}
```

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/GlModelSceneRenderer.cs
/// <inheritdoc />
public void SetModel(LoadedModel? model, bool frameCamera = true)
{
    lock (_pendingLock)
    {
        _pendingModel = model;
        _pendingFrameCamera = frameCamera;
        _hasPendingModel = true;
    }
}
```

**Where to look.**
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/IModelSceneRenderer.cs`
and `GL/GlModelSceneRenderer.cs`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/IModelSceneRenderer.cs`

**Also shown by.**
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Shots/ModelShotRenderer.cs`
(the same renderer driven into an off-screen framebuffer for a document)

**Sharp edges.**
- The setter that can be called from any thread never touches GL: it stashes the
  new data behind a lock, and all buffer creation and deletion happens inside the
  render call on the GL thread. That is what makes the "any thread" promise safe.
- The previous scene's buffers and textures are released before the new upload, in
  the same GL-thread call.
- Uniform locations are cached once at link time rather than looked up per frame.
- The camera math has no GL dependency at all, which is why it has a full unit-test
  file.

### Pick the shader version header for desktop GL or GLES at runtime

**When you want this.** One set of shaders that must run on every head, where some
give you desktop OpenGL and others give you OpenGL ES.

**The MVVM shape.** Renderer-internal. Keep the shader bodies version-agnostic and
prepend the header after probing the live context.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/GlModelSceneRenderer.cs
public void Initialize(GL gl)
{
    ArgumentNullException.ThrowIfNull(gl);

    // The same shader source runs on desktop OpenGL and OpenGL ES; only the #version header
    // differs, so we detect the context type and prepend the right one.
    var isGles = (gl.GetStringS(StringName.Version) ?? string.Empty)
        .Contains("OpenGL ES", StringComparison.OrdinalIgnoreCase);
    var header = isGles ? "#version 300 es\n" : "#version 330 core\n";

    // Compile the vertex + fragment shaders and link them into a program.
    var vertexShader = CompileShader(gl, ShaderType.VertexShader, header + VertexShaderBody);
    var fragmentShader = CompileShader(gl, ShaderType.FragmentShader, header + FragmentShaderBody);
    // ... link, check LinkStatus, then cache every uniform location once ...
}
```

**Where to look.**
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/GlModelSceneRenderer.cs`

**Also shown by.**
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/GlModelSceneRenderer.cs`
(whose class summary names the mapping: WGL and GLX give desktop GL, while ANGLE,
Wayland EGL and the framebuffer wrapper give GLES)

**Sharp edges.**
- Open the fragment shader body with a precision qualifier, which desktop GL
  accepts and GLES requires, so the same body works under both headers.
- Throw with the driver's info log when compilation or linking fails. A silent
  black canvas is much harder to diagnose.

### Share one camera and one matrix convention across graphics APIs

**When you want this.** Your scene looks right head-on but goes flat, or depth
stops working, as soon as the camera is rotated off an axis - or you have more
than one backend and want the camera math written once.

**The MVVM shape.** The camera lives in the headless library, is owned by
whichever renderer is active, and is exposed up the chain so pointer input drives
it identically regardless of backend. The matrices go to the GPU untransposed.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/GlModelSceneRenderer.cs
// MVP = view * projection (node transforms are baked at load time). System.Numerics
// stores matrices row-major; uploading with transpose=false makes GL read that
// row-major data as its own column-major layout, which is exactly the transpose GL
// needs. Calling Matrix4x4.Transpose here as well would double-transpose and flatten
// the depth axis for any non-axis-aligned camera.
var mvp = Camera.GetViewMatrix() * Camera.GetProjectionMatrix(width / (float)height);
gl.UniformMatrix4(_mvpLocation, 1, false, (float*)&mvp);
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Cameras/OrbitCamera.cs
/// <summary>Frames the camera on a bounding box, keeping the current yaw/pitch.</summary>
public void FitToBounds(Vector3 boundsMin, Vector3 boundsMax)
{
    Target = (boundsMin + boundsMax) * 0.5f;
    var radius = Math.Max((boundsMax - boundsMin).Length() * 0.5f, 0.001f);
    // Distance so the bounding sphere fits the vertical fov, with FitMargin of headroom.
    Distance = radius / MathF.Sin(FovDegrees * MathF.PI / 360f) * FitMargin;
}
```

**Where to look.**
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/GlModelSceneRenderer.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Cameras/OrbitCamera.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/RENDERING-PIPELINE.md`

**Sharp edges.**
- Do not add a transpose. GLSL, WGSL, SPIR-V and MSL all read a four-by-four matrix
  column-major, which already applies the transpose that .NET's row-major storage
  needs. Transposing again silently flattens the depth axis, and only for rotated
  cameras, so an axis-aligned test view hides the bug entirely.
- The regression test that pins it uses a rotated camera on purpose and tries both
  draw orders; it exists once per renderer. See the testing area.
- There is no per-node model matrix in these samples: the loader bakes node world
  transforms into the vertex data, so one shared matrix draws everything.
- The projection maps depth to the zero-to-one range, which is the native range of
  WebGPU, Vulkan and Metal; desktop GL merely wastes half of its own range on it.

### Frame the camera automatically on each newly bound model

**When you want this.** Every model you load should appear well composed, at a
consistent angle, whatever the user did to the previous one.

**The MVVM shape.** The element resets framing in its dependency-property
callback; the camera exposes the framing policy as properties so a document
pipeline can choose different ones.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/ModelSceneGlCanvas.cs
// The starting camera framing for every model: a gentle three-quarter angle that sits the
// model a little low in the frame. Applied before framing so FitToModel uses these margins.
private static void ApplyDefaultFraming(OrbitCamera camera)
{
    camera.FovDegrees = 45f;
    camera.YawDegrees = 30f;
    camera.PitchDegrees = 15f;
    camera.FitMargin = 0.73f;
    camera.VerticalFramingBias = 0.22f;
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Cameras/OrbitCamera.cs
/// <summary>Frames the camera on a model's bounding box, keeping the current yaw/pitch.</summary>
public void FitToModel(LoadedModel model)
{
    ArgumentNullException.ThrowIfNull(model);
    FitToBounds(model.BoundsMin, model.BoundsMax);
    //Orbit around the centroid when the model provides one, so a model with a sparse
    //extremity rotates in place instead of swinging around the bounding-box center. Raise
    //the look-at point by VerticalFramingBias so the model can sit lower in the view.
    var radius = MathF.Max((model.BoundsMax - model.BoundsMin).Length() * 0.5f, 0.001f);
    Target = (model.Pivot ?? model.BoundsCenter) + new Vector3(0f, radius * VerticalFramingBias, 0f);
}
```

**Where to look.**
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Cameras/OrbitCamera.cs`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/ModelSceneGlCanvas.cs`

**Sharp edges.**
- Framing on the vertex centroid rather than the bounding-box center keeps a model
  with one sparse extremity rotating in place.
- Derive the near and far planes from the current distance, so a model at any
  scale keeps usable depth precision.
- Clamp pitch, distance and field of view inside the camera, so the element does
  not have to guard any of it.
- Set framing before handing over the model: framing is applied when the pending
  model is taken up at render time.

### Draw translucent surfaces in a second pass with depth writes off

**When you want this.** Glass in your scene is hiding what is behind it instead of
showing it.

**The MVVM shape.** Renderer-internal. Classify materials at load time, then draw
twice: opaque first with depth writes on, then the translucent primitives with
blending and depth writes off.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/GlModelSceneRenderer.cs
// Two passes over the primitives: opaque (and mask) first with depth writes on, then the
// translucent (BLEND) primitives over them with blending and depth writes off, so
// glass-like surfaces show what's behind them instead of occluding it. BLEND primitives
// are not depth-sorted - fine for the small amount of transparent geometry these preview
// models carry.
DrawPrimitives(gl, blendPass: false);

gl.Enable(EnableCap.Blend);
// Straight-alpha "over": colour is weighted by source alpha, while the alpha channel
// accumulates coverage (One, OneMinusSrcAlpha) so a region already opaque behind the
// glass stays opaque.
gl.BlendFuncSeparate(
    BlendingFactor.SrcAlpha, BlendingFactor.OneMinusSrcAlpha,
    BlendingFactor.One, BlendingFactor.OneMinusSrcAlpha);
gl.DepthMask(false);
DrawPrimitives(gl, blendPass: true);
gl.DepthMask(true);
gl.Disable(EnableCap.Blend);
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Models/GltfModelLoader.cs
// ...plus KHR_materials_transmission glass (e.g. a camera's lens/flash/viewfinder),
// which is alphaMode OPAQUE yet see-through. This preview doesn't implement real
// transmission/refraction, so treat any transmissive material as translucent and render it
// with the same fixed preview opacity as BLEND surfaces, rather than as an opaque solid.
// FindChannel("Transmission") returns a channel only when the extension is present (glTF
// exporters write it only for actual glass), so its presence is a reliable glass signal.
if (alphaMode == ModelAlphaMode.Opaque && material.FindChannel("Transmission") is not null)
{
    alphaMode = ModelAlphaMode.Blend;
}
```

**Where to look.**
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/GL/GlModelSceneRenderer.cs`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Models/GltfModelLoader.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Models/ModelMaterial.cs`

**Sharp edges.**
- glTF marks glass two ways and the second is easy to miss: a blend alpha mode,
  and a transmission extension on an otherwise opaque material.
- Exporters commonly mark glass as blended while leaving the base-color alpha
  fully opaque, so honoring the file alone still gives you a solid pane. A fixed
  preview opacity multiplied onto whatever real alpha the material carries fixes
  it, and riding it in the existing base-color alpha means no shader change.
- The alpha channel must accumulate coverage, or a region already opaque behind
  the glass loses its opacity when the frame is composited onto Skia.
- Blended primitives are deliberately not depth-sorted; that is acceptable for the
  small amount of transparent geometry preview models carry.
- Face culling is disabled outright in these renderers, because low-poly models
  frequently rely on double-sided rendering.
- Vulkan expresses the same thing as a second pipeline with blending enabled and
  depth writes disabled, drawn after the opaque pass.

### Render off screen product shots on the head own GL context

**When you want this.** You need high-resolution stills of your 3D scene for a
document or an export, at a size the on-screen canvas never has.

**The MVVM shape.** The view model orchestrates in ordered stages with a bound
status line; GL work stays on the UI thread inside a `using` over the context,
while the CPU-only work around it runs on `Task.Run`. When no context can be
created, the pipeline still completes with a thumbnail-led result.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs
//Stage 2: build the photography sets (pure CPU — off the UI thread).
var scenes = await Task.Run(() => (
    Tabletop: ShotSceneBuilder.Build(model, stages.Tabletop),
    Light: ShotSceneBuilder.Build(model, stages.Light),
    Dark: ShotSceneBuilder.Build(model, stages.Dark)));

//Stage 3: the product shots, on this head's off-screen GL context. GL work must
//  stay on the UI thread; MakeCurrent saves/restores the context that was current.
//  With no GL available the sheet still composes, led by the catalog thumbnail.
DocumentStatusText = "Rendering product shots…";
byte[] heroShot = null;
var galleryShots = new List<MarketingSheetShot>();
if (OffscreenGLContext.TryCreate(GetXamlRoot(), out var glContext))
{
    using (glContext)
    using (glContext.MakeCurrent())
    using (var shotRenderer = new ModelShotRenderer(glContext.Gl))
    {
        heroShot = shotRenderer.RenderPng(
            scenes.Tabletop, stages.Tabletop, ShotAngle.Hero, HeroShotWidth, HeroShotHeight);
        galleryShots.Add(new MarketingSheetShot("Front", shotRenderer.RenderPng(
            scenes.Light, stages.Light, ShotAngle.Front, GalleryShotWidth, GalleryShotHeight)));
        // ... Side, Back, Top ...
    }
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Shots/ModelShotRenderer.cs
//Rendered pixels per output pixel, per axis. 2 gives 4 samples per output pixel.
private const uint Supersample = 2;

//A conservative ceiling for the supersampled framebuffer, kept below every desktop
//  GL/GLES 3.0 implementation's minimum guarantees.
private const uint MaxFramebufferSide = 4096;
// ...
//Flips the GL-oriented (bottom-up) pixels the right way up, downscales the supersampled
//  frame to the requested output size, and encodes a PNG.
private static unsafe byte[] EncodePng(byte[] pixels, int frameWidth, int frameHeight, int width, int height)
{
    // ... row-reverse copy into an SKBitmap, ScalePixels with Mitchell resampling, then Encode ...
}
```

**Where to look.**
`PolyHavenBrowser/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Shots/ModelShotRenderer.cs`

**Sharp edges.**
- GL work must stay on the UI thread; the context's `MakeCurrent()` returns a
  disposable that saves the context that was current and restores it, so other GL
  code on the same thread is untouched afterwards.
- Read-back pixels are bottom-up. Flip them before encoding.
- A compatibility-first GL context may offer no multisampling, so supersample and
  downscale instead, with a conservative framebuffer-size ceiling.
- Every member of the shot renderer, disposal included, must be called on the
  thread where the context is current, which is why a `using` block is the only
  correct shape.

### Generate scene set dressing as ordinary geometry

**When you want this.** You want a studio floor, backdrop and contact shadow
behind a model, without adding a second rendering path to maintain.

**The MVVM shape.** A builder that returns a composite of the same primitive and
material types the loader produces, so one renderer pass draws model and set
together with correct depth and blending, and the model itself is never modified.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Shots/ShotSceneBuilder.cs
//The stage materials are appended after the model's, so the model primitives'
//  material indices stay valid untouched.
var floorMaterialIndex = model.Materials.Count;
var coveMaterialIndex = model.Materials.Count + 1;

// ... build the floor quad and the cove cylinder ...

var composite = new LoadedModel
{
    Name = model.Name,
    Primitives = primitives,
    Materials = materials,
    //The model's own bounds and pivot, so cameras frame the product, not the set.
    BoundsMin = model.BoundsMin,
    BoundsMax = model.BoundsMax,
    Pivot = model.Pivot,
};

return new ShotScene(composite, [floorPrimitive, covePrimitive], model.Primitives);
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Shots/ShotSceneBuilder.cs
/// <summary>
/// Points every stage normal straight at the light, so the stage renders fully,
/// evenly lit (its look comes from its baked textures, not from shading) while the
/// model keeps real form from the same light. Call before each shot, then re-set the
/// scene on the renderer so the changed normals re-upload.
/// </summary>
public void AimStageAtLight(Vector3 lightDirection)
{
    var direction = lightDirection == Vector3.Zero ? Vector3.UnitY : Vector3.Normalize(lightDirection);
    foreach (var primitive in StagePrimitives)
    {
        var normals = primitive.Normals;
        for (var i = 0; i < normals.Length; i += 3)
        {
            normals[i] = direction.X;
            normals[i + 1] = direction.Y;
            normals[i + 2] = direction.Z;
        }
    }
}
```

**Where to look.**
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Shots/ShotSceneBuilder.cs`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Shots/ShotStage.cs`

**Sharp edges.**
- Append the set's materials after the model's so every existing material index
  stays valid, and keep the composite's bounds and pivot as the model's, or the
  camera frames the furniture instead of the product.
- Mutating stage normals per shot means the scene must be re-set on the renderer
  before each shot so the changed data re-uploads.
- Baking the contact shadow into the floor texture rather than computing it is
  what keeps this a single-pass, shader-free addition.

### Swap the 3D graphics backend at run time from a dropdown

**When you want this.** You render with a GPU API and want the user, or a support
engineer, to pick between backends while the application is running, without
restarting and without every layer above the GPU knowing which one is active.

**The MVVM shape.** One interface is the seam. A selector registered as a
singleton owns the list of kinds, the per-platform gate and engine creation. The
view model exposes the selector's kinds as a bound list and the selection as a
bound property of that same enum type - the dropdown holds the values themselves,
not display strings that have to be looked back up - and its setter starts the
switch. Everything above the seam - painter, camera, model loading, XAML - is
unchanged by the choice.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/IModelRenderEngine.cs
public interface IModelRenderEngine : IDisposable
{
    /// <summary>
    /// The orbit camera the engine renders from. Drive it from pointer input, and set its
    /// framing (fov / margin / bias) before calling <see cref="SetModel"/>.
    /// </summary>
    OrbitCamera Camera { get; }

    /// <summary>
    /// A fixed world-space key-light direction for solid-shape shading, or <see langword="null"/>
    /// for a camera headlight (which double-sides the lighting, better for flat/foliage models).
    /// </summary>
    Vector3? FixedLightDirection { get; set; }

    /// <summary>
    /// Sets (or clears with <see langword="null"/>) the model to draw, re-framing the camera to
    /// it on the next render. Safe to call from any thread; the GPU upload happens at render time.
    /// </summary>
    void SetModel(LoadedModel model);

    /// <summary>
    /// Renders the current model at the given pixel size over the given background colour and
    /// returns the frame's pixels. Called on the render thread (the UI thread, from the Skia
    /// paint callback).
    /// </summary>
    /// <param name="width">The frame width in pixels.</param>
    /// <param name="height">The frame height in pixels.</param>
    /// <param name="background">The clear colour as linear RGBA in [0, 1]; an alpha of 0 clears transparent so a background can show through.</param>
    RenderedFrame RenderFrame(int width, int height, (float R, float G, float B, float A) background);
}

/// <summary>
/// The pixels produced by one <see cref="IModelRenderEngine.RenderFrame"/> call: tightly packed
/// RGBA bytes (4 per pixel, row-major).
/// </summary>
public readonly struct RenderedFrame
{
    // ...
    public RenderedFrame(byte[] rgba, int width, int height, bool isBottomUp)
    {
        Rgba = rgba;
        Width = width;
        Height = height;
        IsBottomUp = isBottomUp;
    }

    /// <summary>The RGBA pixels (<see cref="Width"/> * <see cref="Height"/> * 4 bytes).</summary>
    public byte[] Rgba { get; }

    /// <summary>The frame width in pixels.</summary>
    public int Width { get; }

    /// <summary>The frame height in pixels.</summary>
    public int Height { get; }

    /// <summary>
    /// Whether the first pixel row is the bottom of the image. OpenGL reads bottom-up, so its
    /// engine returns <see langword="true"/> and the Skia bridge flips the image vertically to
    /// match Skia's top-down surface. A top-down engine (e.g. some Vulkan setups) returns false.
    /// </summary>
    public bool IsBottomUp { get; }
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/IModelRenderEngineSelector.cs
public sealed class ModelRenderEngineSelector : IModelRenderEngineSelector
{
    private static readonly RenderEngineKind[] Kinds = [RenderEngineKind.WebGpu];

    /// <inheritdoc />
    public IReadOnlyList<RenderEngineKind> AvailableKinds => Kinds;

    /// <inheritdoc />
    public bool IsSupported(RenderEngineKind kind) => Kinds.Contains(kind);

    /// <inheritdoc />
    public IModelRenderEngine Create(RenderEngineKind kind, Func<XamlRoot> getXamlRoot)
    {
        if (!IsSupported(kind))
        {
            throw new NotSupportedException($"The {kind} rendering engine is not supported on this platform.");
        }

        return kind switch
        {
            RenderEngineKind.WebGpu => new WebGpuModelRenderEngineFactory().Create(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }
}
```

The WebGPU engine is the one in the build. The enum also names OpenGL, Vulkan and
Metal: their engines are kept in the repository, left out of the build by the
project file, and implement the same interface. Offering one is an entry in `Kinds`,
an arm in `Create` and, for an engine that is not for every head, a condition in
`IsSupported` (see the allow-list recipe below); nothing above the selector changes.

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs
/// <summary>The rendering engines shown in the dropdown (WebGPU first - the default).</summary>
public IReadOnlyList<RenderEngineKind> RenderEngineKinds =>
    _engineSelector?.AvailableKinds ?? Array.Empty<RenderEngineKind>();

/// <summary>
/// The rendering engine picked in the dropdown. Selecting an engine that is not supported
/// on this platform shows an alert and snaps the selection back; selecting a supported one
/// swaps the 3D engine and re-displays the current texture/model sample through it.
/// </summary>
public RenderEngineKind SelectedRenderEngine
{
    get => _selectedRenderEngine;
    set
    {
        if (value == _selectedRenderEngine) { return; }

        //Optimistic: show the new selection at once; SwitchEngineAsync reverts it if the
        //engine is unsupported or fails to initialize.
        SetEnumProperty(ref _selectedRenderEngine, value);
        _ = RunSwitchEngineAsync(value);
    }
}
```

```xml
<!-- From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.UI/Views/MainPage.xaml -->
<ComboBox Width="130" Height="36" VerticalAlignment="Center"
          a:AutomationProperties.AutomationId="RenderEngine"
          a:AutomationProperties.Name="Rendering engine"
          ItemsSource="{d:Binding RenderEngineKinds}"
          SelectedItem="{d:Binding SelectedRenderEngine, Mode=TwoWay}"
          IsEnabled="{d:Binding IsNotBusy}"
          Visibility="{d:Binding EngineSelectorVisibility}" />
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/IModelRenderEngine.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/IModelRenderEngineSelector.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/RENDERING-PIPELINE.md`

**Also shown by.**
`PalmVisualizer/src/PalmVisualizer.Core/ViewModels/MainViewModel.cs` and
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/VisualizerOption.cs` (a
header dropdown of six visualizers: one visual, Ethereal, through WebGPU - listed
first, and the default - or through GPU Skia, and four more drawn only with WebGPU;
the options carry their own display names, and the `SelectedVisualizer` setter stops
the current session and, while the visual is showing, starts one for the new choice
at once - see
[Let a rendering session put its own view into the page's panel](#let-a-rendering-session-put-its-own-view-into-the-pages-panel))

**Sharp edges.**
- The selector replaces the older shape of registering one fixed engine factory in
  the container; the per-backend factories still exist but are used inside the
  selector.
- Creation hands back a fresh engine and the caller owns and disposes it. Dispose
  the old painter, which disposes its engine, only after the new one is built.
- An unsupported kind may still be listed: the view model alerts and snaps back
  rather than hiding the option, so the user learns why it is unavailable; see the
  alert-and-revert blueprint in the view-model area, and pre-warm the new backend off
  the UI thread before swapping.
- The setter shows the new selection at once and the switch reverts it on failure,
  so the revert writes the backing field and raises the notification by hand -
  going back through the setter would start a second switch.

### Gate an optional graphics backend to specific heads with an allow list

**When you want this.** A capability works only on some heads and you want a
predictable, testable policy rather than a driver probe that might half-succeed on a
head you never validated.

**The MVVM shape.** The policy lives in the headless library as a static class
with a pure support function plus a cached detection of the running head. The view
model never sniffs the platform itself; it asks the selector, which asks the
policy. In PolyHavenBrowser_viewer_only the Vulkan engine behind this gate is not part
of the build, so the selector does not consult the list; the policy itself is built
and tested.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Vulkan/VulkanPlatformSupport.cs
public static class VulkanPlatformSupport
{
    // Head runtime assembly names (exactly one is loaded per app) all start like this. What follows
    // is compared as a whole: "Linux" is also the start of "Linux.FrameBuffer", which is another head.
    private const string HeadAssemblyPrefix = "CodeBrix.Platform.UI.Runtime.Skia.";

    private static readonly Lazy<PlatformHead> DetectedHead = new(DetectCurrentHead);

    /// <summary>Whether Vulkan rendering is okayed for the given platform head.</summary>
    public static bool IsSupported(PlatformHead head) => head switch
    {
        PlatformHead.Linux => true,
        PlatformHead.Windows => true,
        _ => false,
    };

    /// <summary>Whether Vulkan rendering is okayed for the platform the app is running on.</summary>
    public static bool IsCurrentPlatformSupported => IsSupported(CurrentHead);

    /// <summary>The platform head the app is running on (detected once, then cached).</summary>
    public static PlatformHead CurrentHead => DetectedHead.Value;

    /// <summary>
    /// Classifies a CodeBrix.Platform head runtime assembly name (e.g.
    /// <c>CodeBrix.Platform.UI.Runtime.Skia.Linux</c>), returning
    /// <see cref="PlatformHead.Unknown"/> for anything that is not a head runtime.
    /// </summary>
    public static PlatformHead ClassifyAssemblyName(string? assemblyName)
    {
        if (assemblyName is null || !assemblyName.StartsWith(HeadAssemblyPrefix, StringComparison.Ordinal))
        {
            return PlatformHead.Unknown;
        }

        return assemblyName[HeadAssemblyPrefix.Length..] switch
        {
            "Linux" => PlatformHead.Linux,
            "Linux.FrameBuffer" => PlatformHead.LinuxFrameBuffer,
            "MacOS" => PlatformHead.MacOS,
            "Windows" => PlatformHead.Windows,
            _ => PlatformHead.Unknown,
        };
    }
    // ...
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Vulkan/VulkanPlatformSupport.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Metal/MetalPlatformSupport.cs`

**Sharp edges.**
- The class comments call this out as a deliberate policy list, not a driver
  probe: an API is never even attempted on a platform that has not been okayed.
- Detection is a one-time scan of loaded assemblies for a head runtime assembly
  name, so the library needs no reference to any head. What follows the common
  prefix is compared as a whole, because `Linux` is also the beginning of
  `Linux.FrameBuffer`, which is another head. X11 and Wayland are one head and
  cannot be told apart this way.
- An unrecognized host classifies as unknown and is conservatively unsupported,
  which is also what a unit-test host is; there is a test asserting exactly that.
- The Metal gate adds a process-architecture condition, keyed off the process
  rather than the machine so a translated process is classified correctly.

### Render an OpenGL scene off screen and composite it onto a Skia canvas

**When you want this.** You want real GPU 3D inside an ordinary XAML page on every
head, without writing any platform GL loader code and without disturbing any other
code that uses OpenGL on the same thread.

**The MVVM shape.** The engine is a plain class behind the engine interface; it is
created by the view model and driven from a painter, which the page calls from its
paint handler. The only thing the page supplies is a XAML root, and it supplies it
as an accessor. In PolyHavenBrowser_viewer_only this engine is kept in the repository
but is not part of the build: the application draws through the same interface with
WebGPU, which owns its device and needs no XAML root (see
`Display/WebGpuModelRenderEngine.cs`). PolyHavenBrowser's product shots use the same
`OffscreenGLContext` in a running application.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/OpenGlModelRenderEngine.cs
public RenderedFrame RenderFrame(int width, int height, (float R, float G, float B, float A) background)
{
    // Create the off-screen context on first use, from the hosting page's XamlRoot. This runs
    // on the render thread (the Skia paint callback), so the XamlRoot accessor is valid here.
    if (_context == null)
    {
        var xamlRoot = _getXamlRoot()
            ?? throw new InvalidOperationException(
                "A XamlRoot is required to create the offscreen OpenGL context, but none was available.");
        if (!OffscreenGLContext.TryCreate(xamlRoot, out _context))
        {
            throw new InvalidOperationException(
                "The running head does not provide a native OpenGL context for offscreen rendering.");
        }
    }

    // MakeCurrent() saves whatever context the host head had current and restores it when the
    // returned scope is disposed, so this engine never disturbs the head's own renderer even
    // though they share a thread.
    using (_context.MakeCurrent())
    {
        var gl = _context.Gl;

        // One-time GL setup: compile shaders and link the program.
        if (!_rendererInitialized)
        {
            _renderer.Initialize(gl);
            _rendererInitialized = true;
        }

        // Make sure we have a framebuffer (colour + depth) of the requested size.
        EnsureFramebuffer(gl, (uint)width, (uint)height);

        // Draw the model into our framebuffer over the requested background colour.
        _renderer.BackgroundColor = background;
        gl.BindFramebuffer(FramebufferTarget.Framebuffer, _framebuffer);
        _renderer.Render(gl, (uint)width, (uint)height);

        // Copy the rendered pixels from the GPU back to CPU memory (RGBA8). This GPU->CPU
        // sync is the main per-frame cost - it is why interaction drops frames rather than
        // lowering resolution.
        var pixels = new byte[width * height * 4];
        gl.ReadPixels(0, 0, (uint)width, (uint)height, PixelFormat.Rgba, PixelType.UnsignedByte, pixels.AsSpan());
        gl.BindFramebuffer(FramebufferTarget.Framebuffer, 0);

        // OpenGL's first pixel row is the bottom of the image; flag that so the Skia bridge
        // flips it to match Skia's top-down surface.
        return new RenderedFrame(pixels, width, height, isBottomUp: true);
        // Disposing the MakeCurrent() scope hands the thread's GL state back to the host head.
    }
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/OpenGlModelRenderEngine.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/WebGpuModelRenderEngine.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/RENDERING-PIPELINE.md`

**Also shown by.**
`PolyHavenBrowser/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs`
(see [Render off screen product shots on the head own GL context](#render-off-screen-product-shots-on-the-head-own-gl-context))

**Sharp edges.**
- A GL context must be created and used on the thread that renders. That is why
  the engine takes an accessor and not a value, and why the context is created
  lazily inside the first render rather than in the constructor. Constructing the
  engine stays cheap and thread-agnostic.
- The framebuffer, color renderbuffer and depth renderbuffer are recreated on
  every size change and the status checked; without the depth attachment 3D
  geometry does not occlude correctly.
- Disposal also has to happen with the context current, so `Dispose()` re-enters
  the make-current scope before deleting anything.
- The read-back is the main per-frame cost, which is why this application drops
  frames under load rather than lowering resolution.

### Add a self contained Vulkan renderer that needs no shader toolchain

**When you want this.** You want a second GPU backend that cannot possibly collide
with the head's renderer, and you do not want a shader compiler to become a build
prerequisite.

**The MVVM shape.** The whole Vulkan stack lives in the headless rendering
library. The display layer contributes only a thin adapter that implements the
engine interface and reports the frame's orientation. The renderer and its adapter are
kept in the repository but are not part of the application's build, which draws with
WebGPU.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/VulkanModelRenderEngine.cs
public sealed class VulkanModelRenderEngine : IModelRenderEngine
{
    private readonly VulkanSceneRenderer _renderer = new();

    /// <inheritdoc />
    public OrbitCamera Camera => _renderer.Camera;

    /// <inheritdoc />
    public Vector3? FixedLightDirection
    {
        get => _renderer.FixedLightDirection;
        set => _renderer.FixedLightDirection = value;
    }

    /// <inheritdoc />
    public void SetModel(LoadedModel model) => _renderer.SetModel(model);

    /// <inheritdoc />
    public RenderedFrame RenderFrame(int width, int height, (float R, float G, float B, float A) background)
    {
        var pixels = _renderer.RenderFrame(width, height, background);

        // The renderer keeps the camera's GL-convention matrices unmodified, and Vulkan's
        // clip-space Y points the other way - so its readback is a bottom-up image just like
        // GL's, and the same Skia flip applies (see the VulkanSceneRenderer class remarks).
        return new RenderedFrame(pixels, width, height, isBottomUp: true);
    }

    /// <inheritdoc />
    public void Dispose() => _renderer.Dispose();
}

/// <summary>Creates <see cref="VulkanModelRenderEngine"/> instances.</summary>
public sealed class VulkanModelRenderEngineFactory : IModelRenderEngineFactory
{
    /// <inheritdoc />
    public IModelRenderEngine Create() => new VulkanModelRenderEngine();
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/VulkanModelRenderEngine.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Vulkan/VulkanSceneRenderer.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Vulkan/VulkanShaders.cs`

**Sharp edges.**
- Vulkan has no ambient thread state, so the renderer owns instance, devices,
  queue, command pool, off-screen color and depth images, render pass, pipelines,
  sampler, per-model buffers and textures, and the read-back. It never touches a
  window system, so it cannot collide with the head.
- Shaders are pre-compiled SPIR-V embedded as static word arrays with the source
  alongside in comments, so no shader compiler is needed at build or run time; the
  file's documentation records how to regenerate them.
- Per-draw values ride in one push-constant block shared by both stages, and a
  white fallback texture is bound for untextured materials because Vulkan still
  requires a valid sampler in the set.
- A runtime-availability probe exists for tests; the application itself uses the
  allow list plus a pre-warm render.

### Add a direct to Metal renderer with no NuGet package or Apple bindings

**When you want this.** You want a macOS GPU backend and would rather call the
Objective-C runtime yourself than take on a managed Apple binding dependency.

**The MVVM shape.** Identical to the Vulkan case: the whole stack is in the
headless library, and the display layer contributes a thin adapter plus its
factory. Here too the source is kept in the repository and is not part of the
application's build.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Metal/MetalInterop.cs
internal static unsafe class MetalInterop
{
    private const string Objc = "/usr/lib/libobjc.A.dylib";
    private const string Metal = "/System/Library/Frameworks/Metal.framework/Metal";

    // ---- Objective-C runtime + Metal framework entry points -------------------------------

    [DllImport(Objc, EntryPoint = "objc_getClass")]
    private static extern IntPtr objc_getClass([MarshalAs(UnmanagedType.LPUTF8Str)] string name);

    [DllImport(Objc, EntryPoint = "sel_registerName")]
    private static extern IntPtr sel_registerName([MarshalAs(UnmanagedType.LPUTF8Str)] string name);

    [DllImport(Metal, EntryPoint = "MTLCreateSystemDefaultDevice")]
    internal static extern IntPtr MTLCreateSystemDefaultDevice();

    // ---- objc_msgSend, one concrete signature per call shape (never a struct return) ------

    [DllImport(Objc, EntryPoint = "objc_msgSend")]
    internal static extern IntPtr Send(IntPtr receiver, IntPtr selector);

    [DllImport(Objc, EntryPoint = "objc_msgSend")]
    internal static extern void SendV(IntPtr receiver, IntPtr selector);

    // ...
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/MetalModelRenderEngine.cs
public RenderedFrame RenderFrame(int width, int height, (float R, float G, float B, float A) background)
{
    var pixels = _renderer.RenderFrame(width, height, background);

    // Unlike GL and Vulkan, Metal's clip-space Y points up while its framebuffer origin is
    // top-left, so the readback is already top-down - no Skia flip needed (see the
    // MetalSceneRenderer class remarks).
    return new RenderedFrame(pixels, width, height, isBottomUp: false);
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Metal/MetalInterop.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Metal/MetalSceneRenderer.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/MetalModelRenderEngine.cs`

**Sharp edges.**
- Never call an Objective-C method that returns a struct by value. That is the one
  place the message-send calling convention differs between Apple Silicon and
  Intel or translated processes. Every message here returns a pointer or void, or
  takes a struct only as an argument, so one entry point serves both
  architectures.
- Every transfer between GPU and CPU goes through a shared-storage staging buffer
  blitted to and from a private texture, which behaves identically on Apple
  Silicon, Intel and under translation, unlike shared or managed textures whose
  availability splits by GPU family. Buffer-to-texture blits require row
  alignment, so staging rows are padded and de-padded.
- Metal compiles its shading language from source at run time, so the shader file
  is just a string and no artifact is pre-baked - simpler than the Vulkan case.
- Metal enum values are declared as plain integer constants in the renderer, so no
  headers are needed.

### Composite engine pixels onto Skia with the right vertical orientation

**When you want this.** You read pixels back from a GPU API and draw them on a
Skia canvas, and you need one compositing path that is correct for backends with
different framebuffer origins.

**The MVVM shape.** The painter is API-agnostic. It asks the engine for a frame,
reads the frame's own orientation flag and flips only when the flag says so. Each
engine declares its orientation; nothing else in the application knows about it.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/ModelScenePainter.cs
public void Paint(SKCanvas canvas, SKImageInfo info)
{
    if (_disposed || info.Width <= 0 || info.Height <= 0)
    {
        return;
    }

    // When a background texture is present, render the model over a transparent clear so it
    // composites onto the texture we draw behind it; otherwise use the solid dark colour.
    var hasBackground = _backgroundBitmap != null;
    var background = hasBackground ? (0f, 0f, 0f, 0f) : SolidBackground;

    // The engine does all the API-specific work and hands back RGBA pixels.
    var frame = _engine.RenderFrame(info.Width, info.Height, background);

    DrawFrame(canvas, info, frame);
}

// Composites one engine frame onto the Skia canvas: the darkened background texture first,
// then the rendered model (flipped if the engine's pixels are bottom-up, as OpenGL's are).
private void DrawFrame(SKCanvas canvas, SKImageInfo info, RenderedFrame frame)
{
    var sampling = new SKSamplingOptions(SKFilterMode.Linear);

    DrawBackground(canvas, info, sampling);

    // Straight (unpremultiplied) alpha so a transparent clear lets the background show through.
    var imageInfo = new SKImageInfo(frame.Width, frame.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
    using var image = SKImage.FromPixelCopy(imageInfo, frame.Rgba);

    canvas.Save();
    if (frame.IsBottomUp)
    {
        // The engine's first pixel row is the bottom of the image; flip vertically to match
        // Skia's top-down surface.
        canvas.Scale(1f, -1f);
        canvas.Translate(0f, -info.Height);
    }
    canvas.DrawImage(image, new SKRect(0, 0, info.Width, info.Height), sampling);
    canvas.Restore();
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/ModelScenePainter.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/IModelRenderEngine.cs`

**Sharp edges.**
- OpenGL's first pixel row is the image bottom. Vulkan's clip-space Y points down,
  which with the same matrices makes its read-back come out inverted too, so it
  shares the flip. The clip-space Y of WebGPU and of Metal points up while their
  framebuffer origin is top-left, so their read-back is already the right way up.
- Use unpremultiplied alpha, or the transparent clear used behind a background
  texture will not composite correctly.
- This painter always renders at full canvas resolution; smoothness under load
  comes from dropping frames, not from lowering resolution.

### Paint a CPU ray traced panorama into an SKBitmap

**When you want this.** You need an interactive image-based view that must work
even on a head with no GPU, or a fallback path that is entirely CPU-side.

**The MVVM shape.** A second painter implementation behind the same interface. The
page and the view model treat it exactly like the 3D painter; only the view model
knows which one is current, and it hides the backend dropdown while this one is
active. The painter holds two renderers with one job: a WebGPU one it prefers, and the
CPU ray tracer it falls back to when WebGPU cannot start or a frame fails. Both fill
the same bitmap, so nothing after that line knows which one ran.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/PanoramaScenePainter.cs
//Cap the CPU ray-traced resolution so a maximized window stays interactive; the result
//is scaled up to fill the canvas. A lower cap while dragging keeps the look-around smooth;
//the crisp full cap is used once the drag stops.
private const int MaxRenderDimension = 1440;
private const int DragRenderDimension = 960;
// ...
public void Paint(SKCanvas canvas, SKImageInfo info)
{
    if (_disposed || info.Width <= 0 || info.Height <= 0)
    {
        return;
    }

    var (renderWidth, renderHeight) = CapResolution(info.Width, info.Height);
    if (_buffer == null || _bufferWidth != renderWidth || _bufferHeight != renderHeight)
    {
        _buffer?.Dispose();
        _buffer = new SKBitmap(new SKImageInfo(renderWidth, renderHeight, SKColorType.Rgba8888, SKAlphaType.Opaque));
        _bufferWidth = renderWidth;
        _bufferHeight = renderHeight;
    }

    if (_gpuRenderer != null)
    {
        try
        {
            _gpuRenderer.RenderTo(_buffer);
        }
        catch (Exception ex)
        {
            //Stay on screen: drop to the CPU renderer for the rest of this panorama.
            FallBackToCpu(ex.Message);
        }
    }
    _cpuRenderer?.RenderTo(_buffer);

    canvas.DrawBitmap(_buffer, new SKRect(0, 0, info.Width, info.Height), new SKSamplingOptions(SKFilterMode.Linear));
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/PanoramaScenePainter.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Panorama/EquirectPanoramaRenderer.cs`

**Sharp edges.**
- The bitmap is reused across frames and only reallocated on a size change; the
  CPU renderer writes into it in place, in parallel over the rows.
- The fallback is one way for the life of the painter: a failed WebGPU frame swaps
  the renderer, carries the camera over, and the same paint call then draws the frame
  on the CPU, so the picture never goes blank.
- On the CPU, two resolution caps - a lower one while dragging, the full one once the
  drag stops - make this a dynamic-quality strategy, the opposite of the 3D painter's
  drop-frames strategy. The WebGPU renderer needs no drag cap, only a ceiling on what
  is read back on a very large display.
- The renderer rejects a bitmap whose color type is not the one it writes.
- The panorama camera clamps pitch to avoid the poles and clamps the field of
  view.

### Decode HDR images and tone map them for display

**When you want this.** Your application shows high-dynamic-range content, or any
linear-light data, and you need one place that turns a file into either a display
bitmap or a float image.

**The MVVM shape.** A static loader in the headless library dispatches on file
extension; the view model calls it from a `Task.Run` and never sees a decoder.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Textures/TextureImageLoader.cs
public static SKBitmap LoadForDisplay(byte[] data, string fileExtension)
{
    ArgumentNullException.ThrowIfNull(data);
    ArgumentException.ThrowIfNullOrWhiteSpace(fileExtension);

    switch (NormalizeExtension(fileExtension))
    {
        case "exr":
#if HAS_CODEBRIX_ANDROID
            //The OpenEXR decoder (TinyEXR.NET) is not built for Android.
            throw new NotSupportedException("OpenEXR images are not supported on Android.");
#else
            return NormalizeToBitmap(ExrDecoder.Decode(data));
#endif
        case "hdr":
            return ToneMapper.ToBitmap(RadianceHdrDecoder.Decode(data));
        default:
            return LdrImageDecoder.Decode(data);
    }
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/ToneMapping/ToneMapper.cs
internal static float ApplyOperator(float value, ToneMapOperator toneMapOperator)
{
    if (value <= 0f)
    {
        return 0f;
    }

    return toneMapOperator switch
    {
        // Krzysztof Narkowicz's ACES filmic approximation.
        ToneMapOperator.AcesFilmic =>
            Math.Clamp(value * (2.51f * value + 0.03f) / (value * (2.43f * value + 0.59f) + 0.14f), 0f, 1f),
        ToneMapOperator.Reinhard => value / (1f + value),
        ToneMapOperator.Clamp => Math.Min(value, 1f),
        _ => throw new ArgumentOutOfRangeException(nameof(toneMapOperator), toneMapOperator, "Unknown tone-map operator."),
    };
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Textures/TextureImageLoader.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/ToneMapping/ToneMapper.cs`
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Images/RadianceHdrDecoder.cs`

**Sharp edges.**
- The two HDR extensions are treated differently on purpose: one usually carries
  non-photographic data maps and gets min-max normalization so the full value
  range shows, while panoramas get real tone mapping.
- The float-image entry point deliberately refuses low-dynamic-range extensions
  rather than silently promoting them.
- The decoder narrows the imaging library's format exceptions to one exception
  type, so callers have one thing to catch; the model loader uses that to degrade
  an undecodable texture to the material's base color instead of failing the whole
  load.

### Build a textured cube mesh from a bitmap for previewing a flat material

**When you want this.** You have a flat texture and a swatch rectangle would not
show it as a material. A cube at a corner angle does.

**The MVVM shape.** A static builder that returns the same loaded-model type the
glTF loader produces, so the renderer path is identical for both sources.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/CubeMeshBuilder.cs
// Each face: four corners (CCW seen from outside) + its outward normal. UVs are the
// same (0,0)-(1,0)-(1,1)-(0,1) per face so the whole texture shows on every face.
private static readonly (Vector3 A, Vector3 B, Vector3 C, Vector3 D, Vector3 Normal)[] Faces =
[
    // ...
];

// ...

public static LoadedModel Build(SKBitmap texture, string name)
{
    ArgumentNullException.ThrowIfNull(texture);
    var (rgba, width, height) = ToRgba(texture);
    // ... fill positions / normals / texCoords / indices per face ...

    return new LoadedModel
    {
        Name = name,
        Primitives = [primitive],
        Materials = [material],
        BoundsMin = new Vector3(-0.5f, -0.5f, -0.5f),
        BoundsMax = new Vector3(0.5f, 0.5f, 0.5f),
    };
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs
//A fixed key light (from upper-front-left) shades the faces distinctly so the
//  cube reads as solid, and a 3/4 angle with perspective shows three faces.
//  Extra framing margin keeps the whole cube (and its rotating silhouette)
//  in view against the backdrop, which reads as clearly 3D.
_modelPainter.FixedLightDirection = new Vector3(-0.4f, 1f, 0.7f);
_modelPainter.Camera.FovDegrees = 40f;
_modelPainter.Camera.YawDegrees = 35f;
_modelPainter.Camera.PitchDegrees = 28f;
_modelPainter.Camera.FitMargin = 1.2f;
_modelPainter.Camera.VerticalFramingBias = 0f;
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/CubeMeshBuilder.cs`
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs`

**Sharp edges.**
- Set a fixed light for a solid symmetric shape. The default here is a camera
  headlight, which double-sides the lighting - good for flat or foliage models,
  but it makes a cube read as ambiguous because every face gets the same
  brightness.
- Camera framing must be set before handing over the model, because framing is
  applied when the pending model is taken up at render time.
- The model's texture is a plain byte array, so nothing GPU-specific leaks into
  the mesh data.

### Paint a zoomable image on an SKCanvasElement from the view model

**When you want this.** You need a drawing surface whose content and zoom come
from the view model, repainted on demand from view-model code that has no access
to the control.

**The MVVM shape.** The painting logic is a plain Skia class, with no UI types,
that the view model owns as a property. A small `SKCanvasElement` subclass takes that
painter as a bindable property and hands it the canvas and size, so the page binds it
in XAML and has no paint handler at all. Repaint requests travel the other way through
a bridge whose single delegate the page fills in and marshals onto the UI thread.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/KenneyAssetBrowser.Core/ViewModels/IImageCanvasBridge.cs
/// <summary>
/// The head-capability bridge for the 2D image viewer: the page fills in how the
/// Skia canvas is repainted (marshalled to the UI thread). The view model must
/// behave sensibly when the delegate is <c>null</c>.
/// </summary>
public interface IImageCanvasBridge { Action InvalidateImageCanvas { get; set; } }
```

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/KenneyAssetBrowser.Core/ViewModels/MainViewModel.cs
/// <summary>The 2D canvas painter the page's image canvas paints with.</summary>
public ImageCanvasPainter ImagePainter { get; } = new();

/// <inheritdoc />
public Action InvalidateImageCanvas { get; set; }
// ...
/// <summary>The zoom toolbar's visibility (2D viewer only).</summary>
[AffectsCommands(nameof(ZoomInCommand), nameof(ZoomOutCommand), nameof(ZoomResetCommand))]
public Visibility ZoomBarVisibility => ImageViewerVisibility;

// ...

/// <summary>The zoom caption, e.g. <c>125%</c>.</summary>
public string ZoomText => $"{ImagePainter.ZoomFactor * 100:0}%";

/// <summary>Zooms the 2D viewer in one step.</summary>
public SimpleCommand ZoomInCommand => field ??= new SimpleCommand(CanZoom, () => AdjustZoom(1.25f));

/// <summary>Zooms the 2D viewer out one step.</summary>
public SimpleCommand ZoomOutCommand => field ??= new SimpleCommand(CanZoom, () => AdjustZoom(0.8f));

/// <summary>Resets the 2D viewer's zoom to fit.</summary>
public SimpleCommand ZoomResetCommand => field ??= new SimpleCommand(CanZoom, () =>
{
    ImagePainter.ZoomFactor = 1f;
    NotifyPropertyChanged(nameof(ZoomText));
    InvalidateImageCanvas?.Invoke();
});

//Only the 2D viewer has a zoom; the toolbar carrying these is shown with the same test,
//and SetViewerMode's notification for it is what refreshes them.
private bool CanZoom() => _viewerMode == ViewerMode.Image;

/// <summary>
/// Applies one wheel notch of zoom from the page's pointer-wheel handler.
/// </summary>
/// <param name="wheelDelta">The wheel delta (positive zooms in).</param>
public void AdjustZoomFromWheel(int wheelDelta) => AdjustZoom(wheelDelta > 0 ? 1.25f : 0.8f);

private void AdjustZoom(float factor)
{
    ImagePainter.ZoomFactor = Math.Clamp(ImagePainter.ZoomFactor * factor, 0.25f, 16f);
    NotifyPropertyChanged(nameof(ZoomText));
    InvalidateImageCanvas?.Invoke();
}
```

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/KenneyAssetBrowser.UI/Views/MainPage.xaml.cs
IImageCanvasBridge canvasBridge = viewModel;
// ...
        //Marshal 2D-canvas invalidations from the view model onto the UI thread
        canvasBridge.InvalidateImageCanvas = () => DispatcherQueue?.TryEnqueue(() => ImageCanvas?.Invalidate());
// ...
//The 2D viewer: the view model's painter, bound to this canvas in XAML, draws images and
//spritesheets (checkerboard, zoom, sprite spotlight); the page forwards the wheel.
ImageCanvas.PointerWheelChanged += (_, e) =>
{
    var delta = e.GetCurrentPoint(ImageCanvas).Properties.MouseWheelDelta;
    ViewModel?.AdjustZoomFromWheel(delta);
    e.Handled = true;
};
```

The element between the two is short, because all it does is hand its painter the
canvas:

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/ImagePainterCanvas.cs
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
```

```xml
<!-- From CodeBrix.Samples/KenneyAssetBrowser/src/KenneyAssetBrowser.UI/Views/MainPage.xaml -->
<render:ImagePainterCanvas x:Name="ImageCanvas"
                           Painter="{d:Binding ImagePainter}"
                           Visibility="{d:Binding ImageViewerVisibility}" />
```

**Where to look.**
`KenneyAssetBrowser/src/KenneyAssetBrowser.Core/ViewModels/IImageCanvasBridge.cs`
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/ImagePainterCanvas.cs`
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/ImageCanvasPainter.cs`
`KenneyAssetBrowser/src/KenneyAssetBrowser.UI/Views/MainPage.xaml.cs`

**Sharp edges.**
- The invalidation delegate wraps its call in the dispatcher, because the view
  model raises it from continuations that may not be on the UI thread.
- The canvas arrives in the page's units while this painter counts screen pixels, so
  the element undoes the display scale first; see
  [Draw in physical pixels on a canvas that works in logical units](#draw-in-physical-pixels-on-a-canvas-that-works-in-logical-units).
- The canvas is the window's own, so the painter fills its backdrop with a rectangle
  rather than a clear.
- Changing the painter's state repaints nothing by itself. Setting the bound property
  invalidates; everything after that goes through the bridge.
- The painter's layout helpers are public so the mapping between canvas and image
  space is unit-testable without a canvas, and the test project exercises exactly
  that.
- Above a threshold the painter switches to nearest-neighbor sampling, which keeps
  low-resolution pixel art crisp instead of smearing it - the right default for
  game assets.
- The view model disposes the previous bitmap when swapping in a new one, and
  clears both the painter's bitmap and its highlight when the viewer closes.
- The zoom commands gate on the same test that shows their toolbar, and the
  computed visibility property carries the attribute that refreshes them - so one
  notification, raised when the viewer mode changes, updates the toolbar and its
  buttons together.
- The page assigns the delegate through the bridge interface rather than through
  the view model's type, so what the page owes the view model is readable from the
  interface alone.

### Spotlight one region of an image on the canvas

**When you want this.** You are showing an atlas, a scanned page or any image with
named sub-rectangles, and selecting one from a list should highlight it in place.

**The MVVM shape.** A row view model per region with its own command and selected
state; the owning view model handles selection, sets the painter's highlight
rectangle and asks for a repaint through the canvas bridge. The painter does the
dimming and the outline.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/KenneyAssetBrowser.Core/ViewModels/MainViewModel.cs
private void SelectRegion(AtlasRegionCellViewModel row)
{
    //Re-selecting the spotlighted region clears the spotlight
    var selecting = !row.IsSelected;
    foreach (var region in AtlasRegions)
    {
        region.IsSelected = selecting && region == row;
    }

    ImagePainter.HighlightRegion = selecting
        ? new SKRectI(row.Region.X, row.Region.Y,
            row.Region.X + row.Region.Width, row.Region.Y + row.Region.Height)
        : null;
    InvalidateImageCanvas?.Invoke();
}
```

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/ImageCanvasPainter.cs
private void PaintHighlight(SKCanvas canvas, SKRect imageRect, SKRectI region, SKBitmap bitmap)
{
    var scaleX = imageRect.Width / bitmap.Width;
    var scaleY = imageRect.Height / bitmap.Height;
    var regionRect = new SKRect(
        imageRect.Left + (region.Left * scaleX),
        imageRect.Top + (region.Top * scaleY),
        imageRect.Left + (region.Right * scaleX),
        imageRect.Top + (region.Bottom * scaleY));

    //Dim everything except the spotlighted region, then outline it
    canvas.Save();
    canvas.ClipRect(regionRect, SKClipOperation.Difference);
    using var dimPaint = new SKPaint { Color = HighlightDim };
    canvas.DrawRect(imageRect, dimPaint);
    canvas.Restore();

    using var strokePaint = new SKPaint
    {
        Color = HighlightStroke,
        Style = SKPaintStyle.Stroke,
        StrokeWidth = 2f,
        IsAntialias = true,
    };
    canvas.DrawRect(regionRect, strokePaint);
}
```

**Where to look.**
`KenneyAssetBrowser/src/KenneyAssetBrowser.Core/ViewModels/AtlasRegionCellViewModel.cs`
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/ImageCanvasPainter.cs`

**Sharp edges.**
- The dim pass uses a difference clip so the region stays at full brightness
  without a second draw of the image.
- Highlight coordinates are in image pixels; the painter converts them with the
  same scale it used to place the image, so the spotlight tracks zoom for free.
- Selecting the already-selected row clears the spotlight, which is what makes the
  row list behave like a toggle.

### Play a baked animation clip in a preview canvas

**When you want this.** A model with animations should play them, without teaching
the renderer about skinning or node hierarchies.

**The MVVM shape.** The clip is baked off the UI thread by the view model - a
stale bake is discarded on arrival - exposed as a bound property, and played by
the control with a UI-thread timer at the clip's own frame rate. The view model
owns the clip list, the selection and the play state; the control owns the timer.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/KenneyAssetBrowser.Core/ViewModels/MainViewModel.cs
//Bakes the chosen clip off the UI thread and hands it to the canvas when still current
private async Task BakeSelectedClipAsync(string animationName)
{
    var animated = _animatedModel;
    if (animated == null || !animated.HasAnimations) { return; }

    try
    {
        var clip = await Task.Run(() => animated.BakeClip(animationName));
        if (_selectedAnimation == animationName && _animatedModel == animated)
        {
            CurrentAnimationClip = clip;
        }
    }
    catch (Exception)
    {
        //A clip that fails to bake leaves the model in its rest pose.
        CurrentAnimationClip = null;
    }
}
```

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/ModelSceneGlCanvas.cs
//Playback is a plain UI-thread timer at the clip's bake rate: each tick pushes the next
//baked frame's vertices to the renderer and invalidates. Stops itself when nothing plays.
private void UpdateAnimationTimer()
{
    var clip = AnimationClip;
    if (clip == null || !IsAnimationPlaying)
    {
        _animationTimer?.Stop();
        return;
    }

    _animationTimer ??= CreateAnimationTimer();
    _animationTimer.Interval = TimeSpan.FromSeconds(1d / clip.FrameRate);
    _animationTimer.Start();
    // ...
}

private void PushAnimationFrame()
{
    var clip = AnimationClip;
    if (clip == null || clip.Frames.Count == 0) { return; }

    _renderer.SetFrameVertices(clip.Frames[_animationFrameIndex % clip.Frames.Count].Primitives);
    Invalidate();
}
```

**Where to look.**
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Models/AnimatedModel.cs`
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/GL/ModelSceneGlCanvas.cs`
`KenneyAssetBrowser/src/KenneyAssetBrowser.Core/ViewModels/MainViewModel.cs`

**Sharp edges.**
- Baking trades memory for simplicity: playback is just swapping vertex buffers,
  so the renderer never needs skinning support.
- Frames are sampled over a half-open interval so a looping clip does not hold a
  duplicated end pose, and the frame count is clamped at both ends.
- The bake asserts that each frame's vertex layout matches the rest pose and
  throws rather than drawing garbage.
- The result is published only if the selection and the model have not changed
  since the bake started.
- Animated models are built from an evaluated rest pose rather than a static node
  walk, so the primitive layout matches the per-frame evaluations exactly.

### Rasterize SVG art with the CodeBrix GraphicsCore Svg library

**When you want this.** You have vector art to display as a bitmap, at a
display size and again at a thumbnail size, or you ship an icon set and want it
available at any size.

**The MVVM shape.** A static decoder or a resource service in a library with no UI
types, returning a bitmap or encoded bytes. The view model calls it inside
`Task.Run`; callers ask for a pixel surface and never learn whether a raster or a
vector answered.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/SvgImageDecoder.cs
public static SKBitmap Render(byte[] svgBytes, int maxDimension = 1024)
{
    ArgumentNullException.ThrowIfNull(svgBytes);

    using var stream = new MemoryStream(svgBytes, writable: false);
    SKSvg svg;
    try
    {
        svg = SKSvg.CreateFromStream(stream);
    }
    catch (Exception ex)
    {
        throw new InvalidDataException("The data is not a renderable SVG.", ex);
    }

    using var _ = svg;
    var picture = svg.Picture;
    var rect = picture?.CullRect ?? SKRect.Empty;
    if (picture == null || rect.Width <= 0 || rect.Height <= 0)
    {
        throw new InvalidDataException("The data is not a renderable SVG.");
    }

    var scale = Math.Min(maxDimension / rect.Width, maxDimension / rect.Height);
    var width = Math.Max(1, (int)MathF.Round(rect.Width * scale));
    var height = Math.Max(1, (int)MathF.Round(rect.Height * scale));

    var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));
    using var canvas = new SKCanvas(bitmap);
    canvas.Clear(SKColors.Transparent);

    //Drawn by hand rather than through SKPictureExtensions.ToBitmap, which does not
    //translate by CullRect's origin — an SVG whose content does not start at (0,0)
    //would come out clipped
    canvas.Scale(scale);
    canvas.Translate(-rect.Left, -rect.Top);
    canvas.DrawPicture(picture);
    return bitmap;
}
```

An icon service resolves by embedded-resource name, preferring an exact-size
raster and falling back to the vector:

```xml
<!-- From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/Pinta.Brix.Controls.csproj -->
<!-- The application icon set carried over from upstream (see
     THIRD-PARTY-NOTICES.txt at the repo root for attribution) -->
<ItemGroup>
  <EmbeddedResource Include="Assets\icons\**\*.png" />
  <EmbeddedResource Include="Assets\icons\**\*.svg" />
</ItemGroup>
```

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/SkiaResourceService.cs
private ImageSurface? LoadIcon (string name, int size)
{
	// Embedded resource names look like:
	//   Pinta.Brix.Controls.Assets.icons.hicolor.16x16.actions.<name>.png
	//   Pinta.Brix.Controls.Assets.icons.hicolor.scalable.actions.<name>.svg
	string pngSuffix = $".{name}.png";
	string svgSuffix = $".{name}.svg";

	// Prefer an exact-size PNG, then the nearest larger size, then SVG.
	string? exact = resource_names.FirstOrDefault (r => r.Contains ($".{size}x{size}.") && r.EndsWith (pngSuffix, StringComparison.Ordinal));
	if (exact is not null)
		return DecodePng (exact, size);

	string? svg = resource_names.FirstOrDefault (r => r.Contains (".scalable.") && r.EndsWith (svgSuffix, StringComparison.Ordinal));
	if (svg is not null)
		return RenderSvg (svg, size);
	// ...
}

private ImageSurface? RenderSvg (string resourceName, int size)
{
	using Stream? stream = assembly.GetManifestResourceStream (resourceName);
	if (stream is null)
		return null;

	using SKSvg svg = new ();
	SKPicture? picture = svg.Load (stream);
	if (picture is null)
		return null;

	ImageSurface surface = new (Format.Argb32, size, size);
	using SKCanvas canvas = new (surface.Bitmap);
	SKRect bounds = picture.CullRect;
	if (bounds.Width > 0 && bounds.Height > 0) {
		float scale = Math.Min (size / bounds.Width, size / bounds.Height);
		canvas.Scale (scale);
		canvas.Translate (-bounds.Left, -bounds.Top);
	}
	canvas.DrawPicture (picture);
	canvas.Flush ();
	surface.MarkDirty ();
	return surface;
}
```

**Where to look.**
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/SvgImageDecoder.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Controls/SkiaResourceService.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Services/IResourceService.cs`

**Also shown by.**
`JustBetweenUs/CodeBrixPlatform/JustBetweenUs.Core/Controls/EmbeddedImage.cs`
(the same library behind an image source, reached from XAML by a custom URI
scheme; see the views area)

**Sharp edges.**
- The picture's own bounds may have a non-zero origin, so translate as well as
  scale. Convenience helpers that skip the translate clip any drawing whose
  content does not start at the origin.
- Computing the scale so the longer side lands on the requested dimension scales
  small icons up as well as large art down, which is the point of a vector source.
- Embedded resource names replace path separators with dots, so lookups are suffix
  and substring matches, not path matches.
- A lookup that never fails needs a companion "do you have this" query, so a
  caller that wants a text-label fallback can ask first.
- Cache by name and size: icons are requested repeatedly by menus, toolbars and
  pads.
- Throw a single, specific exception for unusable data and let the view model show
  it through its error dialog rather than crashing.

### Decode raster images with the CodeBrix Imaging library into a Skia bitmap

**When you want this.** You have image bytes in an unknown supported format and
need either a displayable bitmap or raw RGBA for a GPU upload.

**The MVVM shape.** A static decoder with two entry points in a library with no UI
types, called from `Task.Run` by the view model or from a renderer's texture
upload.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/LdrImageDecoder.cs
/// <summary>Decodes an image from a stream into an RGBA <see cref="SKBitmap"/>.</summary>
/// <exception cref="InvalidDataException">The data is not a decodable image.</exception>
public static unsafe SKBitmap Decode(Stream stream)
{
    ArgumentNullException.ThrowIfNull(stream);

    Image<Rgba32> image;
    try
    {
        image = Image.Load<Rgba32>(stream);
    }
    catch (Exception ex) when (ex is UnknownImageFormatException or InvalidImageContentException)
    {
        throw new InvalidDataException("The data is not a decodable image.", ex);
    }

    using (image)
    {
        var bitmap = new SKBitmap(new SKImageInfo(image.Width, image.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul));
        var destination = new Span<byte>((void*)bitmap.GetPixels(), bitmap.ByteCount);
        image.CopyPixelDataTo(destination);
        return bitmap;
    }
}

/// <summary>
/// Decodes an image from a byte buffer into a raw RGBA byte array (4 bytes per pixel,
/// row-major, top-left origin) — the form GPU texture uploads want.
/// </summary>
/// <exception cref="InvalidDataException">The data is not a decodable image.</exception>
public static (byte[] Rgba, int Width, int Height) DecodeToRgbaBytes(byte[] data)
{
    ArgumentNullException.ThrowIfNull(data);
    // ...
}
```

**Where to look.**
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/LdrImageDecoder.cs`

**Also shown by.**
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/Images/LdrImageDecoder.cs`,
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/Images/LdrImageDecoder.cs`

**Sharp edges.**
- Turning on unsafe blocks in the library lets pixels be copied straight into the
  Skia bitmap's buffer without an intermediate array.
- The alpha type must match what the decoder produces; getting it wrong shows up
  as dark fringing on transparent edges.
- Only the two documented decode failures are translated to a domain exception;
  anything else propagates, so a genuine bug is not swallowed as "not an image".

### Normalize a downloaded image before embedding it in a document

**When you want this.** Images arrive in whatever format and resolution the source
holds, and the document embedder accepts only some of them.

**The MVVM shape.** A static pipeline in the library that decodes, optionally
resizes, and re-encodes only when it must; the caller catches the throw and turns
it into a warning plus a placeholder card rather than a failed document.

**Code.**

```csharp
// From CodeBrix.Samples/NotionDocumentCreator/src/libs/NotionDocumentCreator.CreateDocument/Internal/ImagePipeline.cs
using CodeBrix.Imaging;
using CodeBrix.Imaging.Formats;
using CodeBrix.Imaging.Formats.Gif;
using CodeBrix.Imaging.Formats.Jpeg;
using CodeBrix.Imaging.Formats.Png;
using CodeBrix.Imaging.Formats.Webp;
using CodeBrix.Imaging.Processing;
using System;
using System.IO;

namespace NotionDocumentCreator.CreateDocument.Internal;

/// <summary>
/// Normalises a downloaded image for PDF embedding: capped pixel width, JPEG for
/// photographs, PNG for graphics with transparency (which also converts formats
/// the PDF embedder cannot take, such as WebP and GIF).
/// </summary>
internal static class ImagePipeline
{
    private const int MaxPixelWidth = 1800;
    private const int JpegQuality = 87;

    /// <summary>
    /// Decodes and normalises image bytes. Throws on undecodable data — callers
    /// turn that into a warning plus a media card, never a failed document.
    /// </summary>
    public static ProcessedImage ProcessForPrint(byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);

        using var image = Image.Load(bytes, out IImageFormat format);

        var keepsTransparency = format is PngFormat or WebpFormat or GifFormat;
        var needsResize = image.Width > MaxPixelWidth;

        //Untouched JPEG/PNG bytes embed best — only re-encode when we must
        if (!needsResize && (format is JpegFormat || format is PngFormat))
        {
            return new ProcessedImage { Bytes = bytes, Width = image.Width, Height = image.Height };
        }

        if (needsResize)
        {
            image.Mutate(x => x.Resize(MaxPixelWidth, 0));
        }

        using var output = new MemoryStream();
        if (keepsTransparency)
        {
            image.Save(output, new PngEncoder());
        }
        else
        {
            image.Save(output, new JpegEncoder { Quality = JpegQuality });
        }

        return new ProcessedImage { Bytes = output.ToArray(), Width = image.Width, Height = image.Height };
    }
}
```

```csharp
// From CodeBrix.Samples/NotionDocumentCreator/src/libs/NotionDocumentCreator.CreateDocument/Internal/BlockRenderer.cs
var bytes = processed.Bytes;
var image = figure.AddImage(ImageSource.FromBinary(
    $"img-{_figureNumber}-{Guid.NewGuid():N}", () => bytes, quality: 90));
image.LockAspectRatio = true;
image.Width = Unit.FromPoint(width);
```

**Where to look.**
`NotionDocumentCreator/src/libs/NotionDocumentCreator.CreateDocument/Internal/ImagePipeline.cs`
`NotionDocumentCreator/src/libs/NotionDocumentCreator.CreateDocument/Internal/BlockRenderer.cs`

**Also shown by.**
`WikipediaPublisher/WikipediaPublisher.RenderArticle/Internal/ImagePipeline.cs`

**Sharp edges.**
- Already-suitable bytes are passed through untouched; re-encoding is a last
  resort, not a default.
- Transparency decides the output format, and that same decision is what converts
  formats the embedder cannot take.
- The image source takes a name plus a byte-producing lambda; capture the bytes in
  a local first and give each image a unique name.
- The document layer's imaging back-end has to be set before any image is placed;
  see the font-registration blueprint in the documents area.

### Create a drawing session with named color layers

**When you want this.** Freehand annotation in several translucent colors, where
overlapping passes of one color must not compound and the user picks which kind of
mark they are making.

**The MVVM shape.** The view model - or a small library class it owns - creates a
`DrawingSession`, adds one layer per color by name, and exposes only what the
application needs: the active color, stroke counts, clear and export. Selecting a
color is a command that looks the layer up by name. The session is exposed as a
read-only property so the page can render it and feed it pointer events; nothing
else about it leaks into the UI.

**Code.**

```csharp
// From CodeBrix.Samples/PainDiagram/Shared/ViewModels/MainViewModel.cs
public const string PainLayerName = "Pain";
public const string NumbnessLayerName = "Numbness";
public const string TinglingLayerName = "Tingling";

//The body-map image is embedded with this logical name by every head that compiles
//  this file (PainDiagram.Core, PainDiagram.WinUI, and PainDiagram.Wpf)
private const string BodyMapResourceName = "PainDiagram.Assets.body_map_master.png";

private const int ExportPixelSize = 1000;

private DrawingSession _session;

public MainViewModel()
{
    if (!IsDesignMode(true))
    {
        Debug.WriteLine("Main view model startup.");

        _session = new DrawingSession(new DrawingSessionOptions
        {
            BackgroundFillColor = Color.White,
            SurfaceClearColor = Color.White,
        });

        //The same highlighter colors the original NuraPad application used
        _session.AddLayer(PainLayerName, Color.FromRgb(255, 30, 230));
        _session.AddLayer(NumbnessLayerName, Color.FromRgb(30, 128, 204));
        _session.AddLayer(TinglingLayerName, Color.FromRgb(204, 170, 10));

        LoadBodyMapBackground();
        // ...
    }
}

/// <summary>
/// The interactive drawing session; the hosting page renders it in its paint handler and
/// forwards pointer events to it.
/// </summary>
public DrawingSession Session => _session;
// ...
private void SetActiveLayer(string layerName)
{
    DrawingLayer layer = _session?.GetLayer(layerName);
    if (layer != null)
    {
        _session.ActiveLayer = layer;
        ActiveLayerName = layerName;
    }
}
```

Each head's page wires its canvas with one call to a shared helper, which the page
passes a getter rather than the session itself:

```csharp
// From CodeBrix.Samples/PainDiagram/CodeBrixPlatform/PainDiagram.UI/Views/MainPage.xaml.cs
DrawCanvas.BindToSession(() => ViewModel?.Session);
```

The helper holds the wiring that would otherwise be repeated in every code-behind. On
the CodeBrix.Platform heads the canvas renders the session itself, so the helper only
gives it the getter; the other branch is for the native heads that share the file,
whose canvas raises a paint event:

```csharp
// From CodeBrix.Samples/PainDiagram/Shared/Drawing/DrawingCanvasBinder.cs
public static void BindToSession(this DrawingCanvas canvas, Func<DrawingSession> sessionGetter)
{
    if (canvas == null || sessionGetter == null) { return; }

#if HAS_CODEBRIXPLATFORM
    //An SKCanvasElement has no paint event: it renders the session itself
    canvas.SessionGetter = sessionGetter;
#else
    canvas.PaintSurface += (_, e) => sessionGetter()?.Render(e.Surface, e.Info);
#endif
    // ...
    //Repaint when resized (SKXamlCanvas does not do that by itself)
    canvas.SizeChanged += (_, _) => canvas.Invalidate();
```

```csharp
// From CodeBrix.Samples/PainDiagram/Shared/Drawing/DrawingCanvas.cs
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
```

A session built over a captured photograph looks the same, with the background
supplied as raw pixels:

```csharp
// From CodeBrix.Samples/WebcamPainter/src/libs/WebcamPainter.Painting/PaintingSession.cs
private PaintingSession(DrawingSession session)
{
    _session = session;

    foreach (HighlighterColor color in HighlighterPalette.Colors)
    {
        _session.AddLayer(color.Name, color.Color);
    }
    ActiveColorName = HighlighterPalette.Colors[0].Name;
}
// ...
public static PaintingSession Create(byte[] bgraPixels, int width, int height, bool mirrorHorizontally)
{
    if (bgraPixels == null) { throw new ArgumentNullException(nameof(bgraPixels)); }
    if (width < 1) { throw new ArgumentOutOfRangeException(nameof(width)); }
    if (height < 1) { throw new ArgumentOutOfRangeException(nameof(height)); }

    //The raw-BGRA factory copies the pixels, optionally mirrors, and owns the bitmap -
    //  no Skia decode/mirror round-trip lives here anymore.
    DrawingSession session = DrawingSession.CreateForImage(
        bgraPixels, width, height,
        CalibrationSizing.DeriveFromBackgroundImage,
        new DrawingSessionOptions
        {
            BackgroundFillColor = Color.White,   //JPEG has no alpha - keep the fill opaque
            SurfaceClearColor = Color.Black,     //letterbox bars around the still
            StrokeWidth = BrushRadius * 2f,
        },
        mirrorHorizontally);
    return new PaintingSession(session);
}
// ...
/// <summary>
/// Switches the active highlighter color.
/// </summary>
/// <param name="colorName">One of the <see cref="HighlighterPalette"/> color names.</param>
/// <returns><c>true</c> when the color was found and made active.</returns>
public bool SelectColor(string colorName)
{
    DrawingLayer layer = _session.GetLayer(colorName);
    if (layer == null) { return false; }

    _session.ActiveLayer = layer;
    ActiveColorName = layer.Name;
    return true;
}
```

**Where to look.**
`PainDiagram/Shared/ViewModels/MainViewModel.cs`,
`Shared/Drawing/DrawingCanvasBinder.cs` and `Shared/Drawing/DrawingCanvas.cs`
`WebcamPainter/src/libs/WebcamPainter.Painting/PaintingSession.cs`
`WebcamPainter/src/libs/WebcamPainter.Painting/HighlighterPalette.cs`

**Sharp edges.**
- One layer per color is what makes the highlighter effect work: repeated passes
  of one color over the same area do not darken where they cross.
- Keep the layer names as constants, or as the palette's own names, and use them
  both as the session key and as the value of the bound "active" property, so the
  two can never drift apart. Only change the bound name when the lookup actually
  returned a layer.
- The layer colors are passed as opaque values; the ink is drawn translucent by
  the library. Tinting a button with the same hue at partial alpha is what matches
  the on-canvas ink.
- The background fill is opaque where the source format has no alpha, and the
  surface clear color is what shows in the letterbox bars around the image.
- A session renders through a bitmap of the size it is told, so tell it the size in
  screen pixels and scale the canvas back, or the drawing is soft on a scaled display.
- The session can be null in the designer, because the view model skips
  construction in design mode, so every handler uses null-conditional access.
- The helper is handed a getter rather than the session, and calls it on every
  event: that is what lets a canvas be wired before the data context has arrived
  and keeps it harmless after the view model is disposed.

### Export a drawing at a chosen pixel size

**When you want this.** You want the finished artwork at a fixed resolution,
independent of how large the on-screen canvas happens to be.

**The MVVM shape.** One call on the session inside the save command, returning
bytes that are written asynchronously. Nothing about the window, the canvas size
or the display scale is involved, so the same call would work with no UI at all.

**Code.**

```csharp
// From CodeBrix.Samples/PainDiagram/Shared/ViewModels/MainViewModel.cs
private const int ExportPixelSize = 1000;

// ...

byte[] png = _session.ExportPng(new Size(ExportPixelSize, ExportPixelSize));
await File.WriteAllBytesAsync(outputPath, png);

StatusText = $"Saved: {outputPath}";
```

```csharp
// From CodeBrix.Samples/WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs
var jpeg = _paintSession.ExportJpeg();
await File.WriteAllBytesAsync(outputPath, jpeg);
```

**Where to look.**
`PainDiagram/Shared/ViewModels/MainViewModel.cs`
`WebcamPainter/src/libs/WebcamPainter.Painting/PaintingSession.cs`

**Sharp edges.**
- The export includes the background image and every layer; there is no separate
  compositing step in either application.
- Set the busy flag around the export and clear it in a `finally`, with the
  affected commands marked so the buttons disable themselves while it runs.
- WebcamPainter exports at the photograph's native resolution rather than a fixed
  size, which is the other reasonable choice.

### Drive strokes in normalized image coordinates from a sensor

**When you want this.** Your stroke input comes from something other than a
pointer - a tracker, a controller, a network feed - and you do not want view-size,
display-scale or letterbox math anywhere near it.

**The MVVM shape.** The library exposes begin, continue and end in zero-to-one
image coordinates; the view model converts the sensor's normalized position into
stroke calls directly. Nothing in the input path knows the canvas size.

**Code.**

```csharp
// From CodeBrix.Samples/WebcamPainter/src/libs/WebcamPainter.Painting/PaintingSession.cs
public bool BeginStroke(float normX, float normY)
    => _session.PointerPressedNormalized(normX, normY);

/// <summary>
/// Extends the in-progress stroke to the given normalized still-image position.
/// </summary>
/// <param name="normX">Horizontal position across the still, 0..1.</param>
/// <param name="normY">Vertical position down the still, 0..1.</param>
/// <returns><c>true</c> when the stroke was extended.</returns>
public bool ContinueStroke(float normX, float normY)
    => _session.PointerMovedNormalized(normX, normY);

/// <summary>Completes and commits the in-progress stroke ("spatula" lifted).</summary>
/// <returns><c>true</c> when a stroke was committed.</returns>
public bool EndStroke() => _session.PointerReleased();

/// <summary>Discards the in-progress stroke without committing it.</summary>
public void CancelStroke() => _session.PointerCanceled();
```

```csharp
// From CodeBrix.Samples/WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs
var paintNow = result.HandDetected && result.IsOpenPalm;
IsBrushPainting = paintNow;

//Strokes are driven in normalized still-image coordinates, so no canvas size is
//  needed - the drawing space is calibrated from the captured photo.
if (paintNow && CrosshairNormX != null && CrosshairNormY != null)
{
    if (session.IsStrokeActive)
    {
        session.ContinueStroke(CrosshairNormX.Value, CrosshairNormY.Value);
    }
    else
    {
        session.BeginStroke(CrosshairNormX.Value, CrosshairNormY.Value);
    }
}
else if (session.IsStrokeActive)
{
    session.EndStroke();
}
```

**Where to look.**
`WebcamPainter/src/libs/WebcamPainter.Painting/PaintingSession.cs`
`WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs`

**Sharp edges.**
- Normalized input works before the first render, because the drawing space is
  calibrated from the background image rather than from a view size. There is a
  test named for exactly that.
- The stroke state machine is driven purely by whether a stroke is active: no
  hand, or a closed hand, ends the stroke; the next open palm begins a new one.
- A position outside the normalized range is ignored by the drawing session rather
  than clamped.

### Keep a mirrored preview and a mirrored drawing consistent

**When you want this.** A selfie-style preview is mirrored, so everything
downstream of it has to agree about which way is left.

**The MVVM shape.** The renderer mirrors at draw time, the still is mirrored at
capture time, and the view model mirrors the tracker's horizontal coordinate. Each
of the three is a single line, each documented where it happens.

**Code.**

```csharp
// From CodeBrix.Samples/WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs
//The preview the user was watching is mirrored, so mirror the still to match
var session = await Task.Run(() =>
    PaintingSession.Create(photo.PixelsBgra32, photo.Width, photo.Height, mirrorHorizontally: true));
```

```csharp
// From CodeBrix.Samples/WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs
if (result.HandDetected)
{
    //The preview and the captured still are mirrored, so mirror the hand too
    CrosshairNormX = 1f - result.PalmCenterX;
    CrosshairNormY = result.PalmCenterY;
}
else
{
    CrosshairNormX = null;
    CrosshairNormY = null;
}
```

**Where to look.**
`WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs`
`WebcamPainter/src/libs/WebcamPainter.Webcam/CameraCanvas.cs`

**Also shown by.**
`PalmVisualizer/src/PalmVisualizer.Core/ViewModels/MainViewModel.cs`

**Sharp edges.**
- The result type documents its coordinates as normalized across the unmirrored
  camera frame, so the mirror is the consumer's job, and only the horizontal axis
  flips.
- The mirroring test uses an asymmetric fixture so the flip is actually observable
  in the exported image.

### Draw a brush sized cursor over a rendered drawing session

**When you want this.** The user is painting with something that is not a mouse
and needs to see where the brush is and how big it is.

**The MVVM shape.** A static render helper in the drawing library takes the
session plus three primitive values: normalized position and whether ink is
flowing. The view model calls it, because the view model is what knows which of
the two things the canvas is currently showing; the page's paint handler is a
single forward through the canvas bridge. The helper never touches the view
model.

**Code.**

```csharp
// From CodeBrix.Samples/WebcamPainter/src/libs/WebcamPainter.Painting/PaintCanvas.cs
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
```

```csharp
// From CodeBrix.Samples/WebcamPainter/src/libs/WebcamPainter.Painting/PaintingSession.cs
public PointF NormalizedToView(float normX, float normY, float viewWidth, float viewHeight)
{
    RectangleF fit = GetImageRectInView(viewWidth, viewHeight);
    return new PointF(fit.X + (normX * fit.Width), fit.Y + (normY * fit.Height));
}

/// <summary>
/// The centered aspect-fit rectangle that the captured still occupies within a canvas of
/// the given size (the same mapping the drawing renderer uses).
/// </summary>
/// <param name="viewWidth">The hosting canvas's width.</param>
/// <param name="viewHeight">The hosting canvas's height.</param>
/// <returns>The still's display rectangle in canvas coordinates.</returns>
public RectangleF GetImageRectInView(float viewWidth, float viewHeight)
    => _session.GetDrawingRect(new SizeF(viewWidth, viewHeight));

/// <summary>
/// The brush radius in canvas coordinates for a canvas of the given size - for drawing
/// a brush-sized cursor ring that matches what a stroke will actually cover.
/// </summary>
/// <param name="viewWidth">The hosting canvas's width.</param>
/// <param name="viewHeight">The hosting canvas's height.</param>
/// <returns>The brush radius, scaled to canvas coordinates.</returns>
public float GetBrushRadiusInView(float viewWidth, float viewHeight)
    => _session.ScaleToView(BrushRadius, new SizeF(viewWidth, viewHeight));
```

The three values are private state on the view model rather than bound
properties, because they are read at frame rate by the renderer and never by a
binding:

```csharp
// From CodeBrix.Samples/WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs
public void RenderMainCanvas(SKCanvas canvas, Size area)
{
    var session = _paintSession;
    if (IsPaintMode && session != null)
    {
        PaintCanvasHelper.Render(canvas, area, session,
            CrosshairNormX, CrosshairNormY, IsBrushPainting);
    }
    else
    {
        _mainRenderer.Render(canvas, area, _captureService, mirror: true);
    }
}
```

**Where to look.**
`WebcamPainter/src/libs/WebcamPainter.Painting/PaintCanvas.cs`
`WebcamPainter/src/libs/WebcamPainter.Painting/PaintingSession.cs`
`WebcamPainter/src/WebcamPainter.Core/ViewModels/MainViewModel.cs` and
`Core/Bridges/ICanvasBridge.cs`

**Sharp edges.**
- The dark halo drawn under the ring is what keeps the cursor readable over both
  dark and bright content.
- The cursor radius comes from the drawing session's own view scaling, so the ring
  always matches what a stroke will actually cover.
- Convert through the session's own drawing rectangle - the same letterbox
  rectangle the renderer uses - rather than recomputing aspect-fit math.
- Give the crosshair arms a minimum length so they stay visible when the brush is
  small on screen.
- Which of the two pictures the canvas shows is application state, so that
  decision belongs on the view model, not in the paint handler; the bridge carries
  the canvas into the view model rather than carrying the state out.
- The session composes its picture in a bitmap, so the helper works in physical pixels
  and scales the canvas back. It takes the display scale as the length of the
  transformed unit vector, never as `ScaleX` alone, which is zero or negative on a
  rotated canvas.

### Draw an animated SkSL shader onto a GPU or raster Skia canvas

**When you want this.** A full-surface procedural visual - a plasma, a gradient
field, a starfield - that runs on the GPU when the canvas it is drawn onto is
GPU-backed and on the CPU when it is not, with per-frame parameters coming from
application state.

**The MVVM shape.** A renderer class in a headless library owns the shader source,
compiles it once in its constructor, and draws one frame from a state object it is
handed per call. It knows no view, no view model and no graphics API beyond Skia;
whoever owns the canvas decides whether that canvas lives on the GPU.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealSkiaRenderer.cs
public sealed class EtherealSkiaRenderer : IDisposable
{
    //The base plasma is three interfering waves plus a slow radial swirl, palette-cycled;
    //  each palm adds a coordinate warp (pull + vortex), inward-drifting color rings, and
    //  a soft glow. With all palm strengths at zero every palm term vanishes and the
    //  shader is exactly the undisturbed plasma.
    private const string EtherealSksl = @"
uniform float iTime;
uniform float2 iResolution;
uniform float3 iPalm0;
// ... iPalm1..iPalm3, and the pullAt / warpAt / rippleAt helpers

half4 main(float2 fragCoord) {
    float2 uv = fragCoord / iResolution;
    float2 p = uv * 2.0 - 1.0;
    p.x *= iResolution.x / iResolution.y;
    // ... three interfering waves, a radial swirl, and the palm warp/ripple/glow terms
    return half4(half3(col), 1.0);
}";

    private static readonly string[] PalmUniformNames = { "iPalm0", "iPalm1", "iPalm2", "iPalm3" };

    private readonly SKRuntimeEffect _effect;
    private readonly SKRuntimeEffectUniforms _uniforms;
    private readonly SKPaint _plasmaPaint = new();
    private readonly SKPaint _starPaint = new() { Color = SKColors.White, IsAntialias = true };

    //Reused per-frame uniform buffers - Draw allocates nothing
    private readonly float[][] _palmUniforms;
    private readonly float[] _resolutionUniform = new float[2];
    // ...
    internal static SKRuntimeEffect CreateEffect()
        => SKRuntimeEffect.CreateShader(EtherealSksl, out var errors)
            ?? throw new InvalidOperationException($"Ethereal shader failed to compile: {errors}");
    // ...
    public void Draw(SKCanvas canvas, EtherealScene scene)
    {
        // ...
        // 1) Plasma: one rect through the SkSL shader, with the palms as uniforms
        _uniforms["iTime"] = scene.Time;
        _resolutionUniform[0] = w;
        _resolutionUniform[1] = h;
        _uniforms["iResolution"] = _resolutionUniform;
        ReadOnlySpan<float> palms = scene.Palms;
        for (int k = 0; k < PalmAttractorField.MaxAttractors; k++)
        {
            palms.Slice(k * EtherealScene.PalmStride, EtherealScene.PalmStride).CopyTo(_palmUniforms[k]);
            _uniforms[PalmUniformNames[k]] = _palmUniforms[k];
        }
        using (var shader = _effect.ToShader(_uniforms))
        {
            _plasmaPaint.Shader = shader;
            canvas.DrawRect(new SKRect(0f, 0f, w, h), _plasmaPaint);
            _plasmaPaint.Shader = null;
        }

        // 2) Starfield: white discs whose brightness is the alpha the scene computed
        ReadOnlySpan<float> stars = scene.Stars;
        for (int i = 0; i < EtherealScene.StarCount; i++)
        {
            int s = i * EtherealScene.StarStride;
            _starPaint.Color = SKColors.White.WithAlpha((byte)(stars[s + 3] * 255f));
            canvas.DrawCircle(stars[s], stars[s + 1], stars[s + 2], _starPaint);
        }
    }
    // ...
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/EtherealSkiaRendererTests.cs
//Act / Assert - setting an unknown uniform name throws, so this passing proves
//  every uniform the renderer sets per frame exists in the compiled shader
var uniforms = new SKRuntimeEffectUniforms(effect)
{
    ["iTime"] = 1.5f,
    ["iResolution"] = new[] { 640f, 360f },
    ["iPalm0"] = new[] { 0.5f, 0.0f, 1.0f },
    ["iPalm1"] = new[] { 0f, 0f, 0f },
    ["iPalm2"] = new[] { 0f, 0f, 0f },
    ["iPalm3"] = new[] { 0f, 0f, 0f },
};
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealSkiaRenderer.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/EtherealSkiaRendererTests.cs`

**Sharp edges.**
- Drawn onto a GPU-backed canvas the shader executes on the GPU; drawn onto a
  raster canvas Skia evaluates the same shader on the CPU. The renderer does not
  know which, and should not - see
  [Animate Skia drawing on the GPU with an SKCanvasElement subclass](#animate-skia-drawing-on-the-gpu-with-an-skcanvaselement-subclass).
- The draw allocates nothing: the uniform arrays and both paints are fields
  created once. Only the shader produced per frame is transient, and it is disposed
  by its `using`.
- Design the shader so a zeroed parameter set reduces it exactly to the
  undisturbed visual. Every parameterized term is multiplied by its own strength,
  so at zero the scene is the plain background - that is what makes the visual
  melt back instead of snapping.
- Take time from a clock that stops while the visual is paused, not from
  wall-clock time, so a pause does not make the animation jump; here the clock is
  part of the frame state the renderer is handed.
- Setting an unknown uniform name throws, which the test suite turns into a
  guarantee: one test sets every uniform the renderer sets, so a renamed uniform
  fails the test run rather than rendering black. The compile step is an
  `internal static` factory for the same reason - the tests call it directly.

### Animate Skia drawing on the GPU with an SKCanvasElement subclass

**When you want this.** Your Skia drawing is heavy enough - a full-screen shader,
thousands of primitives - that the raster backend cannot keep up, and it has to
animate, but the result still has to be ordinary XAML content that clips, overlaps and
lays out like any other element, on every head.

**The MVVM shape.** A self-contained `SKCanvasElement` subclass in a library. A
UI-thread timer asks for frames by calling `Invalidate()`; the platform answers with
`RenderOverride` and the canvas of the frame the window is being composed from, so the
drawing goes straight into that frame, on the GPU whenever the window is. There is no
surface of its own, no read-back and no context to create or release. Callers handle
one `RenderFrame` event and draw on the canvas it hands them. Nothing above it knows a
GPU is involved.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/SkiaGpuCanvas.cs
public SkiaGpuCanvas()
{
    _timer = new DispatcherTimer { Interval = FrameInterval(_targetFrameRate) };
    _timer.Tick += (_, _) => Invalidate();

    Loaded += (_, _) => UpdateTimer();
    Unloaded += (_, _) =>
    {
        _timer.Stop();
        _isOnGpu = null;
        _frame?.Dispose();
        _frame = null;
    };
}
// ...
protected override void RenderOverride(SKCanvas canvas, Size area)
{
    double scale = XamlRoot?.RasterizationScale ?? 1.0;
    int width = (int)Math.Round(area.Width * scale);
    int height = (int)Math.Round(area.Height * scale);
    if (width <= 0 || height <= 0 || RenderFrame == null) { return; }

    NoteWhereFramesAreDrawn(UseGpu && GraphiteRecorder != null);

    //The canvas works in layout units; the frame is drawn in pixels
    canvas.Scale((float)(area.Width / width), (float)(area.Height / height));

    var info = new SKImageInfo(width, height, SKColorType.Bgra8888, SKAlphaType.Premul);
    try
    {
        if (UseGpu)
        {
            DrawFrame(canvas, info, scale);
        }
        // ... else into a raster surface: see the CPU fallback recipe
    }
    catch (Exception e)
    {
        Debug.WriteLine($"SkiaGpuCanvas: the frame failed: {e}");
    }
}
// ...
private void DrawFrame(SKCanvas canvas, SKImageInfo info, double scale)
{
    _frameArgs.Set(canvas, info, (float)scale);
    RenderFrame?.Invoke(this, _frameArgs);
    _frameArgs.Set(null, default, 1f);
}

//The first frame decides what is reported; it is reported after the paint, because a handler may
//  change the page and this runs while the window is being painted
private void NoteWhereFramesAreDrawn(bool onGpu)
{
    bool isFirstFrame = _isOnGpu == null;
    _isOnGpu = onGpu;
    if (isFirstFrame && UseGpu && !onGpu)
    {
        DispatcherQueue?.TryEnqueue(() => GpuUnavailable?.Invoke(this, "this window is not drawn on the GPU"));
    }
}
```

The consumer only draws:

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealOpenGLSession.cs
_canvas.RenderFrame += (_, e) =>
{
    _scene.Advance(ElapsedSeconds, e.Info.Width, e.Info.Height, e.PixelScale);
    _renderer.Draw(e.Canvas, _scene);
};
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/SkiaGpuCanvas.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealOpenGLSession.cs`
(the class keeps the name of its dropdown entry; nothing in it uses OpenGL)

**Sharp edges.**
- `RenderOverride` runs whenever the window composes the element again, not only after
  an `Invalidate()`. Draw the current state; never advance it by one step per call.
- The canvas works in layout units, so the class scales it back and draws in physical
  pixels, which is what lets a shader think in pixels at every display scale.
- `GraphiteRecorder` is null while the window is drawn on the CPU, and readable only
  inside `RenderOverride`. That is how the class knows on its first frame that there is
  no GPU.
- Never raise an event that may change the page from inside the paint. The
  GPU-unavailable report is queued on the dispatcher for that reason.
- A dispatcher timer means a frame that overruns the interval only delays the next
  tick - frame rate is lost, never a backlog built up. Stop the timer on `Unloaded` and
  while the visual is paused, and an idle canvas costs nothing.
- For a visual written against WebGPU itself rather than Skia, see
  [Draw a scene with WebGpuRenderView and raw WGSL](#draw-a-scene-with-webgpurenderview-and-raw-wgsl).

### Draw a scene with WebGpuRenderView and raw WGSL

**When you want this.** You want a GPU-rendered visual that goes through WebGPU -
Direct3D 12 or Vulkan on Windows, Vulkan on Linux, Metal on macOS, whichever the
WebGPU engine picks - written in WGSL against the raw binding, with no shader
toolchain and no per-API code of your own.

**The MVVM shape.** The platform's `WebGpuRenderView` element owns the device and
the frame loop; your code is an `IWebGpuRenderer` handed to it. The renderer creates
its pipelines when the view reports a device and releases them when the device goes
away, and records one render pass per frame into the encoder the frame carries. A
small helper owns one WGSL draw: module, pipeline and uniform buffer. When several
visuals use WebGPU, one abstract session creates the view for all of them and each
subclass supplies only its renderer.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/WebGpuVisualizerSession.cs
protected abstract IWebGpuRenderer CreateRenderer(Func<float> clock, Func<double> pixelScale, TextureFormat format);

/// <inheritdoc />
protected sealed override FrameworkElement CreateView()
{
    _view = new WebGpuRenderView { TargetFrameRate = 60 };
    _renderer = CreateRenderer(() => ElapsedSeconds, () => _view?.PixelScale ?? 1.0, _view.PreferredFormat);
    _view.Renderer = _renderer;

    //Raised on the frame's thread (the UI thread) - and, during Stop, for the unload, which
    //  ReportProblem ignores because the session is no longer started
    _view.DeviceLost += (_, e) => ReportProblem($"{DisplayName} has no WebGPU device: {e.Reason}");
    return _view;
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealWebGpuSession.cs
public sealed class EtherealWebGpuSession : WebGpuVisualizerSession
{
    // ...
    public EtherealWebGpuSession(IVisualizerCanvasHost host) : base(VisualizerKind.EtherealWebGpu, host) { }

    /// <inheritdoc />
    protected override IWebGpuRenderer CreateRenderer(Func<float> clock, Func<double> pixelScale, TextureFormat format)
        => new EtherealWebGpuRenderer(new EtherealScene(AttractorField), clock, pixelScale, format);
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealWebGpuRenderer.cs
public void OnDeviceReady(IWebGpuDeviceSource device)
{
    ReleasePasses();
    _plasma = new WgslPass(device.Device, device.Queue, PlasmaWgsl, _format, PlasmaFloats * sizeof(float), premultipliedBlend: false);
    _stars = new WgslPass(device.Device, device.Queue, StarsWgsl, _format, StarsFloats * sizeof(float), premultipliedBlend: true);
}

/// <inheritdoc />
public unsafe void OnRender(WebGpuFrame frame)
{
    if (_plasma == null || _stars == null) { return; }
    // ... fill the two reused uniform blocks from the scene
    _plasma.WriteUniforms(_plasmaUniforms);
    _stars.WriteUniforms(_starsUniforms);

    // One pass: the plasma covers every pixel, then the stars blend over it
    var attachment = new RenderPassColorAttachment
    {
        View = frame.TextureView,
        DepthSlice = Constants.DepthSliceUndefined,
        LoadOp = LoadOp.Load,
        StoreOp = StoreOp.Store,
    };
    var descriptor = new RenderPassDescriptor { ColorAttachmentCount = 1, ColorAttachments = &attachment };
    RenderPassEncoder pass = Wgpu.CommandEncoderBeginRenderPass(frame.Encoder, &descriptor);
    _plasma.Record(pass, 3, 1);
    _stars.Record(pass, 6, EtherealScene.StarCount);
    Wgpu.RenderPassEncoderEnd(pass);
    Wgpu.RenderPassEncoderRelease(pass);
}

/// <inheritdoc />
public void OnDeviceLost(string reason) => ReleasePasses();
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/WgslPass.cs
/// <summary>
/// One WGSL draw, with nothing but the raw CodeBrix.GraphicsCore.WebGpu.Native binding: a shader
/// module with a "vs" and an "fs" entry point, a render pipeline for the view's colour format (its
/// layout derived from the shader), and one uniform buffer bound at group 0, binding 0. Created
/// in the view's DeviceReady and released at DeviceLost; the device and queue stay the view's.
/// </summary>
internal sealed unsafe class WgslPass : IDisposable
// ...
public void Record(RenderPassEncoder pass, uint vertexCount, uint instanceCount)
{
    Wgpu.RenderPassEncoderSetPipeline(pass, _pipeline);
    Wgpu.RenderPassEncoderSetBindGroup(pass, 0, _bindGroup, 0, null);
    Wgpu.RenderPassEncoderDraw(pass, vertexCount, instanceCount, 0, 0);
}
```

The full-screen pass needs no vertex buffer, and the stars need none either: each
star is an instance whose quad corners come from the vertex index and whose
position, radius and alpha come from the uniform block:

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealWebGpuRenderer.cs
@vertex fn vs(@builtin(vertex_index) index: u32) -> @builtin(position) vec4<f32> {
    // One triangle that covers the whole target
    var corners = array<vec2<f32>, 3>(vec2<f32>(-1.0, -1.0), vec2<f32>(3.0, -1.0), vec2<f32>(-1.0, 3.0));
    return vec4<f32>(corners[index], 0.0, 1.0);
}
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/WebGpuVisualizerSession.cs` and
`EtherealWebGpuSession.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealWebGpuRenderer.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/WgslPass.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/PalmVisualizer.Rendering.csproj`
(the WebGpu package reference, and `AllowUnsafeBlocks` for the descriptor pointers)
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/EtherealWebGpuRendererTests.cs`

**Sharp edges.**
- Pipelines belong to a device, so they are built in `OnDeviceReady` and released in
  `OnDeviceLost`; `OnDeviceReady` releases any previous set first, so a second
  device report never leaks a pipeline. The renderer never releases the device or
  the queue - the view owns those.
- The view's `Continuous` driver runs the frames on the UI thread. By default the view
  presents through its Readback path, which reads each frame back one frame behind, so
  the copy overlaps the next frame's GPU work instead of stalling the UI thread the way
  a synchronous read-back does.
- Read `PreferredFormat` from the view and build every pipeline's colour target
  for it.
- The uniform blocks are reused arrays and the layouts are written to match the
  WGSL structs exactly, including padding (`time, pad, resolution`, then `vec4`
  per palm). WGSL compiles only on a device, at run time, so a unit test pins what
  the C# side writes to what the shader declares - array lengths, entry-point names,
  the binding - instead.
- WGSL leaves `smoothstep` undefined when the low edge is above the high edge, which
  SkSL tolerates; a port written out by hand has to spell that case out, and the
  shader says so in a comment where it does.
- When no device can be had the view raises `DeviceLost` with a reason; surface it
  to the user rather than leaving a blank panel.

### Run a WebGPU compute pass over ping-ponged storage buffers before the render pass

**When you want this.** Your visual is a simulation - waves, a fluid, a reaction -
whose state has to live on the GPU and advance every frame, and the frame's picture
is drawn from that state. You want both steps in the same frame of a
`WebGpuRenderView`, with no read-back to the CPU in between.

**The MVVM shape.** Not a view-model concern: the `IWebGpuRenderer` owns it. The
state is two storage buffers. Two bind groups, built once when the device is ready,
swap their roles - one reads buffer A as the current state and overwrites buffer B,
the other the reverse - and each frame's encoder records a compute pass that
dispatches the step an even number of times, then a render pass that reads the
buffer the last step wrote. Small helpers create the compute pipeline from a WGSL
entry point and bind any number of buffers at consecutive bindings.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/RippleWebGpuRenderer.cs
@group(0) @binding(0) var<uniform> sim: Simulation;
@group(0) @binding(1) var<storage, read> current: array<f32>;
@group(0) @binding(2) var<storage, read_write> previous: array<f32>;
// ...
@compute @workgroup_size(16, 16)
fn step(@builtin(global_invocation_id) id: vec3<u32>) {
    let w = u32(sim.size.x);
    let h = u32(sim.size.y);
    if (id.x >= w || id.y >= h) { return; }
    let i = id.y * w + id.x;
    // ...
    // The wave equation, one leapfrog step: the previous heights become the next ones
    var next = 2.0 * c - previous[i] + sim.weights.x * (l + r - 2.0 * c) + sim.weights.y * (u + d - 2.0 * c);
    next = next * sim.damping;
    // ...
    previous[i] = next;
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/RippleWebGpuRenderer.cs
_simulation = WgslGpu.CreateComputePipeline(gpu, _simulationModule);
_surface = WgslGpu.CreateRenderPipeline(gpu, _surfaceModule, _format);
// ...
_heightsA = WgslGpu.CreateBuffer(gpu, BufferUsage.Storage, HeightBytes);
_heightsB = WgslGpu.CreateBuffer(gpu, BufferUsage.Storage, HeightBytes);

//A step reads one buffer as the current heights and overwrites the other (the previous
//  heights) with the next ones; the two groups alternate the roles
BindGroupLayout stepLayout = Wgpu.ComputePipelineGetBindGroupLayout(_simulation, 0);
int simulationBytes = SimulationFloats * sizeof(float);
_stepFromA = WgslGpu.CreateBindGroup(gpu, stepLayout, new[] { (_simulationBuffer, simulationBytes), (_heightsA, HeightBytes), (_heightsB, HeightBytes) });
_stepFromB = WgslGpu.CreateBindGroup(gpu, stepLayout, new[] { (_simulationBuffer, simulationBytes), (_heightsB, HeightBytes), (_heightsA, HeightBytes) });
Wgpu.BindGroupLayoutRelease(stepLayout);

BindGroupLayout surfaceLayout = Wgpu.RenderPipelineGetBindGroupLayout(_surface, 0);
_surfaceGroup = WgslGpu.CreateBindGroup(gpu, surfaceLayout, new[] { (_surfaceBuffer, SurfaceFloats * sizeof(float)), (_heightsA, HeightBytes) });
Wgpu.BindGroupLayoutRelease(surfaceLayout);
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/RippleWebGpuRenderer.cs
// 1) Advance the waves
var computeDescriptor = new ComputePassDescriptor();
ComputePassEncoder compute = Wgpu.CommandEncoderBeginComputePass(frame.Encoder, &computeDescriptor);
Wgpu.ComputePassEncoderSetPipeline(compute, _simulation);
for (int step = 0; step < StepsPerFrame; step++)
{
    Wgpu.ComputePassEncoderSetBindGroup(compute, 0, step % 2 == 0 ? _stepFromA : _stepFromB, 0, null);
    Wgpu.ComputePassEncoderDispatchWorkgroups(compute,
        (uint)((GridWidth + WorkgroupSize - 1) / WorkgroupSize), (uint)((GridHeight + WorkgroupSize - 1) / WorkgroupSize), 1);
}
Wgpu.ComputePassEncoderEnd(compute);
Wgpu.ComputePassEncoderRelease(compute);

// 2) Shade the water
// ... a render pass: one full-screen triangle whose fragment shader reads _heightsA
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/WgslGpu.cs
/// <summary>A compute pipeline running the module's "step" entry point.</summary>
public static ComputePipeline CreateComputePipeline(Device device, ShaderModule module)
{
    fixed (byte* step = "step"u8)
    {
        var descriptor = new ComputePipelineDescriptor
        {
            Compute = new ComputeState { Module = module, EntryPoint = WgpuString.FromPinned(step, 4) },
        };
        return Wgpu.DeviceCreateComputePipeline(device, &descriptor);
    }
}
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/RippleWebGpuRenderer.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/WgslGpu.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/RippleRain.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/RippleTests.cs`

**Sharp edges.**
- Use an even number of steps per frame, so the newest state always ends up back in
  the buffer the render pass's bind group reads; with an odd count the picture would
  alternate between two states.
- The leapfrog wave step needs only two buffers: it reads the current heights and
  overwrites the previous ones with the next, because each cell's previous value is
  read once, by the invocation that replaces it.
- Derive the bind group layouts from the pipelines (`...GetBindGroupLayout(pipeline, 0)`)
  and release each layout once the bind groups exist; the bind groups hold what they
  need.
- WebGPU creates every buffer zero-filled, so a still surface needs no upload; the
  simulation's storage buffers are never written from the CPU at all.
- Dispatch whole workgroups and bounds-check in the shader (`if (id.x >= w || id.y >= h)`),
  because the grid need not be a multiple of the workgroup size.
- Keep the step stable: the renderer computes the two axis weights so their sum is
  half the stability limit, and splits them by the cells' shape in the view so the
  waves travel equally fast across and down.
- The compute pass and the render pass go into the same command encoder the frame
  carries, so the GPU orders them and nothing waits on the CPU.
- Everything the renderer creates is released in `OnDeviceLost` and `Dispose` - every
  bind group, buffer, pipeline and module - and never the device or the queue. The
  helper also sets no labels, and its class comment says why.
- WGSL compiles only on a device. The unit tests pin the source text instead: the
  `step` compute entry point, the two storage bindings, and uniform arrays sized to
  every palm and every drop a frame can carry.

### Ray-march an SDF solid in a full-screen WGSL fragment shader

**When you want this.** One 3D object - an emblem, a logo, a crystal - should be drawn
solid, lit and turning, over a 2D background, without meshes, a depth buffer or a 3D
engine: one full-screen triangle and a fragment shader.

**The MVVM shape.** Not a view-model concern. The renderer computes, per frame on the
CPU, where the object is, how large, and the rotation from view space into the
object's own space, and writes them into one uniform block. The fragment shader
draws the background, then marches a ray per pixel through a signed distance
function of the object, and shades the hit with a normal from the distance
function's gradient.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/HolyInannaWebGpuRenderer.cs
// The star as a solid: its shape extruded, each ray ridged along its middle, the centre raised
fn solid(p: vec3<f32>) -> f32 {
    let d2 = starDistance(p.xy);
    let thickness = 0.035 + 0.55 * min(max(-d2, 0.0), 0.22) + 0.10 * (1.0 - smoothstep(0.0, 0.26, length(p.xy)));
    let dz = abs(p.z) - thickness;
    return (min(max(d2, dz), 0.0) + length(max(vec2<f32>(d2, dz), vec2<f32>(0.0)))) * 0.8;
}
// ...
if (reach < 1.08) {
    let origin = toStar(vec3<f32>(s, 2.0));
    let ray = toStar(vec3<f32>(0.0, 0.0, -1.0));
    var travelled = 0.0;
    var hit = false;
    var closest = 1000.0;
    var closestAt = 0.0;
    for (var i = 0; i < 80; i = i + 1) {
        let d = solid(origin + ray * travelled);
        if (d < closest) {
            closest = d;
            closestAt = travelled;
        }
        if (d < 0.0015) {
            hit = true;
            break;
        }
        travelled = travelled + max(d, 0.004);
        if (travelled > 4.0) { break; }
    }

    // Antialiased edge: a near miss still covers part of the pixel
    let coverage = select(1.0 - smoothstep(0.0, 1.5 / radius, closest), 1.0, hit);
    if (coverage > 0.0) {
        let at = select(closestAt, travelled, hit);
        col = mix(col, shadeStar(origin + ray * at), coverage);
    }
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/HolyInannaWebGpuRenderer.cs
/// <summary>
/// Writes the rotation from view space into the star's own space as three rows of four
/// floats (the fourth unused). The star is turned by its spin about its own axis, then
/// tilted about the view's vertical and horizontal axes: view = Rx(tiltX) Ry(tiltY) Rz(spin)
/// star, so view-to-star is that matrix transposed.
/// </summary>
internal static void WriteViewToStar(Span<float> rows, float tiltX, float tiltY, float spin)
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/HolyInannaWebGpuRenderer.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/HolyInannaMotion.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/HolyInannaTests.cs`

**Sharp edges.**
- Extrude a 2D signed distance into 3D with the standard intersection of the shape's
  distance and a slab (`max(d2, dz)` inside, the length of the positive parts
  outside), and vary the slab's thickness with the 2D distance to get ridges and a
  raised centre for nothing.
- A thickness that changes with position makes the field only approximately a
  distance, so scale it down (`* 0.8`) and the march stays conservative.
- March only where the object can be (`reach < 1.08`); every other pixel costs the
  background alone.
- Keep the closest approach along the ray. A near miss within a pixel and a half then
  becomes partial coverage, which antialiases the silhouette with no multisampling.
- Rotate the ray into the object's space rather than the object into the view: the
  CPU writes one view-to-object matrix as three `vec4` rows, so the distance function
  stays in object coordinates and is never transformed per sample. The tests check
  the matrix is a rotation, and that an untilted object only spins about the line of
  sight.
- Take the normal from four extra distance samples on a tetrahedron (`k.xyy`,
  `k.yyx`, `k.yxy`, `k.xxx`) and rotate it back into view space for lighting.
- Decide the object's motion on the CPU, in a class a unit test can step. Holy
  Inanna's star keeps to a wandering path of its own; the palms can draw it at most
  `MaxPalmPull` off that path and only over seconds, and their activity eases its
  size between `CalmScale` and `ActiveScale` - by design the palms influence the star
  and never disturb it, and the tests pin those limits.

### Draw many instanced quads over a full-screen backdrop in one WebGPU render pass

**When you want this.** A visual is a background plus many small shaded objects -
crystals, sparks, labels - each with its own position, size, colour and phase, and you
want them in one render pass with no vertex buffers, no per-object draw calls and
correct translucency over the background.

**The MVVM shape.** Not a view-model concern. A CPU-side model of the objects (here a
seeded `CrystalGarden`) writes them, a fixed number of floats each, into one reused
uniform block after a small header. Two pipelines share that block: a full-screen
backdrop that replaces what is in the target, then an instanced quad pipeline whose
vertex shader reads its object by `instance_index` and whose fragment shader returns
premultiplied colour, blended over the backdrop. One draw call each, in the same pass.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/CrystalsWebGpuRenderer.cs
struct Garden {
    resolution: vec2<f32>,
    time: f32,
    activity: f32,
    count: f32,
    pad0: f32,
    pad1: f32,
    pad2: f32,
    palms: array<vec4<f32>, 4>,
    crystals: array<vec4<f32>, 288>,
};
@group(0) @binding(0) var<uniform> g: Garden;
// ...
@vertex fn vs(@builtin(vertex_index) vertex: u32, @builtin(instance_index) instance: u32) -> CrystalVertex {
    let a = g.crystals[instance * 3u];
    let b = g.crystals[instance * 3u + 1u];
    var corners = array<vec2<f32>, 6>(
        vec2<f32>(-1.0, 0.0), vec2<f32>(1.0, 0.0), vec2<f32>(-1.0, 1.0),
        vec2<f32>(-1.0, 1.0), vec2<f32>(1.0, 0.0), vec2<f32>(1.0, 1.0));
    let c = corners[vertex];
    let pad = b.x * MARGIN;

    // The crystal's own frame, in pixels: x across its axis, y along it from the base
    let local = vec2<f32>(c.x * (b.x + pad), mix(-pad, a.w + pad, c.y));
    let along = vec2<f32>(cos(a.z), sin(a.z));
    let across = vec2<f32>(-along.y, along.x);
    let pixel = a.xy + along * local.y + across * local.x;
    // ...
}
// ...
// Premultiplied: the glass covers what is behind it; the light only adds
return vec4<f32>(col * alpha + light, alpha);
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/CrystalsWebGpuRenderer.cs
_backdrop = WgslGpu.CreateRenderPipeline(gpu, _backdropModule, _format);
_crystals = WgslGpu.CreateRenderPipeline(gpu, _crystalModule, _format, premultipliedBlend: true);
_gardenBuffer = WgslGpu.CreateBuffer(gpu, BufferUsage.Uniform | BufferUsage.CopyDst, GardenFloats * sizeof(float));

// The two pipelines' layouts are each derived from their own shader, so each gets its
//  own bind group - both over the one uniform buffer
// ...
RenderPassEncoder pass = Wgpu.CommandEncoderBeginRenderPass(frame.Encoder, &descriptor);
Wgpu.RenderPassEncoderSetPipeline(pass, _backdrop);
Wgpu.RenderPassEncoderSetBindGroup(pass, 0, _backdropGroup, 0, null);
Wgpu.RenderPassEncoderDraw(pass, 3, 1, 0, 0);
if (count > 0)
{
    Wgpu.RenderPassEncoderSetPipeline(pass, _crystals);
    Wgpu.RenderPassEncoderSetBindGroup(pass, 0, _crystalGroup, 0, null);
    Wgpu.RenderPassEncoderDraw(pass, 6, (uint)count, 0, 0);
}
Wgpu.RenderPassEncoderEnd(pass);
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/WgslGpu.cs
public static RenderPipeline CreateRenderPipeline(Device device, ShaderModule module, TextureFormat format, bool premultipliedBlend = false)
{
    fixed (byte* vs = "vs"u8)
    fixed (byte* fs = "fs"u8)
    {
        //Premultiplied source-over: out = src + dst * (1 - src.a)
        var over = new BlendComponent { Operation = BlendOperation.Add, SrcFactor = BlendFactor.One, DstFactor = BlendFactor.OneMinusSrcAlpha };
        var blend = new BlendState { Color = over, Alpha = over };
        var target = new ColorTargetState { Format = format, WriteMask = ColorWriteMask.All, Blend = premultipliedBlend ? &blend : null };
        // ...
    }
}
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/CrystalsWebGpuRenderer.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/CrystalGarden.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/WgslGpu.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/CrystalsTests.cs`

**Also shown by.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealWebGpuRenderer.cs` (the
same shape with two `WgslPass` draws: a full-screen plasma, then every star as an
instanced, antialiased quad blended over it - see
[Draw a scene with WebGpuRenderView and raw WGSL](#draw-a-scene-with-webgpurenderview-and-raw-wgsl)),
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/FlowersWebGpuRenderer.cs` (a felt
backdrop and up to 80 flowers at six `vec4`s each, written back to front by
`FlowerMeadow.WriteInstances` so a flower lower in the view stands in front - see
[Share one formula between a C# simulation and a WGSL shader and pin it with a test](#share-one-formula-between-a-c-simulation-and-a-wgsl-shader-and-pin-it-with-a-test))

**Sharp edges.**
- Make the per-object stride a whole number of `vec4`s (three here), because a WGSL
  uniform array of `vec4<f32>` is what lays out with no padding surprises; the tests
  pin the stride and the array length to the C# constants.
- A uniform array has a fixed length, so the model has a fixed capacity (96 crystals,
  288 vectors) and the draw passes the live count as the instance count. When the
  garden is full it starts its oldest crystal fading rather than refusing to grow.
- Write the objects oldest first, so the newest are drawn last and therefore on top.
- Size each quad to the object plus a margin for its glow, and do the shape in the
  fragment shader from the quad's local coordinates (a signed distance to the
  outline), which antialiases the edge for free.
- Premultiplied source-over (`One`, `OneMinusSrcAlpha`) lets one output do two
  things: colour times alpha covers what is behind it, and anything added with zero
  alpha - a glow, a sparkle - only adds light.
- Two pipelines whose layouts are derived from their own shaders need their own
  bind groups, even over the same buffer; build both when the device is ready and
  release them, the buffer, the pipelines and the modules when it goes away.
- Pass the flat `index` to the fragment shader with `@interpolate(flat)`, so each
  fragment reads its own object's data rather than an interpolated index.

### Share one formula between a C# simulation and a WGSL shader and pin it with a test

**When you want this.** The CPU decides something from a field the GPU also draws - which
objects stand in a light the shader paints, which cells a brush the shader shows will
touch - and the two must never disagree, or the user sees an object behave as if it were in
the dark while it sits in the light.

**The MVVM shape.** Not a view-model concern. The C# model owns the formula as public static
methods. The shader repeats the formula, written out the same way. Whatever the formula's
parameters are this frame - here, how far the light reaches - the C# side computes once and
hands to the shader in the uniform block, so there is one source for them. A unit test reads
the shader source and checks that it declares those uniform fields and uses them in the same
expression, because the shader itself can only be compiled on a device.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/FlowerMeadow.cs
public static (float Across, float Down) LightReach(ReadOnlySpan<float> palms)
{
    float inView = 0f;
    for (int k = 0; k < PalmAttractorField.MaxAttractors; k++)
    {
        inView += Math.Min(palms[(k * PalmMotion.Stride) + 2], 1f);
    }
    float pair = Math.Clamp(inView - 1f, 0f, 1f);
    return (SingleReachAcross + ((PairReachAcross - SingleReachAcross) * pair),
            SingleReachDown + ((PairReachDown - SingleReachDown) * pair));
}
// ...
public static float LightAt(float x, float y, ReadOnlySpan<float> palms, float aspect)
{
    var (across, down) = LightReach(palms);
    float light = 0f;
    for (int k = 0; k < PalmAttractorField.MaxAttractors; k++)
    {
        int at = k * PalmMotion.Stride;
        float strength = palms[at + 2];
        if (strength <= 0.001f) { continue; }

        float dx = (x - palms[at]) * aspect / across;
        float dy = (y - palms[at + 1]) / down;
        light += strength * (float)Math.Exp(-((dx * dx) + (dy * dy)));
    }
    return Math.Min(light, 1f);
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/FlowersWebGpuRenderer.cs
struct Meadow {
    resolution: vec2<f32>,
    time: f32,
    activity: f32,
    count: f32,
    reachAcross: f32,
    reachDown: f32,
    pad0: f32,
    // ...
};
// ...
// The palm light: a soft oval round each open palm, reaching as far as FlowerMeadow.LightReach says
var light = 0.0;
for (var k = 0; k < 4; k = k + 1) {
    let palm = m.palms[k];
    if (palm.z > 0.001) {
        let d = vec2<f32>((uv.x - palm.x) * aspect / m.reachAcross, (uv.y - palm.y) / m.reachDown);
        light = light + palm.z * exp(-dot(d, d));
    }
}
light = min(light, 1.0);
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/FlowersWebGpuRenderer.cs
var (reachAcross, reachDown) = FlowerMeadow.LightReach(_palms.Palms);
_meadowUniforms[4] = count;
_meadowUniforms[5] = reachAcross;
_meadowUniforms[6] = reachDown;
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/FlowersTests.cs
[Fact]
public void The_felt_is_lit_with_the_meadows_own_palm_light()
{
    //The same oval as FlowerMeadow.LightAt, its reach handed over in the uniform block
    FlowersWebGpuRenderer.FeltWgsl.Should().Contain("reachAcross: f32,");
    FlowersWebGpuRenderer.FeltWgsl.Should().Contain("reachDown: f32,");
    FlowersWebGpuRenderer.FeltWgsl.Should().Contain(
        "let d = vec2<f32>((uv.x - palm.x) * aspect / m.reachAcross, (uv.y - palm.y) / m.reachDown);");
    FlowersWebGpuRenderer.FeltWgsl.Should().Contain("light = light + palm.z * exp(-dot(d, d));");
}
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/FlowerMeadow.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/FlowersWebGpuRenderer.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/FlowersTests.cs`

**Sharp edges.**
- Feed both sides the same inputs. Here both read the palms in the same layout - four
  floats each, already smoothed by the same `PalmMotion` - and both work in view
  coordinates corrected by the same aspect ratio, so the oval is the same shape on screen.
- Compute a parameter that changes per frame in one place and pass it down. The light's
  reach grows smoothly from one palm's oval to two palms' as the second palm's strength
  rises; the renderer asks `LightReach` for it each frame and writes it into the uniform
  block, so the shader never carries a copy of the numbers that could drift.
- Put the new fields where padding was, so the uniform block's layout - and every offset
  after it - stays the same.
- Pin the expression, not just the inputs: the test checks the shader's distance and
  accumulation lines verbatim, and the model's own tests pin what the formula must do (one
  palm alone lights about a quarter of the view, the light reaches further as a second
  palm comes into view, two palms in the two halves light all of it).
- Let the C# side use the formula for decisions and nothing else - whether a flower
  sprouts, grows faster, or withers - and let the shader use it for the picture; the test
  then guarantees that what the user sees lit is what the model treats as lit.
- The same test style pins the other shader contracts: array lengths against the C#
  capacities, and the shader constants a model relies on (`const PETALS = 8.0;` for the
  flowers' petal count).

### Compute a frame once and let two graphics APIs draw it

**When you want this.** The same visual is offered through two graphics APIs - a
GPU Skia path and a WebGPU path, say - and the two must stay the same picture rather
than drift apart as each is tuned.

**The MVVM shape.** One API-neutral scene class computes everything per frame that
is not a shader: animation state, positions, sizes, brightness, the shader's
uniforms in shader space. It exposes them as flat spans with documented strides.
Each renderer advances the scene once per frame on its rendering thread and only
copies the spans into its own API's buffers.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealScene.cs
/// <summary>
/// The Ethereal visual's state for one frame, independent of the graphics API that draws it:
/// the palm attractors as the plasma shader reads them, and every star's position, size and
/// brightness. Both renderers - <see cref="EtherealSkiaRenderer"/> (Ethereal - OpenGL) and
/// <see cref="EtherealWebGpuRenderer"/> (Ethereal - WebGPU) - draw from the same scene, which
/// is what makes the two versions the same visual. Call <see cref="Advance"/> once per
/// rendered frame, on the thread that renders, then read the spans.
/// </summary>
// ...
public sealed class EtherealScene
{
    /// <summary>The number of stars in the starfield.</summary>
    public const int StarCount = 220;

    /// <summary>The floats per palm in <see cref="Palms"/>: shader-space x, y, and strength.</summary>
    public const int PalmStride = 3;

    /// <summary>The floats per star in <see cref="Stars"/>: center x, center y, radius (pixels), and alpha 0..1.</summary>
    public const int StarStride = 4;
    // ...
    public void Advance(float time, float width, float height, float pixelScale)
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealWebGpuRenderer.cs
_scene.Advance(_clock(), width, height, (float)_pixelScale());
// ...
// The stars' block: resolution, then the stars exactly as the scene lays them out
_starsUniforms[0] = width;
_starsUniforms[1] = height;
_scene.Stars.CopyTo(_starsUniforms.AsSpan(4));
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/EtherealWebGpuRendererTests.cs
[Fact]
public void The_stars_shader_holds_every_star_of_the_scene()
{
    EtherealWebGpuRenderer.StarsWgsl.Should().Contain($"items: array<vec4<f32>, {EtherealScene.StarCount}>");
    EtherealScene.StarStride.Should().Be(4);
}
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealScene.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealSkiaRenderer.cs` and
`EtherealWebGpuRenderer.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/EtherealSceneTests.cs` and
`EtherealWebGpuRendererTests.cs`

**Sharp edges.**
- Lay the spans out the way the less forgiving API wants them. The star stride is
  four floats because that is one `vec4` in a WGSL uniform array, so the WebGPU
  renderer copies the whole span in one call; the Skia renderer reads the same four
  floats per `DrawCircle`.
- Convert into shader space once, in the scene, so neither renderer repeats the
  aspect correction - and a test can assert it without either API.
- What only a shader can compute stays in the shaders, and the two shaders are then
  a line-for-line port of each other. Say so in both classes' comments: a change to
  one belongs in the other.
- Seed any randomness at construction and take time as a parameter, so an
  undisturbed frame is a pure function of time; the scene tests compare a fresh
  scene with one that has been running and expect identical stars.
- The scene allocates nothing per frame and is not thread-safe; it is advanced on
  the thread that renders. Cross-thread input reaches it through a thread-safe
  field it reads (see
  [Smooth worker rate data into frame rate animation](#smooth-worker-rate-data-into-frame-rate-animation)).

### Let a rendering session put its own view into the page's panel

**When you want this.** The user can choose between renderers that each need a
different view element - a Skia canvas for one, a WebGPU view for another - and
switching must release whatever the outgoing renderer holds on the GPU, with neither
the page nor the view model naming a view type.

**The MVVM shape.** The rendering library declares a one-property host interface:
the panel a session's view goes into. The page implements it explicitly and hands
itself to the view model when the data context arrives. A factory builds a session
for the chosen kind; the session creates its view in `Start()`, adds it to the
panel, and removes it in `Stop()` - and leaving the visual tree is what releases the
view's GPU resources.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/IVisualizerCanvasHost.cs
public interface IVisualizerCanvasHost
{
    /// <summary>
    /// The panel a session adds its view to when it starts and removes it from when it stops.
    /// Only one session's view is in it at a time.
    /// </summary>
    Panel Container { get; }
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/PalmVisualizer.UI/Views/MainPage.xaml.cs
//The panel the visualizer sessions show their views in
(DataContext as IManageVisualizerCanvas)?.SetVisualizerCanvasHost(this);
// ...
//The one thing a visualizer session needs from this page (see IVisualizerCanvasHost)
Panel IVisualizerCanvasHost.Container => VisualizerCanvas;
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/VisualizerSession.cs
public void Start()
{
    if (IsStarted) { return; }

    _view = CreateView();
    _host.Container.Children.Add(_view);
    _isPaused = false;
    _clock.Start();
    IsStarted = true;
}
// ...
public void Stop()
{
    if (!IsStarted) { return; }

    //Cleared first, so whatever the view raises while it unloads (a WebGPU view reports its
    //  device going away) is recognized as the stop rather than a problem
    IsStarted = false;
    _clock.Stop();

    //Leaving the visual tree is what releases the view's GPU context or device
    _host.Container.Children.Remove(_view);
    _view = null;
    OnStopped();
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/PalmVisualizer.Core/ViewModels/MainViewModel.cs
private void SwitchVisualizer()
{
    //A session draws one visualizer for its whole life: switching replaces it. In Camera
    //  Mode that is all - the next "Visualize!" starts the new choice
    StopVisualizer();
    if (IsVisualizeMode)
    {
        _reportedOpenPalmCount = 0;
        StartVisualizer();
        StatusText = OpenPalmPrompt;
    }
}
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/IVisualizerCanvasHost.cs`,
`IVisualizerSession.cs`, `VisualizerSessionFactory.cs`, `VisualizerSession.cs` and
`WebGpuVisualizerSession.cs`
`PalmVisualizer/src/PalmVisualizer.UI/Views/MainPage.xaml.cs` and
`Views/MainPage.xaml`
`PalmVisualizer/src/PalmVisualizer.Core/ViewModels/MainViewModel.cs`
`PalmVisualizer/tests/PalmVisualizer.PlayTests/AppFixture.cs`

**Sharp edges.**
- The panel is a plain `Grid` in the XAML. The page names no renderer type, so a new
  visual needs a kind, a dropdown option, a session class and a factory case, nothing
  else - PalmVisualizer's Ripple, Holy Inanna, Crystals and Flowers visualizers were
  added exactly that way.
- Put the lifecycle in one abstract base (`VisualizerSession`) and the per-API view in a
  second (`WebGpuVisualizerSession`), so a WebGPU visual's own session is a constructor
  and a one-line `CreateRenderer`. The base takes its status-line name from the option
  list (`VisualizerOption.For(Kind).DisplayName`), so a problem message names the
  visualizer the user picked.
- A session draws one renderer for its whole life. Choosing another replaces the
  session; pause and resume are for leaving and re-entering the screen, not for
  switching.
- Clear the started flag before removing the view. A WebGPU view reports its device
  going away as it unloads, and the session must recognize that as its own stop
  rather than report a problem.
- The session's clock is a `Stopwatch` that stops while the session is paused, so a
  pause is invisible to the visual.
- Because the view is created in `Start()`, a fake session that never calls it never
  builds a GPU view - which is what lets UI tests run on a head with no GPU and no
  WebGPU provider.

### Smooth worker rate data into frame rate animation

**When you want this.** Values arrive from a background producer at an irregular
rate and must drive a smooth animation that runs at the render rate, without
snapping when values appear, change or disappear.

**The MVVM shape.** A small thread-safe field object sits between the two. The
producer sets targets from its own thread; the renderer steps the field once per
frame and copies the state into a reusable buffer. Slots are keyed by a stable id
so a moving item keeps its animation state.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/PalmAttractorField.cs
public const int MaxAttractors = 4;

/// <summary>How quickly a slot's position glides toward its target, per second (higher = tighter chase).</summary>
public const float PositionLerpPerSecond = 12f;

/// <summary>How quickly a newly seen palm's influence swells in, per second.</summary>
public const float StrengthAttackPerSecond = 4f;

/// <summary>How quickly a closed or lost palm's influence melts away, per second.</summary>
public const float StrengthReleasePerSecond = 2.5f;
// ...
public void SetTargets(IReadOnlyList<PalmAttractor> palms)
{
    lock (_lock)
    {
        Span<bool> seen = stackalloc bool[MaxAttractors];

        if (palms != null)
        {
            foreach (PalmAttractor palm in palms)
            {
                int slotIndex = FindSlot(palm.Id);
                if (slotIndex < 0) { continue; }

                Slot slot = _slots[slotIndex];
                if (slot.Id != palm.Id)
                {
                    //A freshly claimed slot starts AT the palm with no strength, so the
                    //  influence swells in place instead of sweeping over from stale state
                    slot.Id = palm.Id;
                    slot.X = palm.X;
                    slot.Y = palm.Y;
                    slot.Strength = 0f;
                }
                slot.TargetX = palm.X;
                slot.TargetY = palm.Y;
                slot.TargetStrength = 1f;
                seen[slotIndex] = true;
            }
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            if (!seen[i] && _slots[i].Id != 0)
            {
                _slots[i].TargetStrength = 0f;
            }
        }
    }
}

/// <summary>
/// Advances the field by one rendered frame: positions glide toward their targets and
/// strengths ease toward full (attack) or nothing (release); fully released slots are
/// freed. Safe to call from any thread - the renderer calls it once per frame.
/// </summary>
/// <param name="deltaSeconds">The seconds elapsed since the previous step.</param>
public void Step(float deltaSeconds)
{
    if (deltaSeconds <= 0f) { return; }

    //Exponential approach: framerate-independent, and never overshoots
    float positionBlend = 1f - (float)Math.Exp(-PositionLerpPerSecond * deltaSeconds);
    float attackBlend = 1f - (float)Math.Exp(-StrengthAttackPerSecond * deltaSeconds);
    float releaseBlend = 1f - (float)Math.Exp(-StrengthReleasePerSecond * deltaSeconds);

    lock (_lock)
    {
        foreach (Slot slot in _slots)
        {
            if (slot.Id == 0) { continue; }

            slot.X += (slot.TargetX - slot.X) * positionBlend;
            slot.Y += (slot.TargetY - slot.Y) * positionBlend;

            float strengthBlend = slot.TargetStrength > slot.Strength ? attackBlend : releaseBlend;
            slot.Strength += (slot.TargetStrength - slot.Strength) * strengthBlend;

            if (slot.TargetStrength <= 0f && slot.Strength < FreeSlotStrength)
            {
                slot.Id = 0;
                slot.Strength = 0f;
            }
        }
    }
}
// ...
//Returns the index of the slot already owned by this id, else a free slot, else -1.
//  A slot mid-fade keeps its id, so a returning palm re-attaches instead of popping.
private int FindSlot(int id)
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/PalmAttractorField.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/PalmAttractorFieldTests.cs`

**Sharp edges.**
- An exponential approach rather than a linear step is framerate-independent and
  never overshoots, so a long frame cannot make the animation lurch past its
  target.
- Attack and release use different rates, so appearing feels different from
  disappearing.
- A newly claimed slot is placed at the incoming position with zero strength, so
  the influence swells in place rather than sweeping in from wherever the slot was
  last used.
- A slot that is fading out keeps its id until its strength falls below a small
  epsilon, so an item that reappears re-attaches to its own fade instead of
  restarting. There is a test named for exactly that.
- Capacity is fixed and extras are dropped rather than queued.
- The copy-out method writes into a caller-owned buffer and validates its length,
  which is what lets the renderer stay allocation-free.
- The class documents that all members are thread-safe, and that claim is what
  lets the view model feed it straight from a worker thread without marshalling.

### Keep a pipeline and a renderer decoupled by a normalized seam

**When you want this.** Two libraries have to cooperate every frame, and you do
not want either one to depend on the other's concepts.

**The MVVM shape.** Define the narrowest possible value type that describes what
the renderer needs, put it in the rendering library, and let the view model
translate.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/PalmAttractor.cs
/// <summary>
/// One open palm the visualization should be drawn toward, in normalized screen
/// coordinates. This is the whole seam between the vision pipeline and the rendering:
/// the consumer maps whatever it tracks into these points (mirroring the X coordinate
/// when the user watches a mirror-style view) and hands them to
/// <see cref="IVisualizerSession.UpdatePalms"/>.
/// </summary>
public readonly struct PalmAttractor
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PalmAttractor"/> struct.
    /// </summary>
    /// <param name="id">A stable identifier for the palm while it stays in view.</param>
    /// <param name="x">The palm's horizontal position, 0 (left) .. 1 (right) across the visual.</param>
    /// <param name="y">The palm's vertical position, 0 (top) .. 1 (bottom) down the visual.</param>
    public PalmAttractor(int id, float x, float y)
    {
        Id = id;
        X = x;
        Y = y;
    }

    /// <summary>
    /// A stable identifier for the palm. The same physical hand should keep the same id
    /// from update to update so its glow follows it instead of re-fading in.
    /// </summary>
    public int Id { get; }

    /// <summary>The palm's horizontal position, 0 (left) .. 1 (right) across the visual.</summary>
    public float X { get; }

    /// <summary>The palm's vertical position, 0 (top) .. 1 (bottom) down the visual.</summary>
    public float Y { get; }
}
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/VisualizerSession.cs
public void UpdatePalms(IReadOnlyList<PalmAttractor> palms) => AttractorField.SetTargets(palms);
```

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/PalmAttractor.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/IVisualizerSession.cs` and
`VisualizerSession.cs`

**Sharp edges.**
- Normalized coordinates, not pixels, so a window resize needs no re-mapping
  anywhere.
- The stable id travels across the seam. That single field is what lets the
  renderer's easing follow a moving item instead of restarting.
- The seam type carries no confidence scores, no state flag and no landmarks: the
  view model filters before translating, so "what counts" stays an application
  policy rather than a rendering one.
- The documentation names the caller's responsibility - mirroring - explicitly,
  which is how a coordinate-convention pitfall stays documented at the boundary
  where it matters.

### Offer a CPU fallback for a GPU rendering path behind one switch

**When you want this.** Your visual runs on the GPU by default but must be
runnable on the CPU path for a head, a machine or a test that cannot use one, and
you want the two to be the same scene rather than two code paths.

**The MVVM shape.** One property on the canvas, set once before the first frame,
chosen from an environment variable so no rebuild is needed. When the window itself is
drawn on the CPU the canvas's frames are too, without the switch, and it says so
through an event. The drawing code is identical either way.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealOpenGLSession.cs
/// <summary>
/// "Ethereal - OpenGL": the Ethereal scene drawn by <see cref="EtherealSkiaRenderer"/> on a
/// <see cref="SkiaGpuCanvas"/> - Skia straight into the window's frame, on the GPU whenever the
/// window is drawn on the GPU. When the window is drawn on the CPU the same frames are too and
/// <see cref="IVisualizerSession.Problem"/> says so. The name is the visualizer's original one;
/// nothing here goes through OpenGL any more. Set the environment variable
/// <c>PALMVISUALIZER_USE_CPU=1</c> to draw on the CPU deliberately.
/// </summary>
// ...
_canvas = new SkiaGpuCanvas
{
    UseGpu = Environment.GetEnvironmentVariable("PALMVISUALIZER_USE_CPU") != "1",
    TargetFrameRate = 60,
};
// ...
_canvas.GpuUnavailable += (_, reason) =>
    ReportProblem($"Ethereal - OpenGL is drawing on the CPU: {reason}.");
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Rendering/SkiaGpuCanvas.cs
if (UseGpu)
{
    DrawFrame(canvas, info, scale);
}
else
{
    if (_frame == null || _frame.Width != width || _frame.Height != height)
    {
        _frame?.Dispose();
        _frame = new SKBitmap(info);
    }
    using (var surface = SKSurface.Create(info, _frame.GetPixels(), _frame.RowBytes))
    {
        DrawFrame(surface.Canvas, info, scale);
    }
    canvas.DrawBitmap(_frame, 0, 0, new SKSamplingOptions(SKFilterMode.Linear));
}
```

**Variant: a choice in the user interface.** SimpleCbxVideoPlayer lets a person choose the
path from a drop-down while a clip plays, and one of the choices refuses to fall back. The
library declares the choices as an enum of its own, so the view model names no type from the
video packages, and the controller turns the choice into the presenter's settings and settles
the path at once:

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs
/// <summary>Which render path the application is asking for. Re-applied the moment it is set.</summary>
public VideoRenderPathOption RenderPath
{
    get => renderPath;
    set
    {
        if (isDisposed || renderPath == value) { return; }

        renderPath = value;
        presenter.RenderPath = ToPresenterPath(value);
        presenter.ComposeOffThread = value == VideoRenderPathOption.GpuOffThread;
        ResolveRenderPath();
    }
}

/// <summary>Which render path is actually running.</summary>
public VideoRenderBackendOption ActiveRenderPath =>
    isDisposed || presenter.ActiveRenderPath == VideoRenderBackend.Cpu
        ? VideoRenderBackendOption.Cpu
        : VideoRenderBackendOption.Gpu;
// ...
public VideoRenderBackendOption ResolveRenderPath()
{
    if (isDisposed) { return VideoRenderBackendOption.Cpu; }

    try
    {
        presenter.ResolveRenderPath();
        ClearError();
    }
    catch (VideoPlaybackException exception)
    {
        //GpuNoFallback on a machine with no usable graphics device. This is the whole point of that
        //  setting: it says so instead of quietly degrading, and the application shows the message.
        Report(exception.Message);
    }

    RaiseRenderPathStatus(null);
    return ActiveRenderPath;
}
// ...
private static VideoRenderPath ToPresenterPath(VideoRenderPathOption option) => option switch
{
    VideoRenderPathOption.Cpu => VideoRenderPath.Cpu,
    VideoRenderPathOption.GpuNoFallback => VideoRenderPath.GpuNoFallback,
    _ => VideoRenderPath.GpuAuto,
};
```

The automatic choice falls back to the processor and says so; the insisting one makes the
presenter throw, and its message goes to the status line word for word.

**Where to look.**
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/EtherealOpenGLSession.cs`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/SkiaGpuCanvas.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/EtherealSkiaRendererTests.cs`
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs` and
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Playback/VideoRenderPathOption.cs`

**Also shown by.**
`BrixInvaders/src/libs/BrixInvaders.Game/Hosting/BrixInvadersGameHost.cs`
(`UseGpuTier()` and `PrepareCanvas`: the engine canvas's `UseGpuRendering` is set
from `BRIXINVADERS_USE_CPU` before the first access to the canvas's host, because
the render tier cannot change once the engine's scene pipeline exists)

**Sharp edges.**
- An environment switch is read once, before the first frame; on an engine canvas, before
  the canvas's host is read for the first time. A choice that can change while the
  application runs has to be settled the moment it is made, not at the next frame.
- What was asked for and what is running are two properties. Show the second.
- The default is the negative test, so an unset or garbage value keeps the GPU
  path.
- The CPU frame is drawn at the same pixel size as the GPU one, into a bitmap that is
  reused until the size changes, and the window only shows the finished picture.
- A window that is drawn on the CPU needs no switch, and the event's reason reaches
  the status line, so a slow frame rate there is explained rather than mysterious.
- Because the fallback is Skia's raster backend, the same shader can be tested
  headlessly on a raster surface with no window and no GPU, which is exactly what
  the shader tests do.

### Choose the render resolution from the zoom level

**When you want this.** Zooming in should sharpen content, not just scale up a
blurry bitmap, but you do not want to render a poster-sized image at the top of
the ladder.

**The MVVM shape.** A small value type in the library owns the zoom ladder and the
resolution rule. The view model asks it for a resolution and passes that to the
renderer; nothing about resolution lives in the page.

**Code.**

```csharp
// From CodeBrix.Samples/PdfSideBySide/src/libs/PdfSideBySide.PdfRender/Viewing/ViewZoom.cs
    /// <summary>The fit-the-page level; also the minimum.</summary>
    public const int MinimumPercent = 100;

    /// <summary>The closest look the ladder offers.</summary>
    public const int MaximumPercent = 1000;

    /// <summary>The highest resolution a page is ever rendered at, whatever the zoom.</summary>
    public const int MaximumRenderDpi = 600;

    /// <summary>The zoom levels, in order, that <see cref="ZoomIn"/> and <see cref="ZoomOut"/> step through.</summary>
    public static IReadOnlyList<int> Levels { get; } = [100, 125, 150, 200, 300, 400, 500, 700, 1000];

    private int _index;

    /// <summary>The current level as a percentage (100 = fit the page).</summary>
    public int Percent => Levels[_index];

    /// <summary>The current level as a multiplier of the fit-the-page size (1.0 at 100%).</summary>
    public double Factor => Percent / 100.0;
    // ...
    /// <summary>
    /// The resolution to render a page at for the current level: baseDpi scaled by the
    /// zoom factor so text stays sharp, capped at <see cref="MaximumRenderDpi"/> (past the cap
    /// the image is scaled up a little on screen instead of rendering an enormous bitmap).
    /// </summary>
    public int GetRenderDpi(int baseDpi)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(baseDpi, 1);
        return (int)Math.Min(Math.Round(baseDpi * Factor), MaximumRenderDpi);
    }
```

```csharp
// From CodeBrix.Samples/PdfSideBySide/src/PdfSideBySide.Core/ViewModels/MainViewModel.cs
            var dpi = View.Zoom.GetRenderDpi(_renderer.Dpi);
            var page = await _renderer.RenderCurrentPageAsync(document, dpi, cts.Token);
```

**Where to look.**
`PdfSideBySide/src/libs/PdfSideBySide.PdfRender/Viewing/ViewZoom.cs`
`PdfSideBySide/src/PdfSideBySide.Core/ViewModels/MainViewModel.cs`

**Sharp edges.**
- Here 100 percent means "the whole page fits the pane", not "actual size", and it
  is the minimum. The user can never zoom out past fit, so there is no empty
  border state to design for.
- Pass the resolution per call, so the renderer's own default keeps acting as the
  multiplier's base. Using the property setter instead would clear the cache on
  every zoom step.
- The resolution cap means the on-screen image at the top of the ladder is scaled
  up. That is a deliberate trade, and the comment says so.

### Draw a zoomable document canvas on an SKCanvasElement subclass

**When you want this.** Any document editor - a drawing surface, a map, a score, a
diagram - that has to composite content and repaint fast.

**The MVVM shape.** The canvas control is a view. It implements an interface the
document model owns, so the model can ask for a repaint or set a cursor without
referencing any UI type, and it subscribes to the model's invalidation events.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvas.cs
public sealed class PintaCanvas : SKCanvasElement, ICanvasView
{
    private Document? document;
    private CanvasRenderer? renderer;
    private Drawing.ImageSurface? canvas_surface;
    private SKImage? canvas_image; // snapshot of canvas_surface; kept while the composite is unchanged
    private RectangleI? pending_dirty; // union of invalidated canvas rects; null = everything
    private bool surface_stale = true;
    private ToolCursor? tool_cursor;

    //Marching ants: the dash offset ticks backwards while a selection is
    //visible (upstream ticks -1 per timer fire), wrapping at the dash
    //pattern's period. The redraw is display-only.
    private readonly Microsoft.UI.Xaml.DispatcherTimer ants_timer = new () {
        Interval = TimeSpan.FromMilliseconds (100),
    };
    private float ants_offset;

    public PintaCanvas ()
    {
        IsTabStop = true;
        // ...
        PointerPressed += OnCanvasPointerPressed;
        PointerMoved += OnCanvasPointerMoved;
        PointerReleased += OnCanvasPointerReleased;
        PointerWheelChanged += OnCanvasPointerWheelChanged;
        KeyDown += OnCanvasKeyDown;
        KeyUp += OnCanvasKeyUp;
        // ...
    }

    //The canvas is the window's own, already scaled to the element's logical
    //space: the space the pointer input and the view size are measured in.
    //It runs whenever the window is composed again, not only after Invalidate.
    protected override void RenderOverride (SKCanvas canvas, Windows.Foundation.Size area)
    {
        if (document is null || renderer is null || area.Width <= 0 || area.Height <= 0)
            return;

        Size imageSize = document.ImageSize;
        Size viewSize = document.Workspace.ViewSize;

        // 1. Refresh the unscaled composite of all layers.
        canvas_surface ??= new Drawing.ImageSurface (Drawing.Format.Argb32, imageSize.Width, imageSize.Height);

        if (surface_stale || pending_dirty is not null) {
            // ...
            renderer.Render (layers, canvas_surface, new PointI (0, 0), dirty);
            canvas_image?.Dispose ();
            canvas_image = null;
            surface_stale = false;
            pending_dirty = null;
        }
        // ...
        // 3. The composite, scaled for zoom: nearest-neighbor when zoomed in,
        //    linear when zoomed out (matching upstream).
        double scale = document.Workspace.Scale;
        SKSamplingOptions sampling = scale >= 1
            ? new SKSamplingOptions (SKFilterMode.Nearest)
            : new SKSamplingOptions (SKFilterMode.Linear);
        canvas_image ??= SKImage.FromBitmap (canvas_surface.Bitmap);
        canvas.DrawImage (
            canvas_image,
            new SKRect (0, 0, viewSize.Width, viewSize.Height),
            sampling);
        // ...
    }
}
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvas.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Services/ICanvasView.cs`

**Sharp edges.**
- Zoom is applied by resizing the element and scaling at draw time, not by a
  transform on the scroll viewer; the scroll viewer only ever pans.
- Nearest-neighbor above one-to-one and linear below is what keeps a zoomed-in
  pixel editor from looking blurred.
- `IsTabStop = true` is needed or the canvas never receives key events.
- `RenderOverride` runs whenever the window composes the element again, so nothing in
  it may be expensive when the document has not changed: the composite and the image
  made from it are kept, and both are renewed only after an edit.
- The canvas is already in the element's logical units, the units pointer positions
  arrive in, so the drawing code never sees the display scale. It is not cleared
  either; the checkerboard is what covers the element's background.

### Repaint only the dirty rectangle of a cached composite

**When you want this.** Your document is expensive to composite and most edits
touch a small region.

**The MVVM shape.** The document model raises an invalidation event carrying
either a rectangle or an "entire surface" flag; the view accumulates the union
until the next paint and re-composites only that.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvas.cs
private void OnCanvasInvalidated (object? sender, CanvasInvalidatedEventArgs e)
{
    if (e.EntireSurface || pending_dirty is null && surface_stale) {
        surface_stale = true;
        pending_dirty = null;
    } else if (pending_dirty is { } dirty) {
        pending_dirty = dirty.Union (e.Rectangle);
    } else {
        pending_dirty = e.Rectangle;
    }

    Invalidate ();
}

/// <summary>
/// A selection change alters only the overlay pass, not the layer
/// composite, so the cached surface is left intact and just the overlay
/// is repainted. Without this the marching ants and the selection tools'
/// handles never appear, because changing a selection dirties no pixels
/// and therefore never raises CanvasInvalidated.
/// </summary>
private void OnSelectionChanged (object? sender, EventArgs e)
    => Invalidate ();
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvas.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/EventArgs/CanvasInvalidatedEventArgs.cs`

**Sharp edges.**
- Overlay-only changes dirty no pixels, so they need their own invalidate path or
  they never appear. The comment in the sample records that exact bug.
- Null is used to mean "everything", so the union logic has to check for it before
  unioning.

### Animate an overlay with a timer that stops when unloaded

**When you want this.** A continuously animated overlay - a marching-ants
selection, a caret, a spinner - that must not keep running after its view is gone.

**The MVVM shape.** The timer belongs to the control that draws the animation, and
is started and stopped from the loaded and unloaded events so a closed document's
canvas stops ticking. Animation state that no one else reads stays private to the
view.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvas.cs
//Marching ants: the dash offset ticks backwards while a selection is
//visible (upstream ticks -1 per timer fire), wrapping at the dash
//pattern's period. The redraw is display-only.
private readonly Microsoft.UI.Xaml.DispatcherTimer ants_timer = new () {
    Interval = TimeSpan.FromMilliseconds (100),
};
private float ants_offset;

// ... in the constructor:
ants_timer.Tick += (_, _) => {
    if (document is null || !document.Selection.Visible || document.Selection.SelectionPolygons.Count == 0)
        return;
    ants_offset -= 1;
    if (ants_offset < 0)
        ants_offset += 8; // dash pattern period: 4 on + 4 off
    Invalidate ();
};

//The timer only runs while the canvas is in the tree, so closed
//documents do not keep ticking.
Loaded += (_, _) => ants_timer.Start ();
Unloaded += (_, _) => ants_timer.Stop ();
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvas.cs`

**Sharp edges.**
- Without the unloaded stop, every document ever opened keeps a timer running for
  the life of the process.
- The tick returns early when there is nothing to animate, so the timer costs
  nothing while the overlay is not visible.

### Host a canvas in a scroll viewer and drive zoom and scroll from an interface

**When you want this.** Your document is larger than its viewport and the model,
not the view, decides where the viewport should be after a zoom.

**The MVVM shape.** The scrollable host implements an interface the model owns:
viewport size, scroll offset, a layout pump and focus. The model computes the new
offset; the view just applies it, and never sees a scroll viewer.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Engine/Services/ICanvasView.cs
/// <summary>
/// The scrollable view hosting a document's canvas: viewport metrics and the
/// scroll position, in view (zoomed) coordinates.
/// </summary>
public interface ICanvasScrollView
{
	Size ViewportSize { get; }

	PointD ScrollOffset { get; set; }

	/// <summary>
	/// Ensures scroll extents reflect the current view size before scroll
	/// offsets are adjusted (replaces the upstream main-loop pump).
	/// </summary>
	void UpdateLayout ();

	/// <summary>Move keyboard focus to the canvas view. Returns whether focus was gained.</summary>
	bool GrabFocus ();
}
```

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvasView.cs
public Size ViewportSize =>
    new (
        (int) Math.Max (scroller.ViewportWidth > 0 ? scroller.ViewportWidth : scroller.ActualWidth, 0),
        (int) Math.Max (scroller.ViewportHeight > 0 ? scroller.ViewportHeight : scroller.ActualHeight, 0));

public PointD ScrollOffset {
    get => new (scroller.HorizontalOffset, scroller.VerticalOffset);
    set => scroller.ChangeView (value.X, value.Y, null, disableAnimation: true);
}

public new void UpdateLayout ()
{
    Canvas.UpdateLayout ();
    scroller.UpdateLayout ();
}
```

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Engine/Classes/DocumentWorkspace.cs
private void ZoomToScaleAroundViewPoint (double newScale, PointD center_point)
{
    PointD offset = CanvasWindow?.ScrollOffset ?? new PointD (0, 0);

    double scroll_offset_x = center_point.X - offset.X;
    double scroll_offset_y = center_point.Y - offset.Y;

    PointD canvas_point = ViewPointToCanvas (center_point);

    Scale = Math.Min (newScale, 36.0);

    // Make sure the scroll extents match the new view size before
    // recentering. (Upstream pumped the GTK main loop here.)
    CanvasWindow?.UpdateLayout ();

    // Scroll so that the canvas position under 'center_point' is still the same after zooming.
    PointD new_center_point = CanvasPointToView (canvas_point);
    if (CanvasWindow is { } view) {
        view.ScrollOffset = new PointD (
            new_center_point.X - scroll_offset_x,
            new_center_point.Y - scroll_offset_y);
    }
}
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.Controls/PintaCanvasView.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Services/ICanvasView.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Classes/DocumentWorkspace.cs`

**Sharp edges.**
- The layout pump on the interface exists purely as an ordering hook: the scroll
  extents must reflect the new element size before a new offset is set, or the
  offset gets clamped against stale extents.
- Viewport width can be zero before the first layout pass, hence the fallback to
  the actual width.
- The host's layout method is declared `new` because the base class already has
  one; the interface implementation shadows it deliberately.
- The scroll viewer's own zoom is disabled: all zoom is the model's.

### Draw in physical pixels on a canvas that works in logical units

**When you want this.** You draw with an `SKCanvasElement`, whose canvas is already
scaled to the element's own coordinates, and part of the drawing counts pixels instead:
a renderer that hands back a frame of an exact size, a drawing session that composes a
bitmap, a shader that thinks in pixels.

**The MVVM shape.** A few lines in the element, and entirely a view concern. The
element works out the size in pixels, scales the canvas back, and hands both on; the
view model or its painter never learns that the display is scaled.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/SceneCanvas.cs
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
```

A control written in logical units needs none of this. It draws at the size it is
handed:

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/Widgets/HistogramWidget.cs
//The canvas is already scaled to the element's logical space.
protected override void RenderOverride (SKCanvas canvas, Windows.Foundation.Size area)
{
    if (area.Width <= 0 || area.Height <= 0)
        return;

    SKRect rect = SKRect.Create (0, 0, (float) area.Width, (float) area.Height);
    // ... draw in logical units from here on
}
```

**Where to look.**
`PolyHavenBrowser_viewer_only/src/PolyHavenBrowser.Core/Display/SceneCanvas.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Controls/Widgets/HistogramWidget.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Controls/Widgets/ColorGradientWidget.cs`

**Also shown by.**
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/Images/ImagePainterCanvas.cs`,
`PainDiagram/Shared/Drawing/DrawingCanvas.cs`,
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/SkiaGpuCanvas.cs` and
`WebcamPainter/src/libs/WebcamPainter.Painting/PaintCanvas.cs`

**Sharp edges.**
- Skipping the step is not an error, only soft: a bitmap made at the logical size is
  magnified by the display scale the canvas carries.
- Pointer positions arrive in logical units, so an element that draws in pixels has to
  publish its scale for whoever turns a position into a pixel - here `PixelScale`.
- Scale back by the same factor the size was multiplied by, and restore the canvas
  afterwards if anything else is drawn on it.
- Guard the size against zero; an element can be painted before it has any area.

### Turn raw pixel surfaces into XAML image sources

**When you want this.** You have raw premultiplied pixels - from a decoder, a
renderer, a thumbnail - and need them in an `Image` element.

**The MVVM shape.** A static factory returning an image source, caching by key in
a bounded, thread-safe cache. Returning null for an unknown key lets callers fall
back to a text label rather than showing an empty square.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/IconImageSource.cs
	/// <summary>
	/// Every command, tool and pad button asks for an icon at one of a handful
	/// of sizes, so the working set is small and fixed; the bound is here so a
	/// caller that asks for arbitrary sizes cannot grow the cache forever.
	/// </summary>
	private const int CacheCapacity = 512;

	private static readonly BoundedCache<(string, int), ImageSource> cache = new (CacheCapacity);
	// ...
	public static ImageSource? Create (string iconName, int size)
{
	if (cache.TryGetValue ((iconName, size), out ImageSource? cached))
		return cached;

	// An unknown name must come back null so callers can fall back to a
	// label rather than rendering a blank square.
	if (!PintaCore.Resources.HasIcon (iconName))
		return null;

	ImageSurface surface = PintaCore.Resources.GetIcon (iconName, size);
	byte[] pixels = surface.GetData ().ToArray ();

	WriteableBitmap bitmap = new (surface.Width, surface.Height);
	pixels.CopyTo (bitmap.PixelBuffer);
	bitmap.Invalidate ();

	cache.Set ((iconName, size), bitmap);
	return bitmap;
}
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.Controls/IconImageSource.cs` and
`BoundedCache.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Controls/Pads/LayerRowFactory.cs`

**Sharp edges.**
- Copying into the bitmap's pixel buffer and then invalidating is the platform's
  raw-buffer idiom; the file's header comment says it exists to avoid a per-icon
  stream wrapper.
- The pixel layout must already be premultiplied in the order the bitmap expects;
  there is no conversion step here.
- The same idiom serves live thumbnails, letterboxed rather than stretched so a
  tall or wide source keeps its shape.
- The cache behind the factory is bounded and holds a lock of its own: icons are
  asked for from several builds that can overlap, and a plain dictionary shared
  between them is both a race and an unbounded one. A capacity that evicts the
  least recently used entry keeps a caller that asks for arbitrary sizes from
  growing it forever.

### Honor EXIF orientation when decoding with Skia codecs

**When you want this.** You decode photographs and want them upright, the way
every other image viewer shows them.

**The MVVM shape.** Decoding is a service concern. The importer reads the encoded
origin from the codec, swaps the output dimensions when the origin is transposed,
and draws through the matching matrix.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.FileFormats/SkiaCodecFormat.cs
SKEncodedOrigin origin = codec.EncodedOrigin;
// ...
// EXIF origins 5-8 are transposed: the upright image swaps width/height.
bool swapsDimensions = origin is
	SKEncodedOrigin.LeftTop or
	SKEncodedOrigin.RightTop or
	SKEncodedOrigin.RightBottom or
	SKEncodedOrigin.LeftBottom;

Size imageSize =
	swapsDimensions
	? new (decoded.Height, decoded.Width)
	: new (decoded.Width, decoded.Height);
// ...
using (SKCanvas canvas = new (layer.Surface.Bitmap)) {
	canvas.SetMatrix (GetOriginMatrix (origin, imageSize.Width, imageSize.Height));
	canvas.DrawBitmap (decoded, 0, 0, SKSamplingOptions.Default, paint: null);
}

layer.Surface.MarkDirty ();

return newDocument;
}

/// <summary>
/// Returns the transform that maps decoded (encoded-orientation) pixels to
/// the upright image, mirroring Skia's SkEncodedOriginToMatrix. The width
/// and height are the dimensions of the upright output image.
/// </summary>
private static SKMatrix GetOriginMatrix (SKEncodedOrigin origin, int w, int h)
	=> origin switch {
		SKEncodedOrigin.TopRight => new (-1, 0, w, 0, 1, 0, 0, 0, 1),
		SKEncodedOrigin.BottomRight => new (-1, 0, w, 0, -1, h, 0, 0, 1),
		SKEncodedOrigin.BottomLeft => new (1, 0, 0, 0, -1, h, 0, 0, 1),
		SKEncodedOrigin.LeftTop => new (0, 1, 0, 1, 0, 0, 0, 0, 1),
		SKEncodedOrigin.RightTop => new (0, -1, w, 1, 0, 0, 0, 0, 1),
		SKEncodedOrigin.RightBottom => new (0, -1, w, -1, 0, h, 0, 0, 1),
		SKEncodedOrigin.LeftBottom => new (0, 1, 0, -1, 0, h, 0, 0, 1),
		_ => SKMatrix.Identity, // TopLeft (default)
	};
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.FileFormats/SkiaCodecFormat.cs`
`Pinta.Brix/tests/libs/Pinta.Brix.FileFormats.Tests/SkiaCodecFormatTests.cs`

**Sharp edges.**
- Four of the eight origins transpose the image, so the destination surface has to
  be allocated with swapped dimensions before drawing.
- The matrix arguments are the upright output dimensions, not the decoded ones.
- Decoding directly into the target color and alpha types avoids a format
  conversion after the fact.

### Combine selection polygons with the CodeBrix PolygonTools library

**When you want this.** Boolean geometry - union, difference, intersection,
exclusion - on user-drawn regions.

**The MVVM shape.** The document's selection object owns a clipper instance and
exposes combine operations; the tools call those. No UI type is involved and the
whole thing is unit-tested headless.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Engine/Classes/DocumentSelection.cs
using CodeBrix.PolygonTools;
using CodeBrix.PolygonTools.Enumerations;
using CodeBrix.PolygonTools.Models;
// ...
public PolyClip SelectionClipper { get; } = new ();
// ...
SelectionClipper.AddPath (documentPolygon, PolyType.ptSubject, true);
SelectionClipper.AddPaths (SelectionPolygons, PolyType.ptClip, true);
SelectionClipper.Execute (ClipType.ctDifference, resultingPolygons);

SelectionClipper.Clear ();
```

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Engine/Classes/SelectionModeHandler.cs
//Specify the Clipper Subject (the previous Polygons) and the Clipper Clip (the new Polygons).
//Note: for Union, ignore the Clipper Library instructions - the new polygon(s) should be Clips, not Subjects!
doc.Selection.SelectionClipper.AddPaths (doc.Selection.SelectionPolygons, PolyType.ptSubject, true);
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Classes/DocumentSelection.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Classes/SelectionModeHandler.cs`
`Pinta.Brix/tests/libs/Pinta.Brix.Engine.Tests/SelectionModeHandlerTests.cs`

**Sharp edges.**
- The subject and clip assignment for a union is the opposite of what the
  library's own documentation suggests; the code comment says so and the tests pin
  it.
- Clear after every execute, or the next operation inherits the previous paths.
- Coordinates are integer paths, so the engine converts its own point type in both
  directions around every call.

### Give a headless library a drawing facade over Skia

**When you want this.** A large body of drawing code, ported or original, that you
want to keep independent of any one graphics API, or that expects an
immediate-mode vector API.

**The MVVM shape.** A small drawing namespace in the model library - context,
surface, path, pattern, matrix, region. Everything above draws through it; only
the facade knows Skia.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Engine/Drawing/ImageSurface.cs
// Pinta.Brix drawing-layer bitmap surface: a premultiplied-BGRA32 pixel
// buffer with span access, mirroring the surface API the upstream Pinta code
// used. Backed by an SKBitmap so drawing Contexts and Skia interop share
// the same pixel memory with no copies.
// ...
public ImageSurface (Format format, int width, int height)
{
	if (width < 0 || height < 0)
		throw new ArgumentOutOfRangeException (nameof (width), "Surface dimensions must be non-negative");

	Format = format;

	// The engine always draws in premultiplied BGRA32; an A8 surface is
	// stored in the same layout for simplicity (alpha in every channel).
	bitmap = new SKBitmap (new SKImageInfo (
		Math.Max (width, 1),
		Math.Max (height, 1),
		SKColorType.Bgra8888,
		SKAlphaType.Premul));
	bitmap.Erase (SKColors.Transparent);

	Width = width;
	Height = height;
}
```

```csharp
// From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Engine/Drawing/Context.cs
// Fidelity notes:
// - Path coordinates are transformed by the current matrix at verb time and
//   stored in device space, matching the original API's semantics.
// - Arcs are flattened to cubic splines in user space before transforming,
//   so they remain correct under any current matrix.
// - Stroke width and dashes are scaled by the current matrix's mean scale
//   factor; non-uniform-scale stroking (elliptical pens) is approximated.
```

**Where to look.**
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Drawing/ImageSurface.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Drawing/Context.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/Drawing/Path.cs`

**Sharp edges.**
- Sharing the bitmap's pixel memory means every path that writes pixels directly
  must mark the bitmap dirty afterwards, and every path that reads after drawing
  must flush first.
- A zero-size surface is coerced to one pixel internally while the reported size
  stays as requested, so callers do not have to special-case empty documents.
- Immediate-mode semantics differ from a retained scene graph in ways worth
  documenting in the file itself: device-space path storage, arc flattening, and
  the scale factor used for stroke widths.

### Play a Lottie animation on a Skia head and on native WinUI

**When you want this.** A small looping vector animation, for example on a button,
that looks the same on the Skia heads and in a native WinUI 3 application.

**The MVVM shape.** Pure view concern. The animated player wraps a Lottie source
inside whatever container you want; if the animation sits on a button, the
button's `Command` still binds to the view model.

**Code.**

```xml
<!-- From CodeBrix.Samples/JustBetweenUs/CodeBrixPlatform/JustBetweenUs.UI/Views/MainPage.xaml -->
xmlns:lottie="clr-namespace:CommunityToolkit.WinUI.Lottie;assembly=CodeBrix.Platform.UI.Lottie"
...
<Button Grid.Row="4" Grid.Column="1" Width="80" Height="50"
        VerticalAlignment="Center" HorizontalAlignment="Left"
        a:AutomationProperties.Name="Operating system information" Command="{d:Binding ShowOsInfoCommand}">
    <StackPanel Orientation="Horizontal">
        <AnimatedVisualPlayer AutoPlay="True"
                              HorizontalAlignment="Center"
                              VerticalAlignment="Center"
                              Height="40" Width="50">
            <!--NOTE: Visual Studio doesn't recognize 'embedded:' and the path below, but they are correct and will work fine-->
            <lottie:LottieVisualSource UriSource="embedded://JustBetweenUs.Core/JustBetweenUs.Assets.star_icon.json" />
        </AnimatedVisualPlayer>
    </StackPanel>
</Button>
```

```xml
<!-- From CodeBrix.Samples/JustBetweenUs/JustBetweenUs.WinUI/Views/MainPage.xaml -->
xmlns:lottie="using:CodeBrix.Platform.WinUI.Lottie"
...
<lottie:AnimatedVisualPlayer AutoPlay="True"
                             HorizontalAlignment="Center"
                             VerticalAlignment="Center"
                             Height="40" Width="50">
    <lottie:LottieVisualSource UriSource="ms-appx:///Assets/star_icon.json" />
</lottie:AnimatedVisualPlayer>
```

**Where to look.**
`JustBetweenUs/CodeBrixPlatform/JustBetweenUs.UI/Views/MainPage.xaml`
`JustBetweenUs/JustBetweenUs.WinUI/Views/MainPage.xaml`
`JustBetweenUs/Shared/Assets/star_icon.json`

**Sharp edges.**
- On the Skia heads the player comes from the default XML namespace and only the
  source needs a prefix; on native WinUI 3 both are prefixed, and the namespace
  declarations differ in form as well.
- The same animation file is loaded by the custom embedded-resource URI on the
  Skia heads and by a packaged content URI on WinUI, because the WinUI project
  ships it as content.
- The Lottie player on the Skia heads needs the Lottie add-in and nothing else. It is
  referenced once, from the library that carries the application's packages.

### Decimate incoming samples to a fixed point budget so redraw cost stays flat

**When you want this.** A live source produces more points per second than any
chart can usefully draw, and redraw cost must not grow with the sample rate or
with how long the application has been running.

**The MVVM shape.** Not a view-model concern, and deliberately not a rendering
concern either. The class that owns the plot model carries two numbers - how
many points a channel may keep, and how many seconds of history the window shows
- and decimates on the way in, so the stored history is already at budget.

**Code.**

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/PicoScope.Brix.Core/Charting/ScopePlot.cs
/// <summary>
/// The most points to keep per channel. Incoming data is decimated to fit.
/// </summary>
public int MaxPointsPerChannel { get; set; } = 2000;

/// <summary>
/// How many seconds of history a live stream keeps on screen.
/// </summary>
public double StreamWindowSeconds { get; set; } = 2.0;
```

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/PicoScope.Brix.Core/Charting/ScopePlot.cs
//Decimate on the way in. A stream at 1 microsecond per sample
//  delivers a million points a second; the chart wants a couple of
//  thousand on screen in total.
//
//  samples per second        = 1 / intervalSeconds
//  points the window affords = MaxPointsPerChannel / StreamWindowSeconds
//  step                      = the ratio of the two
int step = 1;
if (intervalSeconds > 0 && MaxPointsPerChannel > 0)
{
    double stride = StreamWindowSeconds / (intervalSeconds * MaxPointsPerChannel);
    step = Math.Max(1, (int)Math.Ceiling(stride));
}

for (int i = 0; i < samples.Count; i += step)
{
    if (samples.IsLostData(i)) { continue; }
    double t = _streamElapsedSeconds + (i * intervalSeconds);
    queue.Enqueue(new DataPoint(t, samples.VoltsAt(i)));
}

//Drop anything that has scrolled off the left edge.
double cutoff = _streamElapsedSeconds + (samples.Count * intervalSeconds) - StreamWindowSeconds;
while (queue.Count > 0 && queue.Peek().X < cutoff) { queue.Dequeue(); }
while (queue.Count > MaxPointsPerChannel) { queue.Dequeue(); }

series.Points.Clear();
series.Points.AddRange(queue);
```

A one-shot capture needs the same budget but no window, so the step is simply
the ratio of what arrived to what may be kept:

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/PicoScope.Brix.Core/Charting/ScopePlot.cs
int step = Math.Max(1, samples.Count / MaxPointsPerChannel);
for (int i = 0; i < samples.Count; i += step)
{
    if (samples.IsLostData(i)) { continue; }
    queue.Enqueue(new DataPoint(block.TimeSecondsAt(i), samples.VoltsAt(i)));
}
```

**Where to look.**
`PicoScope.Brix/src/PicoScope.Brix.Core/Charting/ScopePlot.cs`
`PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData/Model/CaptureBlock.cs` (the
sample-to-volts and lost-data helpers the loop calls)

**Sharp edges.**
- Derive the step from the source's own sample interval and the window length,
  not from the size of the batch that happened to arrive. A device that delivers
  one big batch and a device that delivers many small ones must produce the same
  picture.
- Round the step up and floor it at one. A step of zero is an endless loop, and
  rounding down quietly overspends the budget.
- Trim twice: by time, so points that scrolled off the left edge go, and by
  count, as a hard ceiling for the case where the two numbers disagree.
- Skip the source's no-data sentinel before converting to a value. It is a
  distinct number from negative full scale precisely so a gap can be recognized,
  and converting it draws a full-scale spike that looks like real data.
- Decimating on the way in is what keeps the cost flat: the kept history is
  already at budget, so a redraw costs the same at the fastest sample rate as at
  the slowest.

### Tell the view model what its canvas is drawn on after the first paint

**When you want this.** Part of your application needs a graphics device - a shader, a
color grade, anything the raster backend cannot do - but the application still has to
run on a machine or a head whose window is drawn on the processor, and the view model
has to know which of the two it ended up with so it can say so and gray out what is not
available. An `SKCanvasElement` is one canvas for both cases: it is on the GPU whenever
its window is. What it does not do is say so in advance.

**The MVVM shape.** The canvas is a small `SKCanvasElement` subclass that hands its page
the window's graphics context at every paint, or null. The page turns that into a yes or
no, remembers the last answer and makes one call to the view model when the answer is new.
From then on the view model reasons about "on the GPU or not" and never touches the
control. The call is queued, because a paint is the framework recording the window, and
nothing bound may change in the middle of it.

**Code.**

```xml
<!-- From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml -->
<!-- One canvas: it is on the graphics device whenever the window is, and on the processor when it is not -->
<Border Grid.Column="0" Background="Black" BorderBrush="{StaticResource HairlineBrush}"
        BorderThickness="1" CornerRadius="4">
    <Grid x:Name="VideoHost" a:AutomationProperties.AutomationId="VideoHost" Background="Black">
        <video:VideoCanvas x:Name="VideoSurface" Paint="OnVideoSurfacePaint"
                           GraphicsContextGoingAway="OnVideoSurfaceContextGoingAway"
                           SizeChanged="OnVideoSurfaceSizeChanged" />
    </Grid>
</Border>
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs
//Null until the first paint, which is what finds out
private bool? isDrawnOnGpu;
// ...
private void OnVideoSurfacePaint(SKCanvas canvas, Size area, SKGraphiteContext context)
{
    //The context is there for the length of this call, and it is a different one, or none, after the
    //  graphics device was lost - so the presenter is told on every paint, before anything is drawn.
    ViewModel?.SetGraphicsContext(context);
    SettleVideoSurface(context != null);
    // ...
}
// ...
private void SettleVideoSurface(bool isOnGpu)
{
    if (isDrawnOnGpu == isOnGpu) { return; }

    isDrawnOnGpu = isOnGpu;

    //The window is being painted right now, so what is bound to the view model may only change afterwards.
    DispatcherQueue?.TryEnqueue(() => ViewModel?.OnVideoSurfaceReady(isOnGpu));
}
```

The view model stores the answer and rebuilds its status line. The line keeps two
questions apart: what composes the pictures, which a person can choose, and what the
canvas is drawn on, which nobody can.

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs
public void OnVideoSurfaceReady(bool gpuCanvasAvailable)
{
    IsGpuCanvasAvailable = gpuCanvasAvailable;
    isVideoSurfaceReady = true;

    UpdateUiState();
    // ...
}
// ...
private void UpdateUiState()
{
    if (controller == null) { return; }

    VideoRenderBackendOption backend = controller.ActiveRenderPath;
    VideoTransportState transport = controller.TransportState;
    var onGpu = backend == VideoRenderBackendOption.Gpu;
    var canvas = IsGpuCanvasAvailable ? "GPU-Skia canvas" : "CPU canvas";

    //What the canvas is drawn on is not known until the page reports it, so the line says so until then
    //  rather than naming a canvas that may not be the one.
    RenderPathText = isVideoSurfaceReady
        ? $"Render path: {(onGpu ? "GPU" : "CPU")}{(controller.IsComposingOffThread ? " (off the UI thread)" : string.Empty)} · effects "
            + $"{(controller.EffectsActive ? "applied" : "off")} · {canvas}"
        : SettlingRenderPathText;

    IsLutPanelEnabled = LutPanelPolicy.IsEditable(backend, transport);
    LutPanelNote = LutPanelPolicy.GetNote(backend, transport);
    // ...
}
```

**Where to look.**
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs` and
`Views/MainPage.xaml`
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/Video/VideoCanvas.cs`
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs`

**Sharp edges.**
- Do not guess with a delay after `Loaded`. The first paint is the first moment the answer
  exists, and it is the paint that brings it.
- The field that remembers the answer is a `bool?`, null until the first paint, so the first
  answer is reported even when it is "the processor".
- The answer can change. A window whose graphics device was lost may go on with the software
  renderer, so ask at every paint and report only what is new.
- Until the first report the status line says it is settling. Naming a canvas that may not
  be the one is worse than saying nothing yet.
- Work that needs the answer starts from the report: this application's scripted run begins
  there, not in the loaded handler. In a window that is never painted it does not begin.
- The page reaches the view model by its concrete type here, while the canvas invalidate and
  the save-path picker are assigned through their own interfaces. A one-method bridge
  interface for this call too, the way the game-canvas recipes do it, would keep the page
  from naming the view model's type at all.
- A canvas class that reports only the disappointing case, through an event, is the shorter
  form; see
  [Animate Skia drawing on the GPU with an SKCanvasElement subclass](#animate-skia-drawing-on-the-gpu-with-an-skcanvaselement-subclass).

### Hand a video presenter the window's graphics context on every paint

**When you want this.** A library of yours - a presenter, a renderer, an effect
chain - composes pictures of its own on the graphics device the window is drawn with, so it
needs that window's `SKGraphiteContext`. An `SKCanvasElement` can read it from its
`GraphiteContext` property, but only its own class can, and only inside `RenderOverride`.

**The MVVM shape.** An `SKCanvasElement` subclass with no drawing of its own raises one
event with the canvas, the size to fill and the context. The page's handler passes the
context straight through to the view model, which forwards it to the library and keeps no
graphics state of its own. The library treats the call as idempotent, so a paint handler may
make it on every single frame without thinking about it; the same handler then draws, so
supplying the context and using it are one beat.

**Code.**

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/Video/VideoCanvas.cs
public sealed partial class VideoCanvas : SKCanvasElement
{
    /// <summary>
    /// Raised on the user-interface thread while the window is being painted, with the canvas, the size to
    /// fill in device-independent pixels, and the window's graphics context - null when the window is drawn
    /// on the processor.
    /// </summary>
    /// <remarks>
    /// The framework owns the context: never dispose it. It is a different object, or null, after a lost
    /// graphics device, so compare it on every paint. Nothing bound may change inside a handler, because the
    /// framework is in the middle of recording the window; queue such work instead.
    /// </remarks>
    public event Action<SKCanvas, Size, SKGraphiteContext> Paint;
    // ...
    /// <inheritdoc />
    protected override void RenderOverride(SKCanvas canvas, Size area) => Paint?.Invoke(canvas, area, GraphiteContext);
    // ...
}
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs
private void OnVideoSurfacePaint(SKCanvas canvas, Size area, SKGraphiteContext context)
{
    //The context is there for the length of this call, and it is a different one, or none, after the
    //  graphics device was lost - so the presenter is told on every paint, before anything is drawn.
    ViewModel?.SetGraphicsContext(context);
    SettleVideoSurface(context != null);

    //No Clear: this is the window's own canvas, and the black behind the picture is VideoHost's background.
    ViewModel?.DrawVideo(canvas, new SKRect(0f, 0f, (float)area.Width, (float)area.Height));
}
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs
/// <summary>Hands the player the graphics context the host's window is drawn with.</summary>
/// <param name="context">The context, or null when the window is drawn on the processor.</param>
/// <remarks>Called on every paint, before <see cref="DrawVideo" />: the window's context can change.</remarks>
public void SetGraphicsContext(SKGraphiteContext context) => controller?.SetGraphicsContext(context);
// ...
/// <summary>Draws the video into the canvas the host's paint handler supplied.</summary>
/// <param name="canvas">The canvas to draw into.</param>
/// <param name="bounds">The rectangle the video should occupy.</param>
public void DrawVideo(SKCanvas canvas, SKRect bounds)
{
    controller?.Draw(canvas, bounds);
    // ...
}
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs
/// <summary>Supplies, or withdraws, the host's graphics context.</summary>
/// <param name="context">The host's context, or null to go back to the processor path.</param>
/// <remarks>
/// <para>
/// The presenter does not own the context and never disposes it; the host that created it must outlive
/// this controller, or withdraw the context first. Calling this with the context it already has costs
/// nothing, so a paint handler may call it on every frame - and in a CodeBrix.Platform application it has
/// to, because the window's context is a different one, or none, after its graphics device was lost.
/// </para>
/// <para>
/// The presenter composes on a recorder of its own that it makes from this context, before
/// <see cref="Draw" /> puts the picture on the host's canvas. Once a context is supplied, that canvas has
/// to belong to it, whichever render path is chosen.
/// </para>
/// <para>
/// With <see cref="VideoRenderPathOption.GpuOffThread" /> comparing at the next paint is too late: a host has
/// to call <see cref="ReleaseGraphicsContext" /> before the device goes.
/// </para>
/// </remarks>
public void SetGraphicsContext(SKGraphiteContext context)
{
    if (isDisposed || ReferenceEquals(graphicsContext, context)) { return; }

    graphicsContext = context;
    presenter.UseGpu(context);
    ResolveRenderPath();
}
```

Note which way ownership runs: the framework created the context and the framework disposes
it, so the library's documentation says plainly that it neither owns nor releases it.

**Where to look.**
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/Video/VideoCanvas.cs`
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs`
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs` and
`src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs`

**Sharp edges.**
- Caching the context at startup and handing it over later is the trap. `GraphiteContext` is
  null outside `RenderOverride`, and after a lost graphics device the window has another
  context, or none; nothing made with the old one can be drawn any more.
- Guard the setter on reference equality, or a per-frame call rebuilds the render
  path sixty times a second.
- Passing null is a real instruction, not a no-op: it is how the paint says that this window
  is drawn on the processor and the drawing should fall back.
- Hand the context over before anything is drawn in that paint. Once the library has a
  context, the canvas it draws on has to belong to it.
- Do not clear the canvas. It is the window's own, and what lies behind the element is
  already on it; the black behind the picture is the parent's background.
- The size arrives in layout units and the canvas is already set up for them, so the
  rectangle to fill is simply the element's size.
- The presenter records on a recorder of its own, made from this context. The recorder the
  window is drawn with is the framework's to snap, never the application's.
- Whatever the drop-down asks for, what is actually running is a separate
  question; expose the running answer as its own property and report that in the
  status line rather than the request.
- Comparing at the next paint is enough only while the context is used inside the paint. If
  the library works on it from a thread of its own, it also needs
  [Let go of the graphics context before its device goes away](#let-go-of-the-graphics-context-before-its-device-goes-away).

### Let go of the graphics context before its device goes away

**When you want this.** Something of yours uses the window's graphics context on a thread
of its own - a presenter that composes its pictures off the UI thread, say. When the
graphics device is lost, and when the application ends, the framework disposes the context
and gives up the device, and a thread that is still at work on either then can end the
process. Comparing contexts at the next paint is too late for that.

**The MVVM shape.** `SKCanvasElement` calls `OnGraphiteContextGoingAway` before the device
goes. The canvas subclass overrides it and raises an event; the page and the view model pass
the context down in one line each; the library class stops what uses it and returns only when
it has stopped. The page's `Unloaded` handler is the other half, because an element that has
left its window hears nothing any more.

**Code.**

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/Video/VideoCanvas.cs
/// <summary>
/// Raised on the user-interface thread, between two frames, before the graphics device behind a context
/// goes away: after it was lost, and when the application ends.
/// </summary>
/// <remarks>
/// When the handler returns, the framework disposes the context, so whatever uses it on another thread has to
/// have STOPPED by then. The window may have been painted with a new device already: compare the context
/// with the one in use. Nothing is raised once the element is unloaded, so let go there too.
/// </remarks>
public event Action<SKGraphiteContext> GraphicsContextGoingAway;
// ...
/// <inheritdoc />
protected override void OnGraphiteContextGoingAway(SKGraphiteContext context) => GraphicsContextGoingAway?.Invoke(context);
```

```xml
<!-- From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml -->
<video:VideoCanvas x:Name="VideoSurface" Paint="OnVideoSurfacePaint"
                   GraphicsContextGoingAway="OnVideoSurfaceContextGoingAway"
                   SizeChanged="OnVideoSurfaceSizeChanged" />
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs
//The canvas hears nothing about its graphics device once it is unloaded, so the player lets go here:
//  this returns when its own thread is done with the device
Unloaded += (_, _) => ViewModel?.Shutdown();
// ...
//The player may be composing on a thread of its own; this returns when that thread is done with the device.
private void OnVideoSurfaceContextGoingAway(SKGraphiteContext context) => ViewModel?.ReleaseGraphicsContext(context);
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs
/// <summary>Takes a graphics context from the player before the host's window gives it up.</summary>
/// <param name="context">The context that is going away; ignored when it is not the one in use.</param>
/// <remarks>Returns when nothing uses the context any more. The next paint hands over what comes after it.</remarks>
public void ReleaseGraphicsContext(SKGraphiteContext context) => controller?.ReleaseGraphicsContext(context);
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs
/// <summary>Lets go of a graphics context that is about to go away, if it is the one in use.</summary>
/// <param name="context">The context the host is about to give up.</param>
/// <returns>True when it was the one in use; false when there was nothing to let go of.</returns>
/// <remarks>
/// <para>
/// The presenter may be composing on a thread of its own, and a device that goes away under that thread can
/// end the process. This returns when the thread is done with it. Disposing this player does the same.
/// </para>
/// <para>
/// The render path is not settled here, on purpose: the window may have another device already, and the next
/// paint knows. Until then nothing is announced and nothing is reported as failed. The frame on screen is
/// kept, so a paused picture is built again on whatever comes next.
/// </para>
/// </remarks>
public bool ReleaseGraphicsContext(SKGraphiteContext context)
{
    if (isDisposed || context == null || !ReferenceEquals(graphicsContext, context)) { return false; }

    graphicsContext = null;
    presenter.UseGpu(null);
    return true;
}
```

A window can be painted with its new device before the old one is announced, which is why the
method compares first. A test pins that down with context objects that have no device behind
them, since all it depends on is which context is which:

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/VideoPlaybackControllerTests.cs
public void ReleaseGraphicsContext_leaves_a_context_that_came_after_the_one_going_away()
{
    //Arrange - the window was painted with its new device before the old one was announced
    using VideoPlaybackController controller = new VideoPlaybackController(playAudio: false);
    SKGraphiteContext old = NewContextWithoutADevice();
    SKGraphiteContext current = NewContextWithoutADevice();
    controller.SetGraphicsContext(old);
    controller.SetGraphicsContext(current);

    //Act
    var released = controller.ReleaseGraphicsContext(old);
    var nothing = controller.ReleaseGraphicsContext(null);

    //Assert
    released.Should().BeFalse();
    nothing.Should().BeFalse();
    controller.Presenter.GraphicsContext.Should().BeSameAs(current);
}
```

**Where to look.**
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/Video/VideoCanvas.cs`
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs`
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs`
(`ReleaseGraphicsContext` and `Dispose`)
`SimpleCbxVideoPlayer/tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/VideoPlaybackControllerTests.cs`

**Sharp edges.**
- An element that uses the context only inside `RenderOverride` needs none of this: it finds
  the different context at its next paint. See
  [Hand a video presenter the window's graphics context on every paint](#hand-a-video-presenter-the-windows-graphics-context-on-every-paint).
- Wait until your thread has stopped. When the override returns, the framework goes on and
  disposes the context, so asking the thread to stop is not enough.
- The call arrives on the UI thread. A worker that is itself waiting for the UI thread never
  finishes while this waits for it, so a worker may post to that thread but never wait on it.
- Let go of the context in use and no other, and expect to hear about the same one twice.
- Do not settle anything here. The next paint knows whether there is another device; a path
  that insists on the GPU would otherwise report a failure a moment before its new device
  arrives.
- Do not dispose the context. The framework does, directly afterwards.
- Dispose the library class from `Unloaded` as well, and have its `Dispose` wait for the same
  thread.
- A window drawn on the processor has no device to lose, so a test that draws in software
  never sees the notice. Test the library's half directly, as above.

### Rebuild an expensive effect chain only when its signature changes

**When you want this.** A renderer's effect chain is expensive to build - it walks
a lookup grid, compiles something, allocates buffers - and the state that feeds it
comes from a panel a person is fiddling with. You want the chain rebuilt when the
selection really moved and not when a repaint, a re-entry or an unchanged
re-application asks for it.

**The MVVM shape.** A small class in the library owns the applied chain and
decides whether a new one differs, by reducing it to a signature string: the
files, their order and their strengths. The controller asks that class first and
returns immediately when it says nothing moved. The view model builds a candidate
chain from its bound rows on demand and never caches one, so the panel stays the
single source of truth.

**Code.**

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/Effects/LutChain.cs
/// <remarks>
/// Composing an effect chain walks tens of thousands of grid nodes, so the presenter's Effects collection
/// is rebuilt only when the SELECTION, the ORDER or a PERCENTAGE actually changes - never on every
/// keystroke or every frame. <see cref="TrySet" /> is the gate that decides.
/// </remarks>
public sealed class LutChain
{
    // ...

    /// <summary>Replaces the chain, if the new one differs from the old one.</summary>
    /// <param name="newEntries">The tables to apply, in order; null or empty clears the chain.</param>
    /// <returns>True when the chain changed and the effects have to be rebuilt; false when nothing moved.</returns>
    public bool TrySet(IReadOnlyList<LutChainEntry> newEntries)
    {
        IReadOnlyList<LutChainEntry> replacement = newEntries == null
            ? []
            : newEntries.Where(entry => entry != null).ToList();

        var signature = ComputeSignature(replacement);

        if (string.Equals(signature, Signature, StringComparison.Ordinal)) { return false; }

        entries = replacement;
        Signature = signature;
        ChangeCount++;
        return true;
    }

    /// <summary>Builds the signature of a chain: its files, its order and its percentages.</summary>
    /// <param name="entries">The chain to describe; null counts as empty.</param>
    /// <returns>A string that is equal for two chains exactly when they would render the same picture.</returns>
    public static string ComputeSignature(IReadOnlyList<LutChainEntry> entries)
    {
        if (entries == null || entries.Count == 0) { return string.Empty; }

        return string.Join("|", entries.Where(entry => entry != null).Select(entry => entry.Signature));
    }
}
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs
public bool ApplyLutChain(IReadOnlyList<LutChainEntry> entries)
{
    if (isDisposed || !lutChain.TrySet(entries)) { return false; }

    var effects = LutEffectFactory.Build(lutChain.Entries, out var failures);

    presenter.Effects.Clear();

    foreach (IVideoFrameEffect effect in effects) { presenter.Effects.Add(effect); }

    if (failures.Count > 0) { Report(string.Join("; ", failures)); }

    RaiseRenderPathStatus(null);
    return true;
}
```

The same signature answers a second question for free - whether what the panel
holds has reached the picture yet - so the heading above the panel can say "press
Play to apply" without any extra bookkeeping:

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs
private string BuildLutSummary()
{
    var selected = Luts.Count(lut => lut.IsChecked);
    var applied = controller.LutEntries.Count;
    var pending = !string.Equals(
        LutChain.ComputeSignature(BuildPanelChain()),
        LutChain.ComputeSignature(controller.LutEntries),
        StringComparison.Ordinal);

    if (pending)
    {
        return selected == 0
            ? $"Nothing ticked · press Play to drop the {applied} applied table(s)"
            : $"{selected} ticked · press Play to apply (in list order)";
    }
    // ...
}
```

**Where to look.**
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/Effects/LutChain.cs`
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/Effects/LutChainEntry.cs` and
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs`
`SimpleCbxVideoPlayer/tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/LutChainTests.cs`

**Sharp edges.**
- The signature has to include everything that changes the result and nothing that
  does not: file, order and strength here. Leave the strength out and a slider
  stops working; put a display name in and an unrelated rename rebuilds the world.
- Format the numbers in the signature with an invariant culture, or the same chain
  compares unequal on a machine whose decimal separator is a comma.
- Signature comparison is ordinal on purpose. Culture-aware comparison of paths is
  both slower and occasionally wrong.
- The change counter is there for the tests: it is how a test says "this rebuilt
  once" rather than inspecting the renderer.
- A per-entry strength of zero is deliberately kept in the chain rather than
  filtered out, so the order a person set stays visible; the renderer skips it when
  it composes.

### Deliver a frame capture from inside the paint handler to the command that asked for it

**When you want this.** Something outside the drawing code - a command, a script,
a test - wants the composed picture as it is on screen, effects and all. The
capture has to be taken where the graphics context is certain to be there, which is inside
the paint handler, and the asker is not on that thread and has no way to get onto
it at a moment of its choosing.

**The MVVM shape.** The view model holds the request, not the page: a pending
destination path plus a `TaskCompletionSource` for the result. The asker sets the
request, asks the page to invalidate the canvas and awaits the task with a
deadline. The paint handler already calls the view model's draw method, so the
draw method checks for a pending request and completes it. No capture code goes
into the code-behind at all.

**Code.**

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs
public void DrawVideo(SKCanvas canvas, SKRect bounds)
{
    controller?.Draw(canvas, bounds);

    //A capture belongs here, inside the paint handler, where the window's graphics context is certain to be there.
    CompletePendingSnapshot();
}
// ...
private void CompletePendingSnapshot()
{
    if (pendingSnapshotPath == null || controller == null) { return; }

    var path = pendingSnapshotPath;
    pendingSnapshotPath = null;

    ComposedFrameSnapshot snapshot = null;

    try
    {
        snapshot = controller.SaveComposedFrame(path);
    }
    catch (Exception exception)
    {
        //A capture that fails must not take the paint handler with it; the smoke run reports it.
        SmokeLog($"FAIL capture {exception.GetType().Name}: {exception.Message}");
    }

    pendingSnapshot?.TrySetResult(snapshot);
}
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs
private async Task<ComposedFrameSnapshot> CaptureSmokeSnapshotAsync()
{
    //Pausing and seeking to a fixed position makes the captured picture the SAME picture on every run,
    //  which is what lets one run's snapshot be compared with another's.
    controller.Pause();
    controller.Seek(smoke.SnapshotPosition);
    await Task.Delay(TimeSpan.FromMilliseconds(1200));

    pendingSnapshot = new TaskCompletionSource<ComposedFrameSnapshot>(TaskCreationOptions.RunContinuationsAsynchronously);
    pendingSnapshotPath = smoke.SnapshotPath;
    InvalidateVideoCanvas?.Invoke();

    Task completed = await Task.WhenAny(pendingSnapshot.Task, Task.Delay(TimeSpan.FromSeconds(8)));

    return ReferenceEquals(completed, pendingSnapshot.Task) ? pendingSnapshot.Task.Result : null;
}
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs
/// <remarks>
/// Call this on the thread that draws, while the graphics context is certain to be there - inside the
/// paint handler, in other words. On the graphics path it waits for the device to hand the picture back. What is captured is the COMPOSED picture, with the effect chain and any overlay
/// applied, and it is readable on the processor whichever path composed it.
/// </remarks>
public ComposedFrameSnapshot SaveComposedFrame(string pngFilePath)
{
    if (isDisposed || string.IsNullOrWhiteSpace(pngFilePath)) { return null; }

    using SKImage composed = presenter.CaptureComposedFrame();

    if (composed == null) { return null; }

    using SKData png = composed.Encode(SKEncodedImageFormat.Png, 100);
    // ...
}
```

**Where to look.**
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs`
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs` and
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Playback/ComposedFrameSnapshot.cs`

**Sharp edges.**
- Clear the pending path before taking the capture, not after. A capture that
  throws would otherwise be retried on every repaint forever.
- Wrap the capture: an exception escaping a paint handler is a torn frame at best
  and a dead window at worst.
- Complete the task with the run-continuations-asynchronously option, or the
  awaiting code resumes on the drawing thread inside the paint handler.
- Always race the wait against a deadline. If no repaint arrives - a collapsed
  canvas, a window that is not showing - nothing will ever complete the request.
- The capture is of the composed picture, so it includes the effect chain. Pause
  and seek to a fixed point first if two runs are meant to produce comparable
  pictures.

