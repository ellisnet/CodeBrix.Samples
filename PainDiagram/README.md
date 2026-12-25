# PainDiagram

PainDiagram is an interactive pain- and symptom-mapping application. It shows a medical
body-map image and lets you draw freehand over it with a mouse, a pen or a finger to mark
where you feel something. Three symptom types are offered as buttons - Pain, Numbness and
Tingling - and each is a separate translucent highlighter layer with its own ink color
(Pain is bright magenta, Numbness is blue, Tingling is yellow-gold). The active layer is
marked with a check mark in its button caption. Clear starts over, asking for confirmation
once there is more than a stroke or two on the canvas. Save exports the composited result
- body map plus every layer - as a 1000 by 1000 pixel PNG through the head's native save
dialog, confirms a replace if the file already exists, and then offers to clear the canvas
for the next diagram.

It is the reference application for the CodeBrix.Imaging.Drawing library, and the clearest
example in this repository of one view model file driving many heads: the
CodeBrix.Platform Skia desktop heads and the Android head, plus native WinUI 3 and WPF
heads that reuse the same view model source without the CodeBrix.Platform UI stack. The
Android, WinUI 3 and WPF heads are switched off in the solutions for now; see
[Building, running and testing](#building-running-and-testing).

## What this sample shows a CodeBrix.Platform developer

- Compiling one `SimpleViewModel` into the Skia heads and into native WinUI 3 and WPF shells, with no second copy of the logic: [Run one view model on Skia heads and on native WinUI 3 WPF and MAUI heads](../BLUEPRINTS-AppStructureAndStartup.md#run-one-view-model-on-skia-heads-and-on-native-winui-3-wpf-and-maui-heads).
- Linking the shared source files into each head one at a time, with a symbol per UI stack deciding what they compile to: [Link shared source files into each head and select the stack with a symbol](../BLUEPRINTS-ProjectLayoutAndPackaging.md#link-shared-source-files-into-each-head-and-select-the-stack-with-a-symbol).
- Creating a drawing session in the view model with three named, colored highlighter layers and switching the active one from a command: [Create a drawing session with named color layers](../BLUEPRINTS-GraphicsAndRendering.md#create-a-drawing-session-with-named-color-layers).
- Forwarding mouse, pen and touch input from a canvas into a model that owns the stroke state, including capture-lost handling: [Forward pointer input from a canvas into a model](../BLUEPRINTS-ViewsAndControls.md#forward-pointer-input-from-a-canvas-into-a-model).
- Wiring that canvas in the page constructor, before the `DataContext` exists, by handing the binder a getter rather than the session: [Wire a control before the DataContext arrives by passing a getter](../BLUEPRINTS-ViewsAndControls.md#wire-a-control-before-the-datacontext-arrives-by-passing-a-getter).
- Exporting the finished artwork as a PNG at a fixed pixel size, independent of the on-screen canvas: [Export a drawing at a chosen pixel size](../BLUEPRINTS-GraphicsAndRendering.md#export-a-drawing-at-a-chosen-pixel-size).
- Letting the view model repaint the canvas through a one-property bridge interface instead of touching a control: [Let the page invalidate a canvas through a bridge interface](../BLUEPRINTS-PlatformServices.md#let-the-page-invalidate-a-canvas-through-a-bridge-interface).
- Getting a save path from whatever picker the head has, through a delegate the page resolves from a registered service and assigns: [Save a file through a native dialog from the view model](../BLUEPRINTS-PlatformServices.md#save-a-file-through-a-native-dialog-from-the-view-model).
- Building that head's own dialog behind an interface the head registers as a singleton, so the page resolves it instead of constructing it: [Build a head's native picker behind a registered service](../BLUEPRINTS-PlatformServices.md#build-a-heads-native-picker-behind-a-registered-service).
- Making one XAML element name resolve to a different Skia canvas base class per head: [Select a canvas base class per head with conditional compilation](../BLUEPRINTS-ViewsAndControls.md#select-a-canvas-base-class-per-head-with-conditional-compilation).
- Embedding one asset under the same logical resource name in every assembly that compiles the shared source, and loading it by reflection: [Embed an asset with an explicit logical name and load it by reflection](../BLUEPRINTS-ProjectLayoutAndPackaging.md#embed-an-asset-with-an-explicit-logical-name-and-load-it-by-reflection).
- Showing which mode is active in the button captions themselves, with computed properties and no converter: [Show selection state in button captions from computed properties](../BLUEPRINTS-MVVM.md#show-selection-state-in-button-captions-from-computed-properties).
- Turning off each head's own overwrite prompt so the view model asks the replace question exactly once: [Suppress a native save dialog overwrite prompt so the view model owns confirmation](../BLUEPRINTS-PlatformServices.md#suppress-a-native-save-dialog-overwrite-prompt-so-the-view-model-owns-confirmation).
- Cleaning up the empty placeholder file a WinRT save picker leaves at the chosen path: [Clean up the path a file picker returns](../BLUEPRINTS-PlatformServices.md#clean-up-the-path-a-file-picker-returns).
- Asking the user a yes/no question from inside a command without referencing a dialog control: [Confirm and inform from the view model with SimpleViewModel dialogs](../BLUEPRINTS-MVVM.md#confirm-and-inform-from-the-view-model-with-simpleviewmodel-dialogs).
- Marshalling a library callback onto the UI thread before writing a bound property: [Set bound properties from a background thread with InvokeOnMainThread](../BLUEPRINTS-MVVM.md#set-bound-properties-from-a-background-thread-with-invokeonmainthread).
- Writing bound properties and lazily created `SimpleCommand` commands the way the family does, with `[AffectsCommands]` keeping `CanExecute` in step: [Write bound properties and commands the family way](../BLUEPRINTS-MVVM.md#write-bound-properties-and-commands-the-family-way).
- Disposing the commands, the bridge delegates and the library object the view model owns: [Dispose a view model its commands and its bridge delegates](../BLUEPRINTS-MVVM.md#dispose-a-view-model-its-commands-and-its-bridge-delegates).
- Handing the view model a lazy getter for the XAML root so its dialogs have somewhere to show: [Give the view model a XamlRoot so its dialogs can show](../BLUEPRINTS-PlatformServices.md#give-the-view-model-a-xamlroot-so-its-dialogs-can-show).
- Declaring the shared Skia page and binding it with the platform's `Binding` markup extension: [Declare a Skia page and bind with the platform Binding markup extension](../BLUEPRINTS-ViewsAndControls.md#declare-a-skia-page-and-bind-with-the-platform-binding-markup-extension).
- Keeping one `App.xaml` and one page for all the Skia desktop heads and the Android head in a shared project: [Share App xaml and the views across heads with a shared project](../BLUEPRINTS-ProjectLayoutAndPackaging.md#share-app-xaml-and-the-views-across-heads-with-a-shared-project).
- Giving the Core library the application's root namespace so linked source and XAML agree: [Set the Core library root namespace to the application namespace](../BLUEPRINTS-ProjectLayoutAndPackaging.md#set-the-core-library-root-namespace-to-the-application-namespace).
- Starting a head from a `Program.Main()` that differs from its siblings only by the backend call: [Start each head from a Program Main and pick the platform backend](../BLUEPRINTS-AppStructureAndStartup.md#start-each-head-from-a-program-main-and-pick-the-platform-backend).
- Doing the whole application bootstrap in the `App` constructor, including `SetIsDesignMode(false)`: [Bootstrap the application in the App constructor](../BLUEPRINTS-AppStructureAndStartup.md#bootstrap-the-application-in-the-app-constructor).
- Supplying a generic host builder to `SimpleServiceResolver` from a tiny linked helper: [Supply a generic host builder to SimpleServiceResolver](../BLUEPRINTS-AppStructureAndStartup.md#supply-a-generic-host-builder-to-simpleserviceresolver).
- Making a bundled font the default for all text on the Skia heads: [Set a bundled font as the default text font and register script fallbacks](../BLUEPRINTS-AppStructureAndStartup.md#set-a-bundled-font-as-the-default-text-font-and-register-script-fallbacks).
- Wiring console logging that exists only in Debug builds: [Turn on console logging only in Debug builds](../BLUEPRINTS-AppStructureAndStartup.md#turn-on-console-logging-only-in-debug-builds).
- Letting the native WPF head, which targets Windows, compile on a Linux or macOS build host: [Let a Windows-targeting head build inside a cross-platform solution](../BLUEPRINTS-ProjectLayoutAndPackaging.md#let-a-windows-targeting-head-build-inside-a-cross-platform-solution).
- Restricting the Windows solution's platforms to the ones a WinUI 3 head declares: [Restrict the solution platforms to what a WinUI head declares](../BLUEPRINTS-ProjectLayoutAndPackaging.md#restrict-the-solution-platforms-to-what-a-winui-head-declares).
- Shipping a second solution for the heads that cannot build everywhere: [Ship a separate solution where some heads cannot build everywhere](../BLUEPRINTS-ProjectLayoutAndPackaging.md#ship-a-separate-solution-where-some-heads-cannot-build-everywhere).

## Building, running and testing

### Solutions

| Solution | Open it on | Contains |
| --- | --- | --- |
| `PainDiagram.slnx` | Linux, macOS, Windows | `PainDiagram.UI`, `PainDiagram.Core`, the CodeBrix.Platform Skia desktop heads and `PainDiagram.PlayTests` |
| `PainDiagram.WithAndroid.slnx` | Linux, macOS, Windows | Everything in the cross-platform solution, plus the Android head and `PainDiagram.Core.Android` (both disabled for now) |
| `PainDiagram.Windows.slnx` | Windows | Everything in the cross-platform solution, plus the Android head, `PainDiagram.Core.Android` and the native `PainDiagram.WinUI` and `PainDiagram.Wpf` heads (all disabled for now) |

**The Android, WinUI 3 and WPF projects are disabled for now.** They still build on
SkiaSharp-based packages, while the source they share with the CodeBrix.Platform desktop
projects has moved to CodeBrix.GraphicsCore. Their files stay in the repository and their
entries in the solutions above are commented out, to be brought back when their packages
move. What this document says about them describes those projects as they are when enabled.

Until then `PainDiagram.slnx` is the one to open. Each file carries a comment
at the top saying which is which. `CodeBrixPlatform/PainDiagram.Core/` holds both
`PainDiagram.Core.csproj` and its Android twin `PainDiagram.Core.Android.csproj`, so a bare
`dotnet build` in that folder is ambiguous: build a solution, or name the project file.

The Windows solution declares
only x86, x64 and ARM64 solution platforms, because `PainDiagram.WinUI` declares those
same platforms and no Any CPU; a solution offering Any CPU could not map it to that
project. The WinUI project entry maps each solution platform explicitly and sets `Deploy`
for `Debug|x64`.

### The heads

CodeBrix.Platform Skia heads, all under `CodeBrixPlatform/`:

| Project | Platform | Host builder call |
| --- | --- | --- |
| `PainDiagram.Windows` | Windows | `UseWindows()` |
| `PainDiagram.Linux` | Linux desktop, in an X11 or a Wayland session | `UseLinux()` |
| `PainDiagram.LinuxFrameBuffer` | Linux framebuffer, for embedded and kiosk devices with no desktop | `UseLinuxFrameBuffer()` |
| `PainDiagram.MacOS` | macOS | `UseMacOS()` |

The Android head (disabled for now), also under `CodeBrixPlatform/`:

| Project | Platform | Entry point |
| --- | --- | --- |
| `PainDiagram.Android` | Android phones, tablets and Android laptops, Android 13 (API level 33) and later | `MainApplication` and `MainActivity`, no `Program.cs` |

It targets `net11.0-android37.1` and builds on Linux, macOS and Windows. It imports the same
`PainDiagram.UI` shared project as the Skia heads and references `PainDiagram.Core.Android`,
the `net11.0-android37.1` twin of the `net10.0` `PainDiagram.Core` they reference.

Native, non-Skia heads at the application root (disabled for now):

| Project | UI stack |
| --- | --- |
| `PainDiagram.WinUI` | WinUI 3 (Windows App SDK) |
| `PainDiagram.Wpf` | WPF |

### Prerequisites

- The .NET 10 SDK. Every Skia desktop head targets `net10.0`; both native heads target a
  Windows platform TFM. The cross-platform solution and the test run need nothing more.
- For the Android head, once it is enabled again, the `android` workload (`dotnet workload install android`) and the Android SDK;
  to run it, an Android device or emulator reachable with `adb`.
- No accounts, tokens, network access, downloaded data or special hardware. The one asset
  the application needs, `Shared/Assets/body_map_master.png`, is in this folder and is
  embedded into every head assembly at build time.
- The Linux head needs a desktop session. It is one program for both kinds: a Wayland
  client in a Wayland session and an X11 client in an X11 session. The
  framebuffer head needs access to the Linux framebuffer device.
- The Skia desktop heads all build on Linux, macOS and Windows; each runs only on the
  platform it is named for. `PainDiagram.Wpf` sets `EnableWindowsTargeting`, so it
  compiles on Linux and macOS build hosts too, and only runs on Windows.

### Running a head

From the repository root:

```text
dotnet run --project PainDiagram/CodeBrixPlatform/PainDiagram.Linux/PainDiagram.Linux.csproj
```

Swap the project path for any of the other Skia desktop heads. The two native heads, once
they are enabled again, must be built and run on Windows from `PainDiagram.Windows.slnx` with an explicit platform, since
they have no Any CPU configuration. The WinUI head ships two launch profiles,
`PainDiagram.WinUI (Package)` for the MSIX build and `PainDiagram.WinUI (Unpackaged)`.

Once the Android projects are enabled again, build the Android head, and install it on a
device or emulator. The install target needs the device's runtime identifier on the command line - `android-arm64` for most phones and
tablets, `android-x64` for an emulator or an x86-64 Android laptop - and it works per
project, not on the solution. Add `-p:AdbTarget="-s <serial>"` when more than one device is
attached. From this folder:

```text
dotnet build CodeBrixPlatform/PainDiagram.Android/PainDiagram.Android.csproj -c Release
dotnet build CodeBrixPlatform/PainDiagram.Android/PainDiagram.Android.csproj -c Debug -t:Install -p:RuntimeIdentifier=android-x64
dotnet build CodeBrixPlatform/PainDiagram.Android/PainDiagram.Android.csproj -c Release -t:Install -p:RuntimeIdentifier=android-arm64
```

A Release build is trimmed and produces an installable `.apk` under
`CodeBrixPlatform/PainDiagram.Android/bin/Release/net11.0-android37.1/`. A Debug build
installs with fast deployment, so install it with the `Install` target rather than copying
its `.apk` to the device. The Android package name is `com.codebrix.samples.paindiagram`.
On Android the canvas takes finger and pen strokes; the application fills the screen in
either orientation and keeps the drawing when the device is rotated.

### Tests

`CodeBrixPlatform/tests/PainDiagram.PlayTests` drives the real page through the
CodeBrix.Platform PlayTest head: layer selection, drawing with real pointer input, Clear,
and Save through a scripted save picker. `global.json` selects the Microsoft.Testing.Platform
runner it uses. From this folder:

```text
dotnet test --project CodeBrixPlatform/tests/PainDiagram.PlayTests/PainDiagram.PlayTests.csproj -c Release
```

The drawing logic itself lives in the CodeBrix.Imaging.Drawing library and is tested there.

## How the projects and folders are organized

```text
PainDiagram/
  PainDiagram.slnx                        Cross-platform solution: shared UI and Core, the Skia desktop heads and the PlayTests
  PainDiagram.WithAndroid.slnx            The above plus the Android head and PainDiagram.Core.Android, disabled for now
  PainDiagram.Windows.slnx                Windows solution: the WithAndroid set plus the WinUI 3 and WPF heads, disabled for now
  global.json                             Selects the Microsoft.Testing.Platform test runner
  THIRD-PARTY-NOTICES.txt                 Provenance of the bundled body-map image
  Shared/                                 Source that is file-linked into every head assembly
    ViewModels/MainViewModel.cs           The whole application: state, commands, drawing session, bridge interfaces
    Drawing/DrawingCanvas.cs              One canvas type name that resolves per head by conditional compilation
    Drawing/DrawingCanvasBinder.cs        Connects a canvas's painting and pointer events to the drawing session, per UI stack
    Helpers/HostHelper.cs                 IHostBuilderProvider wrapper handed to SimpleServiceResolver
    Helpers/FileDialogHelper.cs           Cleanup for the placeholder file the WinRT save picker leaves behind
    Assets/body_map_master.png            The body-map background image
  CodeBrixPlatform/                       Everything built on CodeBrix.Platform
    PainDiagram.UI/                       Shared XAML project (.shproj plus .projitems): App.xaml(.cs), Views/MainPage.xaml(.cs), Services/
    PainDiagram.Core/                     Library: links the Shared source, embeds the body map, carries the shared packages
      PainDiagram.Core.csproj             net10.0 build, CodeBrix.Platform packages, for the Skia heads and the PlayTests
      PainDiagram.Core.Android.csproj     net11.0-android37.1 twin, CodeBrix.Android packages, for the Android head; obj.android/, bin.android/
    PainDiagram.Windows/                  Head: Program.cs plus one runtime package
    PainDiagram.Linux/                    Head: Program.cs plus one runtime package; X11 and Wayland
    PainDiagram.LinuxFrameBuffer/         Head: Program.cs plus one runtime package
    PainDiagram.MacOS/                    Head: Program.cs plus one runtime package
    PainDiagram.Android/                  Head (disabled for now): the Android application and activity, the manifest, one runtime package
    tests/PainDiagram.PlayTests/          PlayTest UI suite for the CodeBrix.Platform page
  PainDiagram.WinUI/                      Native WinUI 3 head (disabled for now): own App and MainPage, Win32SaveFileDialog, MSIX assets and manifests
  PainDiagram.Wpf/                        Native WPF head (disabled for now): own App and MainWindow, WPF SaveFileDialog
```

Nothing depends on a head. Each of the Skia desktop heads has a `ProjectReference` to
`PainDiagram.Core`, the Android head has one to `PainDiagram.Core.Android`, and every one of
them has an `Import` of `PainDiagram.UI/PainDiagram.UI.projitems`, so the
shared XAML is compiled into the head assembly while the view model and the canvas type
come from the `PainDiagram.Core` assembly. The two native heads reference neither project: they link
the same source from `Shared/` with `<Compile Include>` items of their own, and each
declares the drawing library reference directly.

`Shared/` is not a project. It is source compiled into `PainDiagram.Core` (and its Android
twin), `PainDiagram.WinUI` and `PainDiagram.Wpf` alike, which is exactly why the body-map
image is embedded by each of those projects under one logical resource name. Only the two
Core projects link `Helpers/FileDialogHelper.cs`: it is called from the WinRT save
picker that the Skia and Android heads use, and neither native head goes through that picker. The
other four files - the canvas, its binder, the host helper and the view model - are
linked by all of them.

`PainDiagram.Core` is two project files in one folder. `PainDiagram.Core.csproj` targets
`net10.0`, references the CodeBrix.Platform packages and serves the Skia heads and the
PlayTests; `PainDiagram.Core.Android.csproj` targets `net11.0-android37.1`, references their
CodeBrix.Android counterparts and serves the Android head. The twin compiles the same linked
source and embeds the same image, keeps the same assembly name and root namespace, and
uses its own `obj.android/` and `bin.android/` folders so the two builds never share
output. `HAS_CODEBRIXPLATFORM` is defined by both, so the canvas source takes the same
branch on Android; `HAS_CODEBRIX` and `HAS_CODEBRIX_WINUI` are defined by
`PainDiagram.Core.csproj` and, for the twin, by the CodeBrix.Android package.
The Android head adds no code of its own beyond its application and
activity classes; `App.xaml`, `MainPage.xaml` and the view model run unchanged.

## CodeBrix libraries and add-ins used

| Library or add-in | What it does in this application | Where |
| --- | --- | --- |
| CodeBrix.Imaging.Drawing | The subject of the sample. The view model creates a `DrawingSession`, adds three named color layers to it, hands it the body map as a `byte[]` background, and calls `ExportPng()` for the saved image; the shared canvas calls `Render()` when it is painted, and its binder forwards pointer events to the session. `PainDiagram.Core` uses the library's CodeBrix.GraphicsCore flavor, the native heads its SkiaSharp one | `Shared/ViewModels/MainViewModel.cs`, `Shared/Drawing/DrawingCanvas.cs` and `Shared/Drawing/DrawingCanvasBinder.cs`; referenced by `PainDiagram.Core`, `PainDiagram.WinUI` and `PainDiagram.Wpf` |
| CodeBrix.Platform | The XAML framework and the Simple MVVM toolkit: `SimpleViewModel`, `SimpleCommand`, `[AffectsCommands]`, `SimpleServiceResolver`, `IHostBuilderProvider`, `IXamlRootGetter`, the `ConfirmDialog()` and `ShowError()` helpers, and `CodeBrixPlatformHostBuilder` | `CodeBrixPlatform/PainDiagram.Core`, `CodeBrixPlatform/PainDiagram.UI`, every head `Program.cs`; the Simple toolkit is used by the two native heads as well |
| CodeBrix.Platform `SKCanvasElement` | The Skia surface hosted in CodeBrix.Platform XAML, which `DrawingCanvas` derives from on the Skia heads. It is part of the CodeBrix.Platform package | `Shared/Drawing/DrawingCanvas.cs` |
| CodeBrix.GraphicsCore | The Skia that `SKCanvasElement` and the drawing library draw with (`SKCanvas`, `SKSize`, `SKPoint`); the PlayTests decode their screenshots with it. It arrives with CodeBrix.Platform, and no project here names it | `Shared/Drawing/DrawingCanvas.cs`, `CodeBrixPlatform/tests/PainDiagram.PlayTests/` |
| CodeBrix.Platform Open Sans font | The bundled UI font, set both as the page `FontFamily` resource and as the platform default text font | `CodeBrixPlatform/PainDiagram.UI/App.xaml`, `CodeBrixPlatform/PainDiagram.UI/App.xaml.cs` |
| CodeBrix.Platform Skia runtime for each head | One backend package per head (Linux, Windows, macOS, framebuffer). Nothing else is added at head level | each head csproj under `CodeBrixPlatform/PainDiagram.*/` |
| CodeBrix.Platform WinUI support | Lets the native WinUI 3 head use the Simple MVVM toolkit and the shared view model | `PainDiagram.WinUI/PainDiagram.WinUI.csproj` |
| CodeBrix.Platform WPF support | The same for the native WPF head | `PainDiagram.Wpf/PainDiagram.Wpf.csproj` |
| CodeBrix.Android | The Android implementation of the same framework, with the Android form of the SkiaSharp views add-in; the Android head and `PainDiagram.Core.Android` reference these instead of the CodeBrix.Platform packages | `CodeBrixPlatform/PainDiagram.Android/PainDiagram.Android.csproj`, `CodeBrixPlatform/PainDiagram.Core/PainDiagram.Core.Android.csproj` |

Third-party libraries:

| Library | What it does in this application | Where |
| --- | --- | --- |
| Microsoft.Extensions.Hosting | Supplies `Host.CreateDefaultBuilder()`, which `HostHelper` hands to `SimpleServiceResolver` | `Shared/Helpers/HostHelper.cs`; referenced by `PainDiagram.Core`, `PainDiagram.WinUI`, `PainDiagram.Wpf` |
| Microsoft.Extensions.Logging.Console | The Debug-build console logging wired up in `App.InitializeLogging()` | `CodeBrixPlatform/PainDiagram.UI/App.xaml.cs` |
| SkiaSharp WPF views | Supplies `SKElement`, the base class `DrawingCanvas` resolves to on the native WPF head | `Shared/Drawing/DrawingCanvas.cs`, `PainDiagram.Wpf/PainDiagram.Wpf.csproj` |
| SkiaSharp WinUI views | Supplies `SKXamlCanvas` on the native WinUI 3 head | `PainDiagram.WinUI/PainDiagram.WinUI.csproj` |
| Windows App SDK and Windows SDK build tools | Required by the native WinUI 3 head and its MSIX packaging | `PainDiagram.WinUI/PainDiagram.WinUI.csproj` |

The exact package for each row is in the project file named in the "Where" column. The
CodeBrix packages follow the family's license-suffix naming convention, where the license
the package ships under is part of its identifier.

## Worth studying in this application

### One view model file, many heads

`Shared/ViewModels/MainViewModel.cs` holds every piece of state, every command and the
drawing session. It is not shipped as a library: `PainDiagram.Core` links it for the
Skia desktop heads and its Android twin for the Android head, and `PainDiagram.WinUI` and `PainDiagram.Wpf` link the same file directly, so
the identical source is compiled into an assembly per UI stack. Everything a head can do
that the view model cannot is expressed as a small interface the view model implements -
`IFileSaveBridge` and `ICanvasInvalidator`, both declared in the same file - and each
head's page assigns the delegate in one place. The only conditional compilation inside the
view model is a single `[Bindable]` attribute guarded by `HAS_CODEBRIX`, a symbol
`PainDiagram.Core` and the Skia desktop heads define (on Android the CodeBrix.Android package
defines it) and the native heads do not.

Read `Shared/ViewModels/MainViewModel.cs` first, then the `<Compile Include>` block in
`CodeBrixPlatform/PainDiagram.Core/PainDiagram.Core.csproj`, then the same block in
`PainDiagram.Wpf/PainDiagram.Wpf.csproj`. The sharp edge is that file-linked source
obliges every consuming assembly to supply what the source expects at run time - here, the
embedded body-map resource. See
[Run one view model on Skia heads and on native WinUI 3 WPF and MAUI heads](../BLUEPRINTS-AppStructureAndStartup.md#run-one-view-model-on-skia-heads-and-on-native-winui-3-wpf-and-maui-heads)
and
[Link shared source files into each head and select the stack with a symbol](../BLUEPRINTS-ProjectLayoutAndPackaging.md#link-shared-source-files-into-each-head-and-select-the-stack-with-a-symbol).

### The drawing session and its three highlighter layers

The view model creates the `DrawingSession` in its constructor, inside
`if (!IsDesignMode(true))` so a XAML designer that instantiates the class never builds one.
It adds the three layers once, by name and opaque RGB color, and exposes the session as a
read-only `Session` property that the page renders and feeds. The layer names are
`const string` fields used both as the lookup key into the session and as the value of the
bound `ActiveLayerName` property, so the two cannot drift apart, and `SetActiveLayer()`
only updates `ActiveLayerName` when `GetLayer()` actually returned a layer.

Selecting a symptom is therefore just a command that looks a layer up by name. The XAML
tints each button with the same hue at 40 percent alpha and says in a comment that this is
to match the on-canvas ink; the ink itself is drawn by the library from the opaque color
the view model passed. See
[Create a drawing session with named color layers](../BLUEPRINTS-GraphicsAndRendering.md#create-a-drawing-session-with-named-color-layers).

### Pointer input in, repaint requests out

Press, move, release and capture-lost are forwarded straight to the session, a few lines
each, and the pointer is captured while a stroke is in progress. The session decides
whether a press starts a stroke - `PointerPressed()` returns a bool - and tracks whether
one is in flight through `IsPointerActive`, so the view holds no drawing state and the
view model is not on the per-point path at all.

All of that wiring lives in one linked file,
`Shared/Drawing/DrawingCanvasBinder.cs`, so each page's entire contribution is
`DrawCanvas.BindToSession(() => ViewModel?.Session);` after `InitializeComponent()`. The
binder is an extension method on `DrawingCanvas` that takes a getter rather than a session,
so the canvas can be wired before the page's `DataContext` has arrived and keeps working
after the view model is disposed. Its branches are chosen by the same symbols that pick
the canvas base class. For painting, the Skia heads hand the getter to the canvas, whose
`RenderOverride()` renders the session, and the two native heads handle `PaintSurface`. For
input, it subscribes to pointer events and repaints on `SizeChanged` on the Skia and WinUI
heads, and uses `MouseDown`/`MouseMove`/`MouseUp`/`LostMouseCapture` and `CaptureMouse()` on
the WPF head, which repaints itself when it is resized.

Two details are worth copying. Every point is passed together with the current view size
from the canvas's `GetViewSize()`, which is how the session keeps strokes in its own logical
space rather than in device pixels; and capture-lost calls `PointerCanceled()`, or a stroke
would stay half open when the window deactivates mid-drag. Read
`Shared/Drawing/DrawingCanvasBinder.cs` and then any of the three code-behinds. See
[Forward pointer input from a canvas into a model](../BLUEPRINTS-ViewsAndControls.md#forward-pointer-input-from-a-canvas-into-a-model)
and
[Wire a control before the DataContext arrives by passing a getter](../BLUEPRINTS-ViewsAndControls.md#wire-a-control-before-the-datacontext-arrives-by-passing-a-getter).

Repaint requests travel the other way. The session raises `RedrawRequested` as strokes
arrive; the view model subscribes once, in its constructor, and forwards it to the
`InvalidateCanvas` delegate that
`ICanvasInvalidator` declares; the page assigns that delegate to a closure over its own
canvas when the `DataContext` arrives. There is no timer and no per-frame polling anywhere
in the application.

The second session event, `DrawingChanged`, is handled differently on purpose: it goes
through `InvokeOnMainThread()` because its handler writes the bound `HasDrawing` property,
and `HasDrawing` carries `[AffectsCommands(nameof(SaveCommand), nameof(ClearCommand))]`, so
that one assignment also re-evaluates two commands' `CanExecute`. The WPF head cannot
simply call `InvalidateVisual()` from wherever the event arrives - it checks
`Dispatcher.CheckAccess()` and marshals with `BeginInvoke()` - while the Skia and WinUI
pages assign the invalidate call directly. `InvalidateCanvas` is null until a page wires it
up, so the view model always calls it with `?.Invoke()`. See
[Let the page invalidate a canvas through a bridge interface](../BLUEPRINTS-PlatformServices.md#let-the-page-invalidate-a-canvas-through-a-bridge-interface)
and
[Set bound properties from a background thread with InvokeOnMainThread](../BLUEPRINTS-MVVM.md#set-bound-properties-from-a-background-thread-with-invokeonmainthread).

### Saving: one bridge delegate, three dialogs, one confirmation

`IFileSaveBridge` declares a single settable delegate,
`Func<string, Task<string>> PickSavePngPathAsync`, that takes a suggested file name and
returns the chosen path or null. The view model implements the interface itself; each page
assigns the delegate in its `DataContextChanged` handler, backed by that head's own picker.
`DoSave()` awaits the delegate, treats a null or blank result as a cancel, trims the path,
asks its own replace question through `ConfirmDialog()` when the file exists, sets `IsBusy`,
exports and writes the PNG, then offers to clear.

On the Skia heads the dialog itself is a service rather than page code.
`CodeBrixPlatform/PainDiagram.UI/Services/IFileSavePicker.cs` declares one method with the
same shape as the bridge delegate, `WinRtFileSavePicker` beside it builds and shows the
WinRT `FileSavePicker`, and `App`'s constructor registers the pair with
`SimpleServiceResolver`. The page's whole contribution is to resolve the service and hand
its `PickSavePngPathAsync` method group to the bridge property. A head that needed a
different dialog would register a different implementation and change no page code at all.

Three things about it repay reading. The `DataContextChanged` subscription is made before
`InitializeComponent()`, with a comment saying why: `InitializeComponent()` may be the call
that sets the `DataContext`, so a handler attached afterwards would never fire.
`WinRtFileSavePicker` needs `using System;` for the awaiter extension that makes the WinRT
picker awaitable, and carries a comment saying so, because the using looks unused and is
easy to remove by mistake. And `DoSave()` catches `NotSupportedException` separately,
reporting "File dialogs are not supported on this head" - that is the arm a head reaches
when its page did assign a delegate but the underlying dialog cannot run there. The `GetDefaultSavePath()` branch above
it runs only when `PickSavePngPathAsync` is still null, which is the case for a head that
deliberately leaves the delegate unset; the shared `MainPage` used by all the Skia desktop heads
and the Android head always sets it. On Android the same `WinRtFileSavePicker` shows the
system document picker; the path it returns is a working copy in the application's cache
folder, which is what the "Image saved" message shows, and the PNG written there is copied
to the document the user chose.

Read `Shared/ViewModels/MainViewModel.cs` (`DoSave()`), then
`CodeBrixPlatform/PainDiagram.UI/Views/MainPage.xaml.cs`, then
`CodeBrixPlatform/PainDiagram.UI/Services/WinRtFileSavePicker.cs`. See
[Save a file through a native dialog from the view model](../BLUEPRINTS-PlatformServices.md#save-a-file-through-a-native-dialog-from-the-view-model),
[Build a head's native picker behind a registered service](../BLUEPRINTS-PlatformServices.md#build-a-heads-native-picker-behind-a-registered-service)
and
[Confirm and inform from the view model with SimpleViewModel dialogs](../BLUEPRINTS-MVVM.md#confirm-and-inform-from-the-view-model-with-simpleviewmodel-dialogs).

### Making the application own the replace question

Because the view model asks "replace this file?" itself, every head suppresses its picker's
own prompt so the user sees the question once. The WPF head sets
`SaveFileDialog.OverwritePrompt = false`. The WinUI head cannot: the WinRT picker always
shows its confirmation and offers no way to turn it off, so
`PainDiagram.WinUI/Views/Win32SaveFileDialog.cs` wraps the Win32 common item dialog
instead, clears the `FOS_OVERWRITEPROMPT` option, adds `FOS_FORCEFILESYSTEM`, treats the
cancel HRESULT as a null result, and releases its COM objects and the display-name pointer
in `finally` blocks. Because that dialog needs a window handle, `App` exposes the main
window as a static `CurrentWindow` purely so the page can ask for its HWND.

The Skia heads keep the WinRT picker, in `WinRtFileSavePicker`, which creates an empty
placeholder file at a brand-new path. `Shared/Helpers/FileDialogHelper.RemoveEmptyPlaceholder()`
deletes that file - but only when it is genuinely zero length, so a real file with content is
never removed before the user has confirmed - and a failure to delete is deliberately ignored,
since the application's own prompt covers it. Read the class comment in
`Win32SaveFileDialog.cs` first; it records the whole reason. See
[Suppress a native save dialog overwrite prompt so the view model owns confirmation](../BLUEPRINTS-PlatformServices.md#suppress-a-native-save-dialog-overwrite-prompt-so-the-view-model-owns-confirmation)
and
[Clean up the path a file picker returns](../BLUEPRINTS-PlatformServices.md#clean-up-the-path-a-file-picker-returns).

### The body-map image, embedded once per assembly under one name

The view model loads the background with
`typeof(MainViewModel).Assembly.GetManifestResourceStream(BodyMapResourceName)`, which is a
different assembly on every head. That works because `PainDiagram.Core` and its Android twin,
`PainDiagram.WinUI` and `PainDiagram.Wpf` each declare an `EmbeddedResource` for
`Shared/Assets/body_map_master.png` with an explicit and identical `<LogicalName>`; without
it each project would derive its own resource name from its root namespace and link path
and only one head would find the image. The load failure path is non-fatal: it writes a
debug line and returns, leaving the session with no background rather than throwing during
construction, and the image reaches the session as a `byte[]`, so the same code works on a
head with no file system access to the asset. See
[Embed an asset with an explicit logical name and load it by reflection](../BLUEPRINTS-ProjectLayoutAndPackaging.md#embed-an-asset-with-an-explicit-logical-name-and-load-it-by-reflection).

### One canvas element name, a base class per UI stack

All three XAML files write `<drawing:DrawingCanvas x:Name="DrawCanvas" />`, but the Skia
heads need an `SKCanvasElement`, the WinUI head an `SKXamlCanvas` and the WPF head an
`SKElement`. `Shared/Drawing/DrawingCanvas.cs` resolves that with one linked file: a subclass
chosen by `HAS_CODEBRIXPLATFORM` and `HAS_WINUI`, plus `DrawCanvasHelper` extension
methods that hide the per-stack `Point` type behind `GetPointFromPosition()`.
`Shared/Drawing/DrawingCanvasBinder.cs` beside it uses the same symbols for the same reason,
because the base classes are painted differently and name their events differently too.

On the two native heads the subclass is empty. On the Skia heads it overrides
`RenderOverride()`, which receives the canvas of the window's own frame. That canvas is in
device-independent units, while a drawing session renders through a bitmap of the size it is told, so the override tells the session
the size in screen pixels and scales the canvas back by the same factor; without that the
drawing would be blurred on a scaled display. It passes `clearCanvas: false`, because the
canvas belongs to the window and the session's picture covers the whole area anyway.

The file declares its type in the drawing library's namespace even though it compiles into
the application assembly, which is what lets every head use one `xmlns` prefix - but the
XAML must still name the assembly the type ends up in: `assembly=PainDiagram.Core` on the
Skia heads, the head's own assembly on WPF. `PainDiagram.Core` and its Android twin are the
only projects that define `HAS_CODEBRIXPLATFORM`, and the native WPF head defines neither symbol, which is
the `#else` path; if you add a head, decide which symbol it defines before anything else.
See
[Select a canvas base class per head with conditional compilation](../BLUEPRINTS-ViewsAndControls.md#select-a-canvas-base-class-per-head-with-conditional-compilation)
and
[Link shared source files into each head and select the stack with a symbol](../BLUEPRINTS-ProjectLayoutAndPackaging.md#link-shared-source-files-into-each-head-and-select-the-stack-with-a-symbol).

### The shared XAML project, the Core library and the page markup

`CodeBrixPlatform/PainDiagram.UI` is a shared project - a `.shproj` and a `.projitems` -
holding only `App.xaml`, `Views/MainPage.xaml` and their code-behind. Every Skia head
imports the `.projitems`, so the pages are compiled into the head assembly where the XAML
build targets can see them, and every head csproj carries both the `Page` glob and the
matching `<None Remove>` line or those `.xaml` files are not compiled as pages at all.
`PainDiagram.Core` is an ordinary library that links the `Shared/` source, embeds the body
map and carries every package reference beyond the head's own backend.

The namespace arrangement is the part to get right. `PainDiagram.Core` sets
`<RootNamespace>PainDiagram</RootNamespace>` explicitly so the linked source keeps the
namespace the XAML expects; the shared project's `Import_RootNamespace` is a different
value and does not change it; and the shared XAML declares `x:Class="PainDiagram.App"` and
`x:Class="PainDiagram.Views.MainPage"` - the application namespace, not the shared
project's name. Read `PainDiagram.UI.projitems`, then `PainDiagram.Core.csproj`, then any
head csproj. See
[Share App xaml and the views across heads with a shared project](../BLUEPRINTS-ProjectLayoutAndPackaging.md#share-app-xaml-and-the-views-across-heads-with-a-shared-project)
and
[Set the Core library root namespace to the application namespace](../BLUEPRINTS-ProjectLayoutAndPackaging.md#set-the-core-library-root-namespace-to-the-application-namespace).

`CodeBrixPlatform/PainDiagram.UI/Views/MainPage.xaml` declares the CodeBrix.Platform
namespaces explicitly with `clr-namespace:...;assembly=...` and binds with `{d:Binding ...}`,
where `d` is the platform's data namespace; the view model is instantiated by the XAML as the
page's `DataContext`. Both the view model and the canvas come from `assembly=PainDiagram.Core`
even though the page itself compiles into the head assembly.

The WinUI and WPF pages are near-identical markup using their own stack's plain `{Binding}`.
`Style="{ThemeResource AccentButtonStyle}"` on the Save button works on the Skia and WinUI
heads; the WPF window uses a plain button instead. Only the shared page is compiled by more
than one project - the other two belong to their own UI stack. See
[Declare a Skia page and bind with the platform Binding markup extension](../BLUEPRINTS-ViewsAndControls.md#declare-a-skia-page-and-bind-with-the-platform-binding-markup-extension).

### Startup: host builder, service resolver, design mode, font, logging

A head is `Program.cs` plus one runtime package, and contains no application logic: it calls
`App.InitializeLogging()`, then `CodeBrixPlatformHostBuilder.Create().App(() => new App())`,
the backend `Use...()` call, `Build()` and `Run()`. `[STAThread]` is on `Main()` in every
head, including the Linux ones.

`App`'s constructor sets the platform's default text font family to the bundled Open Sans
file, creates the service resolver from `HostHelper.GetHost()`, registering the one service
this head has - `IFileSavePicker`, as a singleton - and calls
`SimpleViewModel.SetIsDesignMode(false)` before `InitializeComponent()` - it has to run
before any view model is constructed, and the page's `DataContext` is created by the XAML.
All three `App` classes, Skia, WinUI and WPF, make those same two Simple toolkit calls,
which is why `HostHelper.cs` is linked into all three assemblies; the native heads build
their save dialog in their own page instead, so their registration callbacks are empty and
say so in a comment, and the WPF one has no `InitializeComponent()` call of its own, leaving
the two calls as its entire constructor.

`App.xaml` also declares a `FontFamily` resource keyed `OpenSansFont` that the page binds
its own `FontFamily` to, and its comment records the gotcha: merging the font package's
`Fonts.xaml` dictionary does not work on Skia targets, so reference the `.ttf` by its
`ms-appx:///` path instead. Because that resource lives in the shared `App.xaml`, the two
native heads - which have their own `App.xaml` - do not get it. `InitializeLogging()` is
entirely inside `#if DEBUG`, and its adapter call is separately guarded by `HAS_CODEBRIX`
so the same method body can be linked into a project that does not define it. See
[Start each head from a Program Main and pick the platform backend](../BLUEPRINTS-AppStructureAndStartup.md#start-each-head-from-a-program-main-and-pick-the-platform-backend),
[Bootstrap the application in the App constructor](../BLUEPRINTS-AppStructureAndStartup.md#bootstrap-the-application-in-the-app-constructor),
[Supply a generic host builder to SimpleServiceResolver](../BLUEPRINTS-AppStructureAndStartup.md#supply-a-generic-host-builder-to-simpleserviceresolver),
[Set a bundled font as the default text font and register script fallbacks](../BLUEPRINTS-AppStructureAndStartup.md#set-a-bundled-font-as-the-default-text-font-and-register-script-fallbacks)
and
[Turn on console logging only in Debug builds](../BLUEPRINTS-AppStructureAndStartup.md#turn-on-console-logging-only-in-debug-builds).

### Commands, enablement and the check-mark captions

The commands are lazily created `SimpleCommand` fields. `SaveCommand` and `ClearCommand`
are built from a `CanExecute` predicate and an async handler; the three layer-selection
commands have no meaningful predicate and are built from the handler alone, with
synchronous bodies in an async-shaped signature that end `return Task.CompletedTask;`. Both
guarded handlers re-check their predicate on entry as a cheap guard against a stale
invocation, even though the framework checks `CanExecute` too.

Enablement is declarative: `HasDrawing` and `IsBusy` carry
`[AffectsCommands(nameof(SaveCommand), nameof(ClearCommand))]`, so setting either one
refreshes both buttons with no manual `RaiseCanExecuteChanged()` call, and `IsBusy` is set
around the export and reset in a `finally` so the buttons disable themselves while it runs.
The active-symptom indicator works the same way without a converter: `ActiveLayerName` is a
private-set property whose setter notifies three computed caption properties, and the XAML
binds each button's `Content` to one of them. All of these properties use the C# `field`
keyword with `SetProperty(ref field, value)`, so there are no backing fields to declare, and
`ActiveLayerName`'s initializer sets the first caption without running the setter body. See
[Write bound properties and commands the family way](../BLUEPRINTS-MVVM.md#write-bound-properties-and-commands-the-family-way)
and
[Show selection state in button captions from computed properties](../BLUEPRINTS-MVVM.md#show-selection-state-in-button-captions-from-computed-properties).

### Dialogs, the XAML root, and disposal

`SimpleViewModel` supplies awaitable `ConfirmDialog()` and `ShowError()` helpers, so
`DoClear()` and `DoSave()` await a yes/no answer inline without referencing a dialog
control. `DoClear()` only asks when there is more than a stroke or two on the canvas, a
deliberate choice so clearing a nearly empty drawing is not annoying. The page's only
contribution is handing the view model a way to reach the XAML root, and it passes a lambda
rather than the root itself, in the same `DataContextChanged` handler that wires the other
bridges, because the page's `XamlRoot` is usually still null when the `DataContext` is first
set. The native WPF head does not do this at all - WPF has no `XamlRoot` - and its dialogs
still work, so the shared view model must not assume the getter was supplied.

`Dispose()` disposes and nulls every lazily created command, nulls both bridge delegates so
the view model no longer references the page, disposes the session and calls
`base.Dispose()` last. `_session` is a field rather than a get-only property precisely so it
can be nulled there; the public `Session` property returns it, so every consumer's
null-conditional access keeps working after disposal. See
[Give the view model a XamlRoot so its dialogs can show](../BLUEPRINTS-PlatformServices.md#give-the-view-model-a-xamlroot-so-its-dialogs-can-show)
and
[Dispose a view model its commands and its bridge delegates](../BLUEPRINTS-MVVM.md#dispose-a-view-model-its-commands-and-its-bridge-delegates).

### Build details that only bite once

`PainDiagram.Windows` is the only Skia head that sets a `RootNamespace`, one that ends in
`WindowsHead`. With the default, the code generated for the XAML would create a namespace
`PainDiagram.Windows`, and `Windows.UI` in the application's own code would then mean that
one; the comment in the project file says so.

The native WPF head
must carry a Windows platform version in its TFM because the SkiaSharp WPF views package
only ships assets for that platform. It sets `EnableWindowsTargeting` so it
still builds on a Linux or macOS host, and it rewrites its own
`RootNamespace` by stripping `.Wpf` from the project name, so its linked shared source lands
in the namespace the XAML expects. See
[Let a Windows-targeting head build inside a cross-platform solution](../BLUEPRINTS-ProjectLayoutAndPackaging.md#let-a-windows-targeting-head-build-inside-a-cross-platform-solution),
[Restrict the solution platforms to what a WinUI head declares](../BLUEPRINTS-ProjectLayoutAndPackaging.md#restrict-the-solution-platforms-to-what-a-winui-head-declares)
and
[Ship a separate solution where some heads cannot build everywhere](../BLUEPRINTS-ProjectLayoutAndPackaging.md#ship-a-separate-solution-where-some-heads-cannot-build-everywhere).

## Third-party content

`THIRD-PARTY-NOTICES.txt` in this folder records the provenance of the bundled body-map
image, `Shared/Assets/body_map_master.png`: it is the author's own original work rather
than third-party content, and it is provided under this repository's license. The same file
states the repository's rule for code, namely that third-party code arrives as NuGet
packages that carry their own licenses and their own notices, so those are not reproduced
here, and it names the third-party libraries the Android head brings into the Android
application package. There are no `LICENSE_*.txt` files in this folder.

## License

PainDiagram is licensed under the Apache License, Version 2.0, see [../LICENSE](../LICENSE).

Copyright (c) 2026 Jeremy Ellis and contributors
