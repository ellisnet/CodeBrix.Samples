# PolyHavenBrowser_viewer_only

PolyHavenBrowser_viewer_only is a single-page CodeBrix.Platform application that shows three fixed
sample assets from Poly Haven, one at a time, on one shared Skia canvas: a PBR texture
(wrapped on a lit, orbitable cube over a darkened backdrop of the same texture), an HDRI
environment (an interactive drag-to-look equirectangular panorama), and a glTF 3D model. Three
buttons across the top switch modes and the active one carries the accent style. Beside them a
**Rendering engine** dropdown picks the 3D graphics backend while the application is running (it
lists WebGPU alone for now, see below); it is hidden in HDRI mode, because the panorama picks its own renderer (WebGPU, falling back to
the CPU) and is unaffected by the choice. Dragging orbits the cube or the model and looks around the panorama, the scroll wheel
zooms, an indeterminate progress bar shows while an asset downloads, and a status line under the
canvas reports what is loaded and how to drive it. Each sample is downloaded on demand and cached
per user under `LocalApplicationData/PolyHavenBrowser/cache`, keyed by the curated asset slug, so
after the first run every sample loads with no network.

It is the reference application for **rendering 3D content off screen with a swappable graphics
API and compositing the result onto a Skia canvas in ordinary XAML**: one interface,
`IModelRenderEngine`, with the graphics API behind it. The application renders with **WebGPU**,
through CodeBrix.GraphicsCore, on every head.

> **The OpenGL, Vulkan and Metal engines are disabled for now.** Three more implementations of
> `IModelRenderEngine` are in this repository: OpenGL through Graphics3DGL's off-screen context,
> Vulkan through a self-contained Silk.NET renderer, and Metal through the raw Objective-C runtime.
> Their source files and the tests that only test them are left out of the build in the project
> files (`<Compile Remove=…>`, with the reason beside it), and the packages only they use are
> commented out, while the code around them has moved to CodeBrix.GraphicsCore. What this document
> says about them describes the source as it is in the repository.

Secondarily it is
the reference for the "application that carries extra library assemblies" layout, `src/libs` plus
`tests/libs`. The architecture of the rendering layer has its own in-repo document,
[`src/PolyHavenBrowser.Core/Display/RENDERING-PIPELINE.md`](src/PolyHavenBrowser.Core/Display/RENDERING-PIPELINE.md),
which is the place to start if you intend to copy the pipeline. Its companion in this repository
is [PolyHavenBrowser](../PolyHavenBrowser/README.md), the catalog application that browses the
whole Poly Haven library instead of three curated samples.

## What this sample shows a CodeBrix.Platform developer

- Putting one interface between the application and the graphics API, so a dropdown can change
  the backend at run time while the painter, camera, loaders and XAML above it stay unchanged
  (with one backend in the build, the dropdown has one entry for now):
  [Swap the 3D graphics backend at run time from a dropdown](../BLUEPRINTS-GraphicsAndRendering.md#swap-the-3d-graphics-backend-at-run-time-from-a-dropdown).
- Rendering a GPU scene into an off-screen target and drawing the pixels onto a Skia canvas that
  sits in a normal XAML page (the OpenGL engine this shows is disabled for now):
  [Render an OpenGL scene off screen and composite it onto a Skia canvas](../BLUEPRINTS-GraphicsAndRendering.md#render-an-opengl-scene-off-screen-and-composite-it-onto-a-skia-canvas).
- Letting each backend declare the vertical orientation of its readback so one compositing path
  is correct for all of them:
  [Composite engine pixels onto Skia with the right vertical orientation](../BLUEPRINTS-GraphicsAndRendering.md#composite-engine-pixels-onto-skia-with-the-right-vertical-orientation).
- Adding a Vulkan backend that owns its whole stack and embeds pre-compiled SPIR-V, so no shader
  compiler is a build or run-time prerequisite (disabled for now):
  [Add a self contained Vulkan renderer that needs no shader toolchain](../BLUEPRINTS-GraphicsAndRendering.md#add-a-self-contained-vulkan-renderer-that-needs-no-shader-toolchain).
- Adding a macOS backend by P/Invoking the Objective-C runtime directly, with no managed Apple
  bindings and no package of any kind (disabled for now):
  [Add a direct to Metal renderer with no NuGet package or Apple bindings](../BLUEPRINTS-GraphicsAndRendering.md#add-a-direct-to-metal-renderer-with-no-nuget-package-or-apple-bindings).
- Deciding which heads an optional capability is offered on with a hard-coded, testable policy
  list instead of a driver probe:
  [Gate an optional graphics backend to specific heads with an allow list](../BLUEPRINTS-GraphicsAndRendering.md#gate-an-optional-graphics-backend-to-specific-heads-with-an-allow-list).
- Letting a headless library work out which head is hosting it without referencing any of them:
  [Detect which platform head is running without referencing it](../BLUEPRINTS-AppStructureAndStartup.md#detect-which-platform-head-is-running-without-referencing-it).
- Writing the camera math once, in `System.Numerics`, and feeding the same matrices to GLSL,
  SPIR-V, MSL and WGSL without an extra transpose:
  [Share one camera and one matrix convention across graphics APIs](../BLUEPRINTS-GraphicsAndRendering.md#share-one-camera-and-one-matrix-convention-across-graphics-apis).
- Rendering with WebGPU on every head through CodeBrix.GraphicsCore - the model engine and the
  HDRI panorama alike - into an off-screen target that is read back for the Skia canvas, and coping
  when WebGPU cannot start on the machine: see
  [WebGPU, the backend on every head](#webgpu-the-backend-on-every-head) below.
- Producing an interactive view entirely on the CPU, for a head with no GPU or as a fallback
  path:
  [Paint a CPU ray traced panorama into an SKBitmap](../BLUEPRINTS-GraphicsAndRendering.md#paint-a-cpu-ray-traced-panorama-into-an-skbitmap).
- Turning a flat texture into a lit, orbitable solid so it reads as a material rather than a
  swatch:
  [Build a textured cube mesh from a bitmap for previewing a flat material](../BLUEPRINTS-GraphicsAndRendering.md#build-a-textured-cube-mesh-from-a-bitmap-for-previewing-a-flat-material).
- Previewing glass in a glTF model with a second, depth-write-off pass instead of implementing
  real transmission:
  [Draw translucent surfaces in a second pass with depth writes off](../BLUEPRINTS-GraphicsAndRendering.md#draw-translucent-surfaces-in-a-second-pass-with-depth-writes-off).
- Decoding OpenEXR and Radiance HDR content and tone mapping it into something a canvas can
  show:
  [Decode HDR images and tone map them for display](../BLUEPRINTS-GraphicsAndRendering.md#decode-hdr-images-and-tone-map-them-for-display).
- Decoding downloaded JPEG, PNG and WebP maps into Skia bitmaps or raw RGBA through
  CodeBrix.Imaging:
  [Decode raster images with the CodeBrix Imaging library into a Skia bitmap](../BLUEPRINTS-GraphicsAndRendering.md#decode-raster-images-with-the-codebrix-imaging-library-into-a-skia-bitmap).
- Offering every option in a picker and explaining, with a dialog, why one of them cannot run
  here, then putting the selection back:
  [Alert and revert when the user picks an unsupported option](../BLUEPRINTS-MVVM.md#alert-and-revert-when-the-user-picks-an-unsupported-option).
- Proving a new GPU backend works on a worker thread before it is ever handed to a paint
  callback:
  [Pre warm a rendering backend off the UI thread](../BLUEPRINTS-MVVM.md#pre-warm-a-rendering-backend-off-the-ui-thread).
- Keeping at most one repaint queued and discarding pointer frames that have fallen behind, so
  an expensive canvas stays responsive:
  [Coalesce repaints and drop backlogged pointer frames](../BLUEPRINTS-MVVM.md#coalesce-repaints-and-drop-backlogged-pointer-frames).
- Converting pointer positions from view units into canvas pixels and forwarding them to the
  object being drawn:
  [Forward pointer input from a canvas into a model](../BLUEPRINTS-ViewsAndControls.md#forward-pointer-input-from-a-canvas-into-a-model).
- Giving the view model a way to repaint the canvas without holding a reference to the page or
  to any control:
  [Let the page invalidate a canvas through a bridge interface](../BLUEPRINTS-PlatformServices.md#let-the-page-invalidate-a-canvas-through-a-bridge-interface).
- Handing the view model a `XamlRoot` accessor so it can show a `SimpleDialog` alert and so a
  native context can be created from it later, on the right thread:
  [Give the view model a XamlRoot so its dialogs can show](../BLUEPRINTS-PlatformServices.md#give-the-view-model-a-xamlroot-so-its-dialogs-can-show).
- Awaiting a network call and then decoding or mesh-building inside `Task.Run()` so the UI
  thread never blocks:
  [Do blocking work in a service behind Task Run](../BLUEPRINTS-MVVM.md#do-blocking-work-in-a-service-behind-task-run).
- Handing the result of that background decode back to the UI thread before it reaches a painter,
  a camera or bound state:
  [Set bound properties from a background thread with InvokeOnMainThread](../BLUEPRINTS-MVVM.md#set-bound-properties-from-a-background-thread-with-invokeonmainthread).
- Starting the first sample load from the view model constructor and naming the task, so a page
  or a test can await the first display instead of racing it:
  [Kick off async startup loading from the view model constructor](../BLUEPRINTS-MVVM.md#kick-off-async-startup-loading-from-the-view-model-constructor).
- Driving a progress bar and a status line from bound state while a command downloads an asset:
  [Run a long job from a command with progress cancellation and a busy flag](../BLUEPRINTS-MVVM.md#run-a-long-job-from-a-command-with-progress-cancellation-and-a-busy-flag).
- Writing bound properties with the C# `field` keyword, `SimpleCommand` commands with a
  `CanExecute` lambda, and `[AffectsCommands]` to refresh them:
  [Write bound properties and commands the family way](../BLUEPRINTS-MVVM.md#write-bound-properties-and-commands-the-family-way).
- Showing and hiding the progress bar and the engine dropdown from computed `Visibility`
  properties, one refreshed by `[AffectsProperties]` and one raised by hand:
  [Show and hide panes with computed Visibility properties](../BLUEPRINTS-MVVM.md#show-and-hide-panes-with-computed-visibility-properties).
- Binding a dropdown straight to the members of an enum, with no label list and no converter:
  [Bind a picker to enum values with or without friendly labels](../BLUEPRINTS-MVVM.md#bind-a-picker-to-enum-values-with-or-without-friendly-labels).
- Releasing the painters, rendering engines, commands and page delegate a view model owns, from
  the page that created it:
  [Dispose a view model its commands and its bridge delegates](../BLUEPRINTS-MVVM.md#dispose-a-view-model-its-commands-and-its-bridge-delegates).
- Catching a failed download, decode or engine switch and writing it to the bound status line
  instead of letting it escape:
  [Report a failure as status text instead of throwing](../BLUEPRINTS-MVVM.md#report-a-failure-as-status-text-instead-of-throwing).
- Making a row of buttons behave like a radio group by binding `Style` through an
  `IValueConverter`:
  [Highlight the selected button with a value converter](../BLUEPRINTS-ViewsAndControls.md#highlight-the-selected-button-with-a-value-converter).
- Caching a downloaded asset under `LocalApplicationData` with a marker that records the key, so
  re-curating the sample invalidates it:
  [Cache downloaded assets with a key you can invalidate](../BLUEPRINTS-DocumentsAndData.md#cache-downloaded-assets-with-a-key-you-can-invalidate).
- Downloading a glTF together with the side-car files it references by relative path:
  [Report true byte progress across a multi file download with side car files](../BLUEPRINTS-DocumentsAndData.md#report-true-byte-progress-across-a-multi-file-download-with-side-car-files).
- Building a typed REST client with source-generated JSON, its own exception hierarchy and an
  `AddXxx` registration that configures `HttpClient` correctly:
  [Build a typed REST client with source generated JSON and its own exceptions](../BLUEPRINTS-DocumentsAndData.md#build-a-typed-rest-client-with-source-generated-json-and-its-own-exceptions).
- Registering the application's services in one extension method on `IServiceCollection`:
  [Register library services with one AddXxx extension method](../BLUEPRINTS-AppStructureAndStartup.md#register-library-services-with-one-addxxx-extension-method).
- Supplying the generic host builder that `SimpleServiceResolver` builds the container from:
  [Supply a generic host builder to SimpleServiceResolver](../BLUEPRINTS-AppStructureAndStartup.md#supply-a-generic-host-builder-to-simpleserviceresolver).
- Ordering the `App` constructor: default font, container, `SetIsDesignMode(false)`, then
  `InitializeComponent()`:
  [Bootstrap the application in the App constructor](../BLUEPRINTS-AppStructureAndStartup.md#bootstrap-the-application-in-the-app-constructor).
- Writing the one-screen `Program.Main` each head needs, differing only in its `Use…()` call:
  [Start each head from a Program Main and pick the platform backend](../BLUEPRINTS-AppStructureAndStartup.md#start-each-head-from-a-program-main-and-pick-the-platform-backend).
- Making the bundled Roboto font the application's default text font in code and a `FontFamily`
  resource in XAML:
  [Set a bundled font as the default text font and register script fallbacks](../BLUEPRINTS-AppStructureAndStartup.md#set-a-bundled-font-as-the-default-text-font-and-register-script-fallbacks).
- Laying an application out as a shared UI project, a Core library, thin heads, and reusable
  assemblies under `src/libs` with mirrored tests under `tests/libs`:
  [Organize an application as src libs plus tests libs around a shared UI project](../BLUEPRINTS-ProjectLayoutAndPackaging.md#organize-an-application-as-src-libs-plus-tests-libs-around-a-shared-ui-project).
- Setting `RootNamespace` on the Core library so XAML can reach its types with a namespace that
  differs from the assembly name:
  [Set the Core library root namespace to the application namespace](../BLUEPRINTS-ProjectLayoutAndPackaging.md#set-the-core-library-root-namespace-to-the-application-namespace).
- Referencing Graphics3DGL and letting the `GL` binding arrive transitively, rather than
  referencing the binding package directly (disabled for now, with the OpenGL engine):
  [Code to the higher-level graphics package and let the binding arrive transitively](../BLUEPRINTS-ProjectLayoutAndPackaging.md#code-to-the-higher-level-graphics-package-and-let-the-binding-arrive-transitively).
- Writing one test suite per backend, mirrored test for test, so they all prove the same
  behaviors:
  [Prove every graphics backend with the same mirrored suite](../BLUEPRINTS-Testing.md#prove-every-graphics-backend-with-the-same-mirrored-suite).
- Creating a real GL context with no window system so GPU code can be exercised on a build
  machine (disabled for now, with the OpenGL engine):
  [Test GL code headlessly with a surfaceless EGL context](../BLUEPRINTS-Testing.md#test-gl-code-headlessly-with-a-surfaceless-egl-context).
- Standing in for a renderer or an API client with CodeBrix.TestMocks, using the interfaces the
  production code already has:
  [Mock a rendering or API seam with CodeBrix TestMocks](../BLUEPRINTS-Testing.md#mock-a-rendering-or-api-seam-with-codebrix-testmocks).
- Testing an HTTP client offline against a stub message handler that records requests and 404s
  anything unrouted:
  [Test an HTTP client offline with a stub handler](../BLUEPRINTS-Testing.md#test-an-http-client-offline-with-a-stub-handler).
- Marking the tests that really hit the API with a trait, so that a filter can leave them out,
  and giving them a shared fixture:
  [Make live tests opt in and keep them out of the default run](../BLUEPRINTS-Testing.md#make-live-tests-opt-in-and-keep-them-out-of-the-default-run).
- Generating the binary fixtures the tests need in memory instead of committing them:
  [Build the binary inputs your tests need instead of committing them](../BLUEPRINTS-Testing.md#build-the-binary-inputs-your-tests-need-instead-of-committing-them).

## Building, running and testing

There are two solutions, and both open on Linux, macOS and Windows. Open `PolyHavenBrowser.slnx`;
it needs only the .NET 10 SDK. `PolyHavenBrowser.WithAndroid.slnx` is the solution for the Android
head.

> **The Android projects are disabled for now.** The Android head, `PolyHavenBrowser.Core.Android.csproj`
> and `PolyHavenBrowser.Rendering.Android.csproj` still build on SkiaSharp-based packages, while the
> source they share with the desktop projects has moved to CodeBrix.GraphicsCore. Their files stay in
> the repository and their entries in `PolyHavenBrowser.WithAndroid.slnx` are commented out, to be
> brought back when their packages move. What this document says about Android describes those projects
> as they are when enabled.

| Solution | Contains |
| --- | --- |
| `PolyHavenBrowser.slnx` | The shared UI project, the Core library, all the desktop heads, and, under the solution folders `Libraries/` and `Tests/`, the two side libraries, their test projects and the PlayTests UI suite; needs only the .NET 10 SDK |
| `PolyHavenBrowser.WithAndroid.slnx` | Everything in `PolyHavenBrowser.slnx`, plus (disabled for now) the Android head and the `.Android` twins of `PolyHavenBrowser.Core` and `PolyHavenBrowser.Rendering`; with those it needs the .NET Android workload and the Android SDK |

This is a pure CodeBrix.Platform application: there are no native WinUI 3, WPF or .NET MAUI heads,
so there is no separate Windows-only solution.

| Head project | Platform / windowing |
| --- | --- |
| `src/PolyHavenBrowser.Windows` | Windows |
| `src/PolyHavenBrowser.Linux` | Linux desktop, in an X11 or a Wayland session |
| `src/PolyHavenBrowser.LinuxFrameBuffer` | Linux framebuffer |
| `src/PolyHavenBrowser.MacOS` | macOS |
| `src/PolyHavenBrowser.Android` | Android phones, tablets and Android laptops (disabled for now) |

The desktop heads target `net10.0`. The Android head targets `net11.0-android37.1`, builds on any
of the three operating systems, and runs on Android 13 (API level 33) and later.
`PolyHavenBrowser.Core` and `PolyHavenBrowser.Rendering` each have a `.Android.csproj` twin in the
same folder that compiles the same source files, so a single change to either reaches every head.

Prerequisites:

- The .NET 10 SDK. That is all the desktop heads, the libraries and the test runs need, and every
  one of them restores and builds on Linux, macOS and Windows alike.
- For the Android head (`PolyHavenBrowser.WithAndroid.slnx`, or the head project built on its
  own), the `android` workload (`dotnet workload install android`) and the Android SDK; to run it,
  an Android device or emulator reachable with `adb`.
- No accounts or API tokens. The Poly Haven API is public; the client sends a
  User-Agent that identifies the application, which Poly Haven asks consumers to do, and it is
  configured in `src/PolyHavenBrowser.Core/RegisterServices.cs`.
- Network access the first time each of the three samples is opened. After that the cached copy
  under `LocalApplicationData/PolyHavenBrowser/cache` is used and the application runs offline.
- A GPU or a software rasterizer for the texture and model modes. They render with WebGPU, on every
  head: CodeBrix.GraphicsCore ships its native library for Windows (Direct3D 12), Linux (Vulkan) and
  macOS (Metal), so it needs only a working GPU driver for that API, and without a GPU it takes the
  platform's software adapter where there is one (WARP on Windows, Mesa's lavapipe on Linux). When
  WebGPU cannot start at all, the status line says why and these two modes show nothing. The HDRI
  mode needs no GPU: it renders with WebGPU when it can and on the CPU otherwise, and the status
  line names which.

Run one head from the application folder:

```bash
dotnet run --project src/PolyHavenBrowser.Linux
```

Build the Android head, and install it on a device or emulator. The install target needs the
device's runtime identifier on the command line - `android-arm64` for most phones and tablets,
`android-x64` for an emulator or an x86-64 Android laptop - and it works per project, not on the
solution. Add `-p:AdbTarget="-s <serial>"` when more than one device is attached:

```bash
dotnet build src/PolyHavenBrowser.Android/PolyHavenBrowser.Android.csproj -c Release
dotnet build src/PolyHavenBrowser.Android/PolyHavenBrowser.Android.csproj -c Debug -t:Install -p:RuntimeIdentifier=android-x64
dotnet build src/PolyHavenBrowser.Android/PolyHavenBrowser.Android.csproj -c Release -t:Install -p:RuntimeIdentifier=android-arm64
```

A Release build is trimmed and produces an installable `.apk` under
`src/PolyHavenBrowser.Android/bin/Release/net11.0-android37.1/`. A Debug build installs with fast
deployment, so install it with the `Install` target rather than copying its `.apk` to the device.
The Android package name is `com.codebrix.samples.polyhavenviewer` and the launcher shows
"PolyHavenBrowser Viewer", so the application installs beside the
[PolyHavenBrowser](../PolyHavenBrowser/README.md) catalog application rather than replacing it.

| Test project | Covers |
| --- | --- |
| `tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests` | Offline unit tests over a stub `HttpMessageHandler` (request URLs, JSON parsing, file-tree traversal, thumbnail URLs, download progress and MD5 verification, error mapping), factory and DI registration tests, mocked-consumer tests, and a separate `Live/` suite that hits the real API |
| `tests/libs/PolyHavenBrowser.Rendering.Tests` | Pure unit tests (orbit and panorama cameras, the EXR, Radiance HDR and LDR decoders, tone mapping, float images, glTF loading, texture-loader dispatch), real-GPU suites for the WebGPU model renderer and the WebGPU HDRI renderer (checked pixel for pixel against the CPU one), and tests of the head detection and of the Vulkan and Metal allow lists. The mirrored suites for the OpenGL, Vulkan and Metal renderers are disabled with them |
| `tests/PolyHavenBrowser.ViewerOnly.PlayTests` | UI tests through CodeBrix.Platform.PlayTest over an offline HTTP fixture and a CPU stand-in rendering engine: sample switching, the busy state, download failures, the cache, the rendering-engine dropdown and its alert, canvas drag and zoom, the HDRI panorama pixels, page teardown, theme and orientation; see its own README.md |

`global.json` in this folder selects the Microsoft.Testing.Platform runner:

```json
{
    "test": {
        "runner": "Microsoft.Testing.Platform"
    }
}
```

`dotnet test` takes the project to run with `--project`; running a test project's built
executable directly works too:

```bash
dotnet test --project tests/libs/PolyHavenBrowser.Rendering.Tests/PolyHavenBrowser.Rendering.Tests.csproj -c Release
```

Suites that need something the machine may not have skip themselves rather than fail. The two
WebGPU suites carry `[Trait("Category", "RequiresWebGpu")]` and skip when no WebGPU device can be
created. The suites that are disabled for now work the same way: GL (`RequiresGL`) skips when a
surfaceless EGL context cannot be created, Vulkan (`RequiresVulkan`) when no Vulkan stack is
present, and Metal (`RequiresMetal`) everywhere except macOS. The live API tests carry `[Trait("Category", "LiveApi")]`, share one `LiveApiFixture`
through `[Collection("LiveApi")]`, and need network. A run without a filter includes them; the
fixture's own doc comment records the filter that leaves them out, `Category!=LiveApi`.

## How the projects and folders are organized

```text
PolyHavenBrowser_viewer_only/
  PolyHavenBrowser.slnx                    The cross-platform solution; needs only the .NET 10 SDK
  PolyHavenBrowser.WithAndroid.slnx        The same solution plus the Android head and the .Android twins
  global.json                              Selects the Microsoft.Testing.Platform test runner
  THIRD-PARTY-NOTICES.txt                  Third-party attribution
  src/
    PolyHavenBrowser.UI/                   Shared XAML UI (.shproj + .projitems), compiled into every head
      App.xaml / App.xaml.cs               Default font, DI bootstrap, logging, first navigation
      Views/MainPage.xaml(.cs)             Buttons, engine dropdown, SceneCanvas, pointer
                                             forwarding and coordinate conversion
    PolyHavenBrowser.Core/                 The app library that carries every package the heads need
      PolyHavenBrowser.Core.csproj         The desktop build (net10.0), obj/ and bin/
      PolyHavenBrowser.Core.Android.csproj The Android twin (net11.0-android37.1), obj.android/ and bin.android/
      RegisterServices.cs                  The one AddPolyHavenBrowser() DI registration
      Helpers/HostHelper.cs                IHostBuilderProvider for SimpleServiceResolver
      Converters/                          BoolToAccentStyleConverter, the selected-button highlight
      ViewModels/MainViewModel.cs          Sample selection, engine switching, canvas paint and
                                             pointer policy, ICanvasInvalidator
      Display/                             The reusable "3D in a CodeBrix view" layer
        RENDERING-PIPELINE.md              In-repo architecture document for this folder
        SceneCanvas.cs                     The drawing surface: an SKCanvasElement that paints in pixels
        IScenePainter.cs                   The paint plus pointer contract the view model drives
        IModelRenderEngine.cs              The swappable graphics-API seam, and RenderedFrame
        IModelRenderEngineFactory.cs       What a per-backend engine factory is
        IModelRenderEngineSelector.cs      RenderEngineKind, the platform gate, the dropdown source
        WebGpuModelRenderEngine.cs         Adapter over WebGpuSceneRenderer, and its factory
        OpenGlModelRenderEngine.cs         OffscreenGLContext, an FBO, and glReadPixels (disabled for now)
        OpenGlModelRenderEngineFactory.cs  Its factory (disabled for now)
        VulkanModelRenderEngine.cs         Adapter over VulkanSceneRenderer, and its factory (disabled for now)
        MetalModelRenderEngine.cs          Adapter over MetalSceneRenderer, and its factory (disabled for now)
        ModelScenePainter.cs               API-agnostic pointer input and Skia compositing
        PanoramaScenePainter.cs            The HDRI panorama painter: WebGPU, or the CPU as fallback
        CubeMeshBuilder.cs                 Texture to a textured cube LoadedModel
      Services/SampleAssetService.cs       Picks, downloads and slug-caches the three samples
    PolyHavenBrowser.Windows/              }  Thin heads. Each is a Program.cs plus a csproj
    PolyHavenBrowser.Linux/                }  that imports the shared .projitems, references
    PolyHavenBrowser.LinuxFrameBuffer/     }  PolyHavenBrowser.Core, and adds exactly one
    PolyHavenBrowser.MacOS/                }  CodeBrix.Platform Skia runtime package
    PolyHavenBrowser.Android/              Head: the Android application and activity, the manifest,
                                             one runtime package (disabled for now)
    libs/
      PolyHavenBrowser.PolyHavenApiClient/ Typed REST client for the Poly Haven API
        Models/                            Asset, author, file tree, file reference, progress
        Exceptions/                        The API, not-found and integrity exceptions
        Serialization/                     The source-generated JsonSerializerContext
      PolyHavenBrowser.Rendering/          Headless loaders, cameras, decoders, the renderers
        PolyHavenBrowser.Rendering.csproj  The desktop build (net10.0), obj/ and bin/
        PolyHavenBrowser.Rendering.Android.csproj  The Android twin, obj.android/ and bin.android/
        Cameras/OrbitCamera.cs             Turntable camera plus model framing
        WebGpu/                            WebGpuSceneRenderer, WebGpuPanoramaRenderer, WebGpuOffscreenTarget,
                                             WebGpuShaders (WGSL), WebGpuSupport
        GL/                                IModelSceneRenderer and GlModelSceneRenderer (disabled for now)
        Vulkan/                            VulkanPlatformSupport (the head detection and the Vulkan gate);
                                             VulkanSceneRenderer and VulkanShaders (disabled for now)
        Metal/                             MetalPlatformSupport (the Metal gate);
                                             MetalSceneRenderer, MetalShaders and MetalInterop (disabled for now)
        Models/                            IModelLoader, GltfModelLoader, LoadedModel and materials
        Images/                            FloatImage, ExrDecoder, RadianceHdrDecoder, LdrImageDecoder
        Panorama/                          EquirectPanoramaRenderer and PanoramaCamera
        ToneMapping/                       ToneMapper and ToneMapOperator
        Textures/TextureImageLoader.cs     Extension-dispatching one-stop image loader
  tests/
    PolyHavenBrowser.ViewerOnly.PlayTests/          UI tests on the CodeBrix.Platform PlayTest head
    libs/
      PolyHavenBrowser.PolyHavenApiClient.Tests/   Unit, Mocked, Live, TestDoubles, TestData
      PolyHavenBrowser.Rendering.Tests/            Unit, Gl, Vulkan, Metal, WebGpu, Mocked, TestDoubles, TestData
```

The dependency direction is strictly one way, from the UI down. Each head references
`PolyHavenBrowser.Core` by project reference and imports `PolyHavenBrowser.UI.projitems` as a
**shared** import, so `App.xaml`, `App.xaml.cs`, `MainPage.xaml` and `MainPage.xaml.cs` are
file-linked and compiled into every head rather than shipped as a separate assembly; that is also
why every head csproj re-declares `<Page Include="**\*.xaml" …>`, so MSBuild treats those files as
CodeBrix.Platform XAML pages. `PolyHavenBrowser.Core` references both `src/libs` libraries by
project reference and carries every package the heads need, which is why each head csproj carries
the comment "EXACTLY ONE platform head package; all other packages come from
PolyHavenBrowser.Core". `PolyHavenBrowser.Rendering` knows nothing about XAML, the view model or
the UI, and `PolyHavenBrowser.PolyHavenApiClient` knows nothing about rendering; each has exactly
one mirrored `tests/libs/*.Tests` project and an `InternalsVisibleTo.cs` naming only that test
assembly. The two side libraries enable `Nullable`, `ImplicitUsings` and
`GenerateDocumentationFile`, which the heads and Core do not, and the rendering library adds
`AllowUnsafeBlocks` for its pixel and interop code.

`PolyHavenBrowser.Core` and `PolyHavenBrowser.Rendering` each come as two project files in one
folder. `X.csproj` targets `net10.0`, references the CodeBrix.Platform packages and serves the
desktop heads and the tests; its twin `X.Android.csproj` targets `net11.0-android37.1`, references
their CodeBrix.Android counterparts and serves the Android head, which references
`PolyHavenBrowser.Core.Android`, which in turn references `PolyHavenBrowser.Rendering.Android`. The
twin compiles the same source files under the same assembly name and root namespace, and keeps its
build output in `obj.android/` and `bin.android/`. Because each of those folders holds two project
files, a bare `dotnet build` there is ambiguous; build a solution or name the project file. The
Android twins leave out what has no Android form: the rendering library's
`Vulkan/VulkanSceneRenderer.cs`, `Vulkan/VulkanShaders.cs` and `Images/ExrDecoder.cs`, with the
Silk.NET.Vulkan and TinyEXR.NET packages they need, and Core's `Display/VulkanModelRenderEngine.cs`.
The `#if HAS_CODEBRIX_ANDROID` branches of `TextureImageLoader` report OpenEXR as not supported on
Android.
`PolyHavenBrowser.PolyHavenApiClient` holds no UI types and
references no CodeBrix package, so it stays `net10.0` and the Android head uses it as it is. The
Android head adds no code of its own beyond its application and activity classes; `App.xaml`,
`MainPage.xaml` and the view model run unchanged.

## CodeBrix libraries and add-ins used

| Library or add-in | What it does in this application | Where |
| --- | --- | --- |
| CodeBrix.Platform | The XAML framework and the Simple MVVM toolkit: `SimpleViewModel`, `SimpleCommand`, `[AffectsCommands]`, `SimpleServiceResolver`, `IXamlRootGetter` and `CreateDialog`, `SKCanvasElement` (the surface the 3D frame and the panorama are composited onto, through `SceneCanvas`), plus `FeatureConfiguration.Font` and the logging adapter | `src/PolyHavenBrowser.Core/PolyHavenBrowser.Core.csproj`, `src/PolyHavenBrowser.UI/App.xaml.cs`, `src/PolyHavenBrowser.Core/ViewModels/MainViewModel.cs` |
| CodeBrix.Platform Skia runtime for the head | Exactly one runtime package per head project, and nothing else; it also brings the CodeBrix.GraphicsCore native libraries of its platform | `src/PolyHavenBrowser.<Head>/PolyHavenBrowser.<Head>.csproj` |
| CodeBrix.GraphicsCore | The Skia drawing types (`SKBitmap`, `SKImage`, `SKCanvas`) the painters, decoders and tone mapper work in, and the WebGPU backend: `WebGpuDevice` creates the device on the platform's GPU API, and the raw `WebGpu` binding builds the WGSL pipelines, records the draws and reads the frames back | throughout `src/PolyHavenBrowser.Core/Display/` and `src/libs/PolyHavenBrowser.Rendering/`, above all `src/libs/PolyHavenBrowser.Rendering/WebGpu/` |
| CodeBrix.Platform Graphics3DGL (disabled for now) | `OffscreenGLContext`, the cross-platform off-screen native GL context, and transitively the `GL` binding the OpenGL renderer draws with | `src/PolyHavenBrowser.Core/Display/OpenGlModelRenderEngine.cs`, `src/libs/PolyHavenBrowser.Rendering/GL/GlModelSceneRenderer.cs` |
| CodeBrix.Platform Fonts (Roboto) | The bundled application font, set as the default text font family and also exposed as a `FontFamily` resource | `src/PolyHavenBrowser.UI/App.xaml`, `src/PolyHavenBrowser.UI/App.xaml.cs` |
| CodeBrix.Graphics3D.Gltf2 | Reads `.gltf` and `.glb`, walks the node tree, and exposes material channels including `Transmission`; its builders make in-memory `.glb` fixtures in the tests | `src/libs/PolyHavenBrowser.Rendering/Models/GltfModelLoader.cs`, `tests/libs/PolyHavenBrowser.Rendering.Tests/TestData/TestAssets.cs` |
| CodeBrix.Imaging | Decodes the downloaded JPEG, PNG and WebP maps and glTF embedded textures to `SKBitmap` or raw RGBA | `src/libs/PolyHavenBrowser.Rendering/Images/LdrImageDecoder.cs` |
| CodeBrix.Android (disabled for now) | The Android implementation of the same framework, with the Android forms of the SkiaSharp Views and Graphics3DGL add-ins; the Android head and the `.Android` twins of Core and the rendering library reference these instead of the CodeBrix.Platform packages | `src/PolyHavenBrowser.Android/PolyHavenBrowser.Android.csproj`, `src/PolyHavenBrowser.Core/PolyHavenBrowser.Core.Android.csproj`, `src/libs/PolyHavenBrowser.Rendering/PolyHavenBrowser.Rendering.Android.csproj` |
| CodeBrix.TestMocks | `Mock<T>` doubles for `IModelLoader`, `IPolyHavenApiClient` and its factory | `tests/libs/PolyHavenBrowser.Rendering.Tests/Mocked/`, `tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/Mocked/` |
| SilverAssertions | The assertion style in both test projects | both projects under `tests/libs/` |

Third-party libraries:

| Library | What it does in this application | Where |
| --- | --- | --- |
| Silk.NET.Vulkan (disabled for now) | The whole Vulkan backend: instance, device, off-screen images, pipelines and readback (desktop builds only) | `src/libs/PolyHavenBrowser.Rendering/Vulkan/VulkanSceneRenderer.cs` |
| TinyEXR.NET | Decodes OpenEXR images to linear floats (desktop builds only) | `src/libs/PolyHavenBrowser.Rendering/Images/ExrDecoder.cs` |
| Microsoft.Extensions.Http, Hosting and Logging.Console | `IHttpClientFactory` for the API client, the generic host behind `SimpleServiceResolver`, and console logging in Debug builds | `src/libs/PolyHavenBrowser.PolyHavenApiClient/PolyHavenServiceCollectionExtensions.cs`, `src/PolyHavenBrowser.Core/Helpers/HostHelper.cs`, `src/PolyHavenBrowser.UI/App.xaml.cs` |

The Metal backend deliberately takes no library at all: `MetalInterop` P/Invokes
`libobjc.A.dylib` and `Metal.framework` by path.

## Worth studying in this application

### The seam that makes the graphics API swappable

`Display/IModelRenderEngine.cs` is the whole idea in one file: an engine exposes an
`OrbitCamera`, an optional `FixedLightDirection`, `SetModel(model)` and
`RenderFrame(width, height, background)`, and returns a `RenderedFrame` of RGBA bytes that says
how wide, how tall and whether the first row is the bottom of the image. Everything above that
interface, `ModelScenePainter`, the camera, `CubeMeshBuilder`, `GltfModelLoader`, the view model
and the XAML, is graphics-API-agnostic and is reused unchanged by every backend. Everything
below it is one class cluster per API.

The choice is owned by a service, not by the page. `ModelRenderEngineSelector` is registered as a
singleton in `RegisterServices.cs`, exposes `AvailableKinds` (in dropdown order; WebGPU alone while
the other engines are disabled), answers `IsSupported(kind)` and creates engines on demand. The view model resolves it and
exposes `AvailableKinds` as `RenderEngineKinds`, which the dropdown binds to directly, so the
choices are the enum members themselves and the selected value is a `RenderEngineKind` rather than
a parsed string; the dropdown never sees an engine, a factory or a platform check. `Create()`
hands back a fresh engine and the caller owns it, so the view model disposes the old painter
(which disposes its engine) only after the new one is built, and disposes the last one itself.
Read `IModelRenderEngine.cs`, then `IModelRenderEngineSelector.cs`, then `RENDERING-PIPELINE.md`
for the diagram.
[Swap the 3D graphics backend at run time from a dropdown](../BLUEPRINTS-GraphicsAndRendering.md#swap-the-3d-graphics-backend-at-run-time-from-a-dropdown)

### Off-screen OpenGL that never disturbs the head's own renderer

`Display/OpenGlModelRenderEngine.cs` is disabled for now; this is how it works. It never P/Invokes a
platform GL loader: `OffscreenGLContext.TryCreate(xamlRoot, out context)` from Graphics3DGL
resolves the running head's own native GL machinery. Two details are the whole reason the file is
shaped the way it is. First, a GL context must be created and used on the thread that renders, so
the engine is constructed with a `Func<XamlRoot>` accessor rather than a `XamlRoot`, and the
context is created lazily inside the first `RenderFrame()` call, which runs in the Skia paint
callback. Second, `MakeCurrent()` returns a scope that saves whatever context the head had current
and restores it on dispose, so the engine can share the UI thread with the head's renderer without
disturbing it; `Dispose()` re-enters that scope before deleting its framebuffer.

The framebuffer carries a color renderbuffer and a `DepthComponent16` depth renderbuffer, is
recreated on every size change and is checked with `CheckFramebufferStatus`; without the depth
attachment geometry does not occlude correctly. The per-frame cost is dominated by the
`glReadPixels()` GPU-to-CPU sync, which is why the application drops frames under load rather than
lowering resolution.
[Render an OpenGL scene off screen and composite it onto a Skia canvas](../BLUEPRINTS-GraphicsAndRendering.md#render-an-opengl-scene-off-screen-and-composite-it-onto-a-skia-canvas)

### The Vulkan and Metal backends own their whole stack, and take almost nothing with them

Both backends are disabled for now. `VulkanSceneRenderer` and `MetalSceneRenderer` live in the
headless rendering library and own
everything from the device down to the readback, so neither has any ambient thread state and
neither can collide with the head's renderer. `Display/VulkanModelRenderEngine.cs` and
`Display/MetalModelRenderEngine.cs` are each a thin adapter that implements `IModelRenderEngine`
and declares the frame orientation.

The two differ in how they get shaders. Vulkan consumes SPIR-V, so `VulkanShaders.cs` holds
pre-compiled words as `static readonly uint[]` with the source GLSL alongside in comments and a
doc comment recording how to regenerate them, which keeps `glslc` out of the build. Metal compiles
MSL from source at run time, so `MetalShaders.cs` is just a string. Metal is also the backend with
no dependency at all: `Metal/MetalInterop.cs` P/Invokes `objc_getClass`, `sel_registerName` and
`objc_msgSend` directly. The rule that file is built around is worth internalizing before writing
anything similar: never call an Objective-C method that returns a struct by value, because that is
the one place the `objc_msgSend` calling convention differs between arm64 and x86-64 (which would
otherwise need `objc_msgSend_stret`). Every message here returns a pointer or `void`, or takes a
struct only as an argument, so a single entry point serves both architectures. For the same
reason, every transfer goes through a shared-storage staging buffer blitted to and from a private
texture, with rows padded to the 256-byte alignment buffer-to-texture blits require.
[Add a self contained Vulkan renderer that needs no shader toolchain](../BLUEPRINTS-GraphicsAndRendering.md#add-a-self-contained-vulkan-renderer-that-needs-no-shader-toolchain) ·
[Add a direct to Metal renderer with no NuGet package or Apple bindings](../BLUEPRINTS-GraphicsAndRendering.md#add-a-direct-to-metal-renderer-with-no-nuget-package-or-apple-bindings)

### WebGPU, the backend on every head

`WebGpu/WebGpuSceneRenderer.cs` is the model renderer the application draws with. It is built on
CodeBrix.GraphicsCore: `WebGpuDevice` makes a device on the platform's own GPU API (Direct3D 12 on
Windows, Vulkan on Linux, Metal on macOS), and the pipelines, buffers and draws are the raw
`CodeBrix.GraphicsCore.WebGpu.Native` binding. `WebGpu/WebGpuOffscreenTarget.cs` is the color target
each frame renders into and the whole of the read-back: the texture is copied into a mappable buffer
in the frame's own submit (its rows padded to the 256 bytes WebGPU asks for), the buffer is mapped,
and the rows are copied out. The renderer has a device of its own, so it cannot disturb the one the
head draws the window with. WebGPU compiles its shader language at run time, so `WebGpuShaders.cs` is
just WGSL source that mirrors the GLSL, SPIR-V and MSL shading, and its clip-space Y points up over a
top-left framebuffer origin, so `WebGpuModelRenderEngine` reports `IsBottomUp: false`. Two
bind-group layouts (the per-draw uniform block, then texture plus sampler) are declared explicitly
rather than taken from the pipelines, so one set of bind groups serves both the opaque and the
translucent pipeline. WebGPU does not throw: its validation errors go to the callback the device was
created with, which collects them, and `WebGpuSupport.ThrowIfErrors` turns any reported during setup
or a frame into an ordinary exception the application can report or fall back from.

There is no allow-list: CodeBrix.GraphicsCore, which also draws the CodeBrix.Platform heads
themselves, carries a native library for every platform the application runs on, so
`ModelRenderEngineSelector.IsSupported(WebGpu)` is always true and a machine without a usable driver
is caught at run time instead. At startup the view model creates the WebGPU engine and pre-warms it
off the UI thread before the first sample loads. If that fails it falls back to OpenGL where the
selector offers it; while the OpenGL engine is disabled there is nothing to fall back to, and the
texture and model samples report the reason on the status line.

The HDRI panorama uses WebGPU too. `WebGpu/WebGpuPanoramaRenderer.cs` uploads the panorama once as
an `RGBA16Float` texture (filterable on every WebGPU device, unlike 32-bit float) and draws one
full-screen triangle whose fragment shader does exactly what `EquirectPanoramaRenderer` does per
pixel: cast the ray, map it to equirectangular coordinates, sample with the seam wrapping, then
exposure, tone map and sRGB. A test renders both and compares them pixel for pixel. It sets itself
up eagerly, so `PanoramaScenePainter.Create` can build it on the decode worker thread and fall back
to the CPU renderer when it fails; if a GPU frame fails later, the painter switches to the CPU on
the spot, keeping the current view.

### The platform gate, and how a headless library knows which head it is in

`Vulkan/VulkanPlatformSupport.cs` and `Metal/MetalPlatformSupport.cs` are deliberate policy lists,
not driver probes: an API is never even attempted on a head that has not been okayed. Vulkan is
allowed on the Linux desktop head and the Windows head; macOS and the framebuffer head are
excluded. Metal mirrors it exactly: macOS only, and additionally only when
`RuntimeInformation.ProcessArchitecture` is arm64 or x64, keyed off the process architecture so a
translated process is correctly treated as x64. Both files are in the build and tested, but the
selector does not consult them while the two engines are disabled.

The head detection underneath is the reusable part. Each head's `Program.Main` loads exactly one
CodeBrix.Platform Skia runtime assembly, so a one-time `Lazy<PlatformHead>` scan of the loaded
assemblies classifies the head by its assembly name, and the library needs no reference to any head
project. The whole name is compared, because the Linux desktop head's name
(`CodeBrix.Platform.UI.Runtime.Skia.Linux`) is also the beginning of the framebuffer head's
(`….Skia.Linux.FrameBuffer`). The Linux head is one assembly for X11 and Wayland, so the scan cannot
tell those two apart. Anything unrecognized classifies as `Unknown` and is conservatively
unsupported, which is also what a unit-test host is; there is a test asserting exactly that.
`MetalPlatformSupport` forwards
to the same detection rather than duplicating it. The one caveat is that the scan relies on the
runtime assembly already being loaded, which holds by the time any UI runs but not in a static
initializer that runs before the host is built.
[Gate an optional graphics backend to specific heads with an allow list](../BLUEPRINTS-GraphicsAndRendering.md#gate-an-optional-graphics-backend-to-specific-heads-with-an-allow-list) ·
[Detect which platform head is running without referencing it](../BLUEPRINTS-AppStructureAndStartup.md#detect-which-platform-head-is-running-without-referencing-it)

### Pixel orientation and the matrix that must not be transposed

`Display/ModelScenePainter.cs` is API-agnostic: it asks the engine for a frame, reads
`frame.IsBottomUp`, and applies a vertical flip only when the flag says so. Each engine declares
its own orientation and nothing else in the application knows about it. WebGPU's readback is
top-down, so its engine reports `false`. OpenGL's first pixel row
is the image bottom, so it reports `true`. Vulkan uses the same unmodified camera matrices and its
clip-space Y points down, so its readback comes out inverted too and it also reports `true`,
sharing the flip. Metal is like WebGPU: its clip-space Y points up while its framebuffer origin
is top-left, so its readback is already top-down and it reports `false`. The painter also uses
`SKAlphaType.Unpremul`, without which the transparent clear used behind the texture backdrop does
not composite correctly.

The matching pitfall lives in `Cameras/OrbitCamera.cs` and the renderers: do not add a
`Matrix4x4.Transpose()`. `System.Numerics` stores matrices row-major, and GLSL, SPIR-V, MSL
and WGSL all read a 4x4 matrix column-major, which already applies the transpose the APIs need;
transposing again silently flattens the depth axis, and only for rotated cameras, so an axis-aligned test view hides
the bug entirely. The regression test that pins it,
`nearer_geometry_occludes_farther_geometry_regardless_of_draw_order`, uses a rotated camera on
purpose, tries both draw orders, and exists once per renderer.
[Composite engine pixels onto Skia with the right vertical orientation](../BLUEPRINTS-GraphicsAndRendering.md#composite-engine-pixels-onto-skia-with-the-right-vertical-orientation) ·
[Share one camera and one matrix convention across graphics APIs](../BLUEPRINTS-GraphicsAndRendering.md#share-one-camera-and-one-matrix-convention-across-graphics-apis)

### Switching engines safely: alert, revert, pre-warm

`MainViewModel.SelectedRenderEngine` is the model for any picker that can offer something the
running machine cannot do. The dropdown lists every kind the selector names rather than filtering to
the supported ones, so the user learns *why* an option is unavailable instead of never seeing it
(while the other engines are disabled the selector names only WebGPU, so the switching described
here runs in the PlayTests, whose stand-in selector names them all). The
setter is optimistic: it shows the new selection at once through `SetEnumProperty(...)`, then
starts the switch. Because that task is discarded, it is started through a small wrapper,
`RunSwitchEngineAsync`, whose only job is to catch anything `SwitchEngineAsync` lets escape and
turn it into status text, so nothing is ever left unobserved. `SwitchEngineAsync` asks the selector
whether the kind is supported; when it is not, it shows a `SimpleDialog` alert built with
`CreateDialog(...)` in a `using` block and reverts. The revert writes the backing field directly
and raises the notification by hand, because going through the public setter would re-enter the
switch, and its target is `_currentEngineKind`, the engine that is actually running, so a second
failed switch returns to whatever is really live.

A supported platform can still have a missing or broken driver, so before the new engine is handed
to a paint callback the view model renders one throwaway 1x1 frame inside `Task.Run()`. A failure
there becomes bound `StatusText`, not an exception inside the paint callback. That pre-warm is applied
only to WebGPU, Vulkan and Metal: the OpenGL engine is excluded on purpose, because its native context has
thread affinity and must be created on the render thread at first paint. The swap order matters
too: `_currentPainter` is cleared before the old painter is disposed, so the page's paint handler
cannot reach a disposed painter in between. After a successful switch the current sample is
re-displayed from the local cache, so changing engines never touches the network.
[Alert and revert when the user picks an unsupported option](../BLUEPRINTS-MVVM.md#alert-and-revert-when-the-user-picks-an-unsupported-option) ·
[Pre warm a rendering backend off the UI thread](../BLUEPRINTS-MVVM.md#pre-warm-a-rendering-backend-off-the-ui-thread)

### Three sample kinds, one canvas, two painters

`Display/IScenePainter.cs` is the contract the view model drives: `Paint(canvas, info)` plus
`PointerDown`, `PointerDrag`, `PointerSkip`, `PointerUp` and `Zoom`. There are two implementations.
`ModelScenePainter` wraps whichever `IModelRenderEngine` is current and serves both the texture and
the model modes. `PanoramaScenePainter` renders with `WebGpuPanoramaRenderer` when WebGPU is
available and otherwise with `EquirectPanoramaRenderer`, which ray-traces the equirectangular image
into a reused `SKBitmap` through a `Parallel.For` over the rows; it picks its own renderer, which is
why the engine dropdown is hidden in HDRI mode and why that mode works on a head with no GPU. The
model painter always renders at full canvas resolution and drops frames under load. The panorama
painter on the CPU caps its render resolution, with a lower cap while a drag is in progress and the
full cap once the drag stops, then scales the result up; on WebGPU it keeps full resolution while
dragging, with a cap that only bounds the readback on very large displays.

The three modes differ across a pair of methods, and both are worth reading for the framing
decisions as much as the plumbing. `MainViewModel.DecodeSample` is the worker-thread half: it is
`static`, it touches no painter, no camera and no bound state, and it returns a `DecodedSample`
holding whichever of a bitmap, a `LoadedModel` and a `FloatImage` that kind produces. The texture
mode decodes the map once and uses it twice, as the cube's texture and as the darkened backdrop.
`MainViewModel.ApplyDecodedSample` is the UI-thread half that hands the decoded content to a
painter: the texture mode sets `FixedLightDirection` so the faces shade distinctly, because the
default is a camera headlight, which double-sides the lighting and makes a cube read as ambiguous
since every face gets the same brightness. Camera framing must be set *before* the pending model is
taken up at render time. The model mode clears the fixed light and the backdrop and reframes closer
with a vertical bias so the model sits lower in view; `OrbitCamera.FitToModel` orbits around the
vertex centroid when the model has one, so a model with one sparse extremity rotates in place.
[Paint a CPU ray traced panorama into an SKBitmap](../BLUEPRINTS-GraphicsAndRendering.md#paint-a-cpu-ray-traced-panorama-into-an-skbitmap) ·
[Build a textured cube mesh from a bitmap for previewing a flat material](../BLUEPRINTS-GraphicsAndRendering.md#build-a-textured-cube-mesh-from-a-bitmap-for-previewing-a-flat-material)

### Loading assets without blocking the UI, and repainting without a page reference

`MainViewModel.SelectAsync` is the shape to copy for any "fetch, decode, show" command. It guards
re-entry with `IsBusy`, sets `IsBusy` (which carries `[AffectsCommands]` naming the three sample
commands, so their `CanExecute` refreshes and the buttons disable), awaits the download with an
`IProgress<string>` created on the UI thread as `new Progress<string>(message => StatusText =
message)` so its callbacks post back there, does the decode or mesh build inside `Task.Run()`, and
then awaits `InvokeOnMainThreadAsync(...)`, which is where the painter and the status line are
assigned. Its `finally` always clears `IsBusy` and requests a repaint, after the painter is in place. A failure
becomes a status line, never an escaping exception. The token it passes down is the view model's
own lifetime token, so an in-flight download stops when the view model is disposed and the
resulting `OperationCanceledException` is caught separately and left silent. Nothing GPU-related
happens on the worker thread: the "safe from any thread" contract is enforced in the renderers,
which take a lock, stash the model as pending, and upload it on the next render, on the render
thread. Every renderer does this the same way.

The first load starts in the constructor and is kept as `MainViewModel.Initialization`, so a page
or a test can await the first display rather than racing it; the task never faults, because
`SelectAsync` turns every failure into status text. At the other end of the life cycle,
`MainViewModel.Dispose()` cancels that token, disposes and nulls the three commands, clears the
canvas delegate (which is what releases the page), and disposes the model painter and the panorama
painter, each nulled before it is disposed so a paint arriving mid-teardown sees null instead of a
disposed object. The container singletons it resolved are released, not disposed. `MainPage` calls
it from its `Unloaded` handler, through `IDisposable`, because the XAML creates the view model and
nothing else owns it.

Repainting reaches the page through a one-property bridge. `ICanvasInvalidator` is declared beside
the view model and holds an `Action`; `MainPage` fills it in from `DataContextChanged` with a
one-line invalidate of its canvas, and the view model calls it from `RequestRender()`, so it
degrades gracefully when no page has wired it. The same handler hands the view model a `XamlRoot`
accessor through `IXamlRootGetter`, which is what lets `CreateDialog(...)` attach an alert and what
the view model passes on to the engine selector as a `Func<XamlRoot>` for the OpenGL context. Both
are wired in `DataContextChanged` rather than the constructor, because with `<Page.DataContext>`
declared in XAML the `DataContext` is not yet set when the constructor body runs.
[Do blocking work in a service behind Task Run](../BLUEPRINTS-MVVM.md#do-blocking-work-in-a-service-behind-task-run) ·
[Let the page invalidate a canvas through a bridge interface](../BLUEPRINTS-PlatformServices.md#let-the-page-invalidate-a-canvas-through-a-bridge-interface) ·
[Give the view model a XamlRoot so its dialogs can show](../BLUEPRINTS-PlatformServices.md#give-the-view-model-a-xamlroot-so-its-dialogs-can-show) ·
[Cancel one lifetime token from Dispose so in-flight work stops](../BLUEPRINTS-MVVM.md#cancel-one-lifetime-token-from-dispose-so-in-flight-work-stops) ·
[Dispose a view model the XAML declared from the page Unloaded](../BLUEPRINTS-MVVM.md#dispose-a-view-model-the-xaml-declared-from-the-page-unloaded)

### Pointer input, coalesced repaints and backlog frames

Every pointer handler on the canvas is a short forward to the view model: convert the position,
call one view-model method, and set `e.Handled = true` when it reports that a painter took the
event. The page keeps only what needs the control itself. Pointer positions arrive in view units
while the painters work in pixels, so `ToCanvasPixels` scales by `SceneCanvas.PixelScale`, the same
factor the canvas sizes the frame with, or input drifts from the image at any non-default DPI.
`PointerMoved` must set `e.Handled = true`, or an unhandled move bubbles to the window manager,
which then drags the window instead of orbiting the scene. And the pointer must be captured on
press, released on `PointerReleased`, and the drag also ended on `PointerCaptureLost` (both forward
to the same `MainViewModel.PointerReleased()`); `SizeChanged` requests a render too.

The interesting policy is what happens when a repaint costs more than the input stream allows, and
it lives on the view model, which is what owns the painter. Two independent mechanisms handle it.
Coalescing keeps at most one paint queued: `MainViewModel.RequestRender()` returns early when a
paint is already pending and otherwise calls the page's `InvalidateCanvas` delegate, and the flag
is cleared at the *top* of `MainViewModel.PaintCanvas(...)`, which the page's `PaintScene`
handler forwards to, so a request made during a paint still queues the next frame. Backlog
detection compares the pointer event's own timestamp, which the page passes along with the
converted position, against a `Stopwatch` started at the beginning of the gesture; a frame that has
fallen far enough behind real time is discarded through `painter.PointerSkip(x, y)`, which advances
the drag anchor without applying the delta to the camera, so dropping a frame keeps the camera in
sync with the cursor instead of making the model jump. `PointerSkip` exists on `IScenePainter` for
exactly this purpose.
[Forward pointer input from a canvas into a model](../BLUEPRINTS-ViewsAndControls.md#forward-pointer-input-from-a-canvas-into-a-model) ·
[Coalesce repaints and drop backlogged pointer frames](../BLUEPRINTS-MVVM.md#coalesce-repaints-and-drop-backlogged-pointer-frames)

### The sample-asset service and the typed REST client

`Services/SampleAssetService.cs` is a singleton registered in the container, takes
`IPolyHavenApiClientFactory` in its constructor, and exposes one `async` method that reports
through `IProgress<string>` and honors a `CancellationToken`; every await uses
`.ConfigureAwait(false)`, because it is a service and not view-model code. Its cache is the part
worth stealing. The marker file is keyed by asset kind, but it *records the curated slug and
compares it before reuse*, so changing which asset the sample points at invalidates the cache
instead of serving the old file forever. It also checks that the primary file still exists before
trusting the marker, and `TryReadMarker` swallows any exception and returns null, so a corrupt
marker simply re-downloads. A `SemaphoreSlim(1, 1)` serializes the whole method so two quick button
presses cannot race on the same folder. The model download recreates the glTF bundle's shape on
disk: the API's file reference carries an `Include` dictionary keyed by exactly the relative paths
the glTF expects, so each side-car path is translated with
`relativePath.Replace('/', Path.DirectorySeparatorChar)`, its directory created, and the file
downloaded next to its parent. File selection uses layered `??` fallbacks so an asset with an
unexpected tree still resolves or fails with a clear message.

Below it, `src/libs/PolyHavenBrowser.PolyHavenApiClient` is a self-contained typed REST client:
an interface for the client, an interface for the factory, an options class and one
`AddPolyHavenApiClient()` extension that registers a named `HttpClient` with a `SocketsHttpHandler`
configured for pooled connection lifetime and automatic decompression. The detail that catches
people out is the timeout: `HttpClient.Timeout` is set to infinite and metadata requests apply
their own timeout through `CancellationTokenSource.CreateLinkedTokenSource(...)` plus `CancelAfter`,
because a client-wide timeout would abort a long file download. JSON goes through a
source-generated `JsonSerializerContext` with snake_case naming, HTTP 404 maps to a dedicated
`PolyHavenNotFoundException`, optional MD5 verification throws `PolyHavenIntegrityException` and
the path overload deletes a partially written file on failure.
[Cache downloaded assets with a key you can invalidate](../BLUEPRINTS-DocumentsAndData.md#cache-downloaded-assets-with-a-key-you-can-invalidate) ·
[Report true byte progress across a multi file download with side car files](../BLUEPRINTS-DocumentsAndData.md#report-true-byte-progress-across-a-multi-file-download-with-side-car-files) ·
[Build a typed REST client with source generated JSON and its own exceptions](../BLUEPRINTS-DocumentsAndData.md#build-a-typed-rest-client-with-source-generated-json-and-its-own-exceptions)

### Image decoding, tone mapping and glTF glass

`Textures/TextureImageLoader.cs` is the single entry point: it dispatches on file extension,
sending `.exr` to TinyEXR.NET, `.hdr` to a hand-written Radiance decoder that handles both
old-style repeat runs and new-style RLE, and everything else to CodeBrix.Imaging. The two HDR
formats are then treated differently on purpose: `.exr` files here are usually non-photographic
data maps and get min-max normalization so the full value range shows, while `.hdr` panoramas get
real tone mapping through `ToneMapper` (ACES filmic, Reinhard or clamp). `LoadFloatImage` refuses
LDR extensions rather than silently promoting them. `LdrImageDecoder` narrows CodeBrix.Imaging's
`UnknownImageFormatException` and `InvalidImageContentException` to `InvalidDataException`, which
gives callers one exception to catch, and `GltfModelLoader` uses that to degrade an undecodable
texture to the base color factor instead of failing the whole model load.

The glass handling in `Models/GltfModelLoader.cs` is the subtle part. glTF marks glass two ways,
and the second is easy to miss: `alphaMode: BLEND`, and a `KHR_materials_transmission` extension on
a material that is otherwise OPAQUE, which is how exporters mark a camera lens or a clock face.
The loader treats both as translucent and gives them a fixed preview opacity in
`ModelMaterial.BlendPreviewOpacity`, which rides in the existing `BaseColorFactor.W` so no shader
or SPIR-V change was needed. Each renderer then draws two passes: opaque and mask primitives first
with depth writes on, then the translucent ones with depth writes off. The GL pass uses
`BlendFuncSeparate(SrcAlpha, OneMinusSrcAlpha, One, OneMinusSrcAlpha)`, and the alpha channel must
accumulate coverage that way or a region already opaque behind the glass loses its opacity when
Skia composites the frame; Vulkan expresses the same thing as a second pipeline with blending
enabled and depth writes disabled. Translucent primitives are deliberately not depth-sorted, which
is acceptable for the small amount of transparent geometry in preview models.
[Decode HDR images and tone map them for display](../BLUEPRINTS-GraphicsAndRendering.md#decode-hdr-images-and-tone-map-them-for-display) ·
[Decode raster images with the CodeBrix Imaging library into a Skia bitmap](../BLUEPRINTS-GraphicsAndRendering.md#decode-raster-images-with-the-codebrix-imaging-library-into-a-skia-bitmap) ·
[Draw translucent surfaces in a second pass with depth writes off](../BLUEPRINTS-GraphicsAndRendering.md#draw-translucent-surfaces-in-a-second-pass-with-depth-writes-off)

### Testing GPU code, and an HTTP client, without a window or a network

`tests/libs/PolyHavenBrowser.Rendering.Tests` is the reason the rendering library is a separate
assembly. Its GL suite creates a real context with no window system through
`TestDoubles/EglTestContext.cs`, which asks Mesa for a surfaceless EGL display; the entry point it
uses is `eglGetPlatformDisplay`, core EGL, rather than `eglGetPlatformDisplayEXT`, because only the
former is a real exported symbol under the GLVND dispatcher. The model-renderer GPU suites
deliberately mirror each other test for test, covering drawing over the background, clearing the
model, resizing between frames, a textured material's color, the full path from a `.glb` to pixels,
and the depth-ordering regression, so every backend proves the same behaviors; the WebGPU suite,
the one in the build for now,
adds a check of its top-down readback, and the WebGPU panorama suite compares the GPU panorama with
the CPU one. The Metal suite's pixel
checks are written to be orientation-agnostic, scanning the whole image or picking a vertically
symmetric center pixel, so they hold whether the readback is top-down or bottom-up. Fixtures are
built in memory: `TestData/TestAssets.cs` hand-encodes Radiance bytes and uses CodeBrix.Graphics3D.Gltf2
to build a `.glb`, so no binary assets are committed.

The API client tests are the offline counterpart. `StubHttpMessageHandler` matches routes by
path-and-query or URL fragment, records every request and 404s anything unrouted, which is how the
request-shape tests assert on exact URLs. The handful of tests that really hit the API live under
`Live/`, take a shared `LiveApiFixture` through a primary constructor, and carry both
`[Collection("LiveApi")]` and `[Trait("Category", "LiveApi")]` so a filter can exclude them; a run
without one includes them. Both projects use CodeBrix.TestMocks with `MockBehavior.Strict`, and a
mocked renderer can still hand out a real `OrbitCamera`, which is how the pointer-input wiring is
tested with no GPU at all.
[Prove every graphics backend with the same mirrored suite](../BLUEPRINTS-Testing.md#prove-every-graphics-backend-with-the-same-mirrored-suite) ·
[Test GL code headlessly with a surfaceless EGL context](../BLUEPRINTS-Testing.md#test-gl-code-headlessly-with-a-surfaceless-egl-context) ·
[Test an HTTP client offline with a stub handler](../BLUEPRINTS-Testing.md#test-an-http-client-offline-with-a-stub-handler) ·
[Make live tests opt in and keep them out of the default run](../BLUEPRINTS-Testing.md#make-live-tests-opt-in-and-keep-them-out-of-the-default-run) ·
[Build the binary inputs your tests need instead of committing them](../BLUEPRINTS-Testing.md#build-the-binary-inputs-your-tests-need-instead-of-committing-them)

### Two project-file rules the csproj comments spell out

Both rules are recorded as comments in the projects they apply to, which is a habit worth copying.
`PolyHavenBrowser.Core` sets `<RootNamespace>PolyHavenBrowser</RootNamespace>` because it carries
XAML-visible types (the view model, the converter) in the `PolyHavenBrowser.*` namespace while the
assembly is named `PolyHavenBrowser.Core`; that is exactly what makes
`xmlns:vm="clr-namespace:PolyHavenBrowser.ViewModels;assembly=PolyHavenBrowser.Core"` resolve in
`MainPage.xaml`. The rendering library hosts no XAML control, so it keeps its default root
namespace. The second rule belongs to the OpenGL engine, disabled for now, and is about a package
reference, not a namespace:
the code does have `using CodeBrix.Platform.OpenGL;`, because that is where the `GL` type lives,
but no project declares a reference to that package, and the comment in both desktop csproj files calls
Graphics3DGL the package that supplies it. The pay-off is that the off-screen context resolves the
head's own native GL wrapper, so the application ships no platform GL loader of its own.
[Set the Core library root namespace to the application namespace](../BLUEPRINTS-ProjectLayoutAndPackaging.md#set-the-core-library-root-namespace-to-the-application-namespace) ·
[Code to the higher-level graphics package and let the binding arrive transitively](../BLUEPRINTS-ProjectLayoutAndPackaging.md#code-to-the-higher-level-graphics-package-and-let-the-binding-arrive-transitively)

## Third-party content

Third-party code arrives as NuGet packages, each carrying its own license and notices, so those
are not reproduced here; see [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) in this folder for
the details. What that file covers is the run-time data: the sample textures, HDRI environments and
3D models the application downloads from Poly Haven, released under the Creative Commons CC0 1.0
Universal public-domain dedication. None of those assets are redistributed in this repository; they
are fetched on demand and cached locally.

## License

PolyHavenBrowser_viewer_only is licensed under the Apache License, Version 2.0, see
[../LICENSE](../LICENSE).

Copyright (c) 2026 Jeremy Ellis and contributors
