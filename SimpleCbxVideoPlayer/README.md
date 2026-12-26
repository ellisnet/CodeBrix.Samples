# SimpleCbxVideoPlayer

SimpleCbxVideoPlayer is a one-page video player, for the desktop and Android, that grades the picture
while it plays. The window holds
two drop-downs along the top - which clip to play, and which render path to compose it on - a black picture
area (with a checkerboard behind any clip whose picture is transparent), a lookup-table panel down the
right-hand side, a transport strip with Play, Pause, Stop, a scrub bar
and a clock, and a status line along the bottom. The clips and the color lookup tables are carried by the
application itself and copied to the folder it runs from, so it has something real to open the moment it
starts. Ticking tables in the panel and pressing Play applies them to the picture as one composed grade,
and a Bake button writes that same grade out as a single `.cube` file wherever you choose to put it.

The clips come in five containers: standard Matroska and WebM, CodeBrix Video Mode1 and Mode2 (`.cbv`), and
CodeBrix Video Mode3 (`.cbvmaster`) - the bespoke container's master form, with lossless FLAC sound and, in
two of its clips, an alpha plane that gives the picture real transparency.

It is this repository's reference for three things working together: demultiplexing a container and pacing
decoded frames to a clock with CodeBrix.VideoPlayback, composing those frames onto a Skia canvas the
application owns with CodeBrix.VideoPlayback.GraphicsCore, and handing that presenter the graphics context the
window itself is drawn with, so that a shader-based color grade is possible at all. It is also a worked
example of a sample that ships its own data: the clip corpus and the lookup tables are ordinary content items,
copied to the output folder and read from beside the executable.

## What this sample shows a CodeBrix.Platform developer

- Register the decoders a playback library deliberately does not reference itself, once per process, from
  one small static helper the view model calls at start-up:
  [Turn on extra media codecs once at startup](../BLUEPRINTS-AppStructureAndStartup.md#turn-on-extra-media-codecs-once-at-startup).
- Offer the graphics path, in the paint or off the user-interface thread, the processor path and "graphics or
  nothing" in one drop-down, on one canvas, and
  report which one is running rather than which one was asked for:
  [Offer a CPU fallback for a GPU rendering path behind one switch](../BLUEPRINTS-GraphicsAndRendering.md#offer-a-cpu-fallback-for-a-gpu-rendering-path-behind-one-switch).
- Let the page repaint a canvas the view model knows nothing about, by handing down one invalidate
  delegate that marshals to the user-interface thread:
  [Let the page invalidate a canvas through a bridge interface](../BLUEPRINTS-PlatformServices.md#let-the-page-invalidate-a-canvas-through-a-bridge-interface).
- Ask the platform's own save dialog where a generated file should go, and treat a cancel as a decision
  rather than a failure:
  [Save a file through a native dialog from the view model](../BLUEPRINTS-PlatformServices.md#save-a-file-through-a-native-dialog-from-the-view-model).
- Clear the empty placeholder a picker leaves behind at a brand-new name, so a write that fails leaves
  nothing that looks like a result:
  [Clean up the path a file picker returns](../BLUEPRINTS-PlatformServices.md#clean-up-the-path-a-file-picker-returns).
- Declare a Skia page's namespaces and bind every value with the platform's own binding markup extension:
  [Declare a Skia page and bind with the platform Binding markup extension](../BLUEPRINTS-ViewsAndControls.md#declare-a-skia-page-and-bind-with-the-platform-binding-markup-extension).
- Keep a panel's whole enablement matrix - transport state against render path - in a static class of pure
  functions, so it can be tested without a window:
  [Keep view model rules in a plain class so they can be tested](../BLUEPRINTS-Testing.md#keep-view-model-rules-in-a-plain-class-so-they-can-be-tested).
- Notify a `double` bindable property by hand, because `SetProperty` has no overload for a value type:
  [Notify a value typed bindable property by hand](../BLUEPRINTS-MVVM.md#notify-a-value-typed-bindable-property-by-hand).
- Guard a two-way bound scrub bar with a suppression flag, so the clock moving it is not read as a person
  dragging it:
  [Stop a two way bound selection from commanding the control back](../BLUEPRINTS-MVVM.md#stop-a-two-way-bound-selection-from-commanding-the-control-back).
- Take events raised on a decoding thread and set bound state from them safely:
  [Set bound properties from a background thread with InvokeOnMainThread](../BLUEPRINTS-MVVM.md#set-bound-properties-from-a-background-thread-with-invokeonmainthread).
- Report a library's own failure message word for word in a status line instead of throwing or opening a
  dialog:
  [Report a failure as status text instead of throwing](../BLUEPRINTS-MVVM.md#report-a-failure-as-status-text-instead-of-throwing).
- Show a note only while there is something to say, from a computed `Visibility` property:
  [Show and hide panes with computed Visibility properties](../BLUEPRINTS-MVVM.md#show-and-hide-panes-with-computed-visibility-properties)
  and
  [Show a panel only when the last operation left something to say](../BLUEPRINTS-ViewsAndControls.md#show-a-panel-only-when-the-last-operation-left-something-to-say).
- Declare bound properties and lazily created `SimpleCommand` commands the family way:
  [Write bound properties and commands the family way](../BLUEPRINTS-MVVM.md#write-bound-properties-and-commands-the-family-way).
- Guard the view model constructor for the XAML designer, and turn design mode off at start-up:
  [Guard a view model constructor for the XAML designer](../BLUEPRINTS-MVVM.md#guard-a-view-model-constructor-for-the-xaml-designer).
- Hand the view model a `XamlRoot` getter in the same handler that wires the bridges:
  [Give the view model a XamlRoot so its dialogs can show](../BLUEPRINTS-PlatformServices.md#give-the-view-model-a-xamlroot-so-its-dialogs-can-show).
- Keep every head's `Program.Main` to the same handful of lines, differing only in the call that names the
  platform:
  [Start each head from a Program Main and pick the platform backend](../BLUEPRINTS-AppStructureAndStartup.md#start-each-head-from-a-program-main-and-pick-the-platform-backend).
- Do the startup jobs in the `App` constructor in the order that matters:
  [Bootstrap the application in the App constructor](../BLUEPRINTS-AppStructureAndStartup.md#bootstrap-the-application-in-the-app-constructor)
  and
  [Create the main window and navigate to the first page](../BLUEPRINTS-AppStructureAndStartup.md#create-the-main-window-and-navigate-to-the-first-page).
- Give `SimpleServiceResolver` a generic host builder from one helper compiled once in the Core library:
  [Supply a generic host builder to SimpleServiceResolver](../BLUEPRINTS-AppStructureAndStartup.md#supply-a-generic-host-builder-to-simpleserviceresolver).
- Make a bundled font the default for every head and register the fallbacks a missing glyph needs:
  [Set a bundled font as the default text font and register script fallbacks](../BLUEPRINTS-AppStructureAndStartup.md#set-a-bundled-font-as-the-default-text-font-and-register-script-fallbacks).
- Install a console logger factory only in Debug builds:
  [Turn on console logging only in Debug builds](../BLUEPRINTS-AppStructureAndStartup.md#turn-on-console-logging-only-in-debug-builds).
- Carry every shared package in one Core library and give each head exactly one platform runtime package:
  [Carry every package in one Core library and give each head exactly one runtime package](../BLUEPRINTS-ProjectLayoutAndPackaging.md#carry-every-package-in-one-core-library-and-give-each-head-exactly-one-runtime-package).
- Know what a package brings in transitively, and still name what you actually depend on:
  [Know what a transitive package brings and name what you depend on](../BLUEPRINTS-ProjectLayoutAndPackaging.md#know-what-a-transitive-package-brings-and-name-what-you-depend-on).
- Organize an application as a shared UI project, a Core project, libraries under `src/libs` and mirrored
  test projects under `tests/libs`:
  [Organize an application as src libs plus tests libs around a shared UI project](../BLUEPRINTS-ProjectLayoutAndPackaging.md#organize-an-application-as-src-libs-plus-tests-libs-around-a-shared-ui-project)
  and
  [Share App xaml and the views across heads with a shared project](../BLUEPRINTS-ProjectLayoutAndPackaging.md#share-app-xaml-and-the-views-across-heads-with-a-shared-project).
- Set the Core library's root namespace to the application namespace, and reach the view models from shared
  XAML with an assembly-qualified `clr-namespace`:
  [Set the Core library root namespace to the application namespace](../BLUEPRINTS-ProjectLayoutAndPackaging.md#set-the-core-library-root-namespace-to-the-application-namespace).
- Record bundled content - media, data files, their licenses - in a notices file that separates what is
  bundled from what merely arrives as a package:
  [Record bundled third-party content in a notices file](../BLUEPRINTS-ProjectLayoutAndPackaging.md#record-bundled-third-party-content-in-a-notices-file).
- Read a data file from beside the binary rather than from a path the build happened to know:
  [Read a committed fixture from beside the test binary](../BLUEPRINTS-Testing.md#read-a-committed-fixture-from-beside-the-test-binary).
- Give the test project the native packages a head would have supplied, so tests that build a real
  presenter can run:
  [Add the native assets a head would have supplied](../BLUEPRINTS-Testing.md#add-the-native-assets-a-head-would-have-supplied).
- Set up an xUnit v3 test project the family's runner actually discovers, and expose only the internals its
  own test assembly needs:
  [Set up an xUnit v3 test project for a CodeBrix library](../BLUEPRINTS-Testing.md#set-up-an-xunit-v3-test-project-for-a-codebrix-library)
  and
  [Expose library internals to its test project](../BLUEPRINTS-Testing.md#expose-library-internals-to-its-test-project).
- Compare two rendered frames channel by channel with a tolerance, and say which pixel differed and by how
  much:
  [Compare rendered images pixel by pixel](../BLUEPRINTS-Testing.md#compare-rendered-images-pixel-by-pixel).
- Drive the whole application - a real head, a real canvas, a real decode - from a script that reports
  machine-readable lines and exits with a status:
  [Drive a scripted end-to-end run of the whole application](../BLUEPRINTS-Testing.md#drive-a-scripted-end-to-end-run-of-the-whole-application).
- Give a library the window's graphics context in the one place it may be read - inside the paint - on every
  paint, because it can change, and let the library treat the repeated call as free:
  [Hand a video presenter the window's graphics context on every paint](../BLUEPRINTS-GraphicsAndRendering.md#hand-a-video-presenter-the-windows-graphics-context-on-every-paint).
- Stop what uses the graphics context on another thread before the device behind it goes away, and once more
  when the element leaves its window:
  [Let go of the graphics context before its device goes away](../BLUEPRINTS-GraphicsAndRendering.md#let-go-of-the-graphics-context-before-its-device-goes-away).
- Reduce an expensive effect chain to a signature string so it is rebuilt when the selection really moved
  and not on every repaint:
  [Rebuild an expensive effect chain only when its signature changes](../BLUEPRINTS-GraphicsAndRendering.md#rebuild-an-expensive-effect-chain-only-when-its-signature-changes).
- Let a command ask for the composed picture and have the next paint hand it back, with a deadline in
  case no paint ever comes:
  [Deliver a frame capture from inside the paint handler to the command that asked for it](../BLUEPRINTS-GraphicsAndRendering.md#deliver-a-frame-capture-from-inside-the-paint-handler-to-the-command-that-asked-for-it).
- Compose a stack of color lookup tables into one portable file, independently of anything that happens
  to be playing:
  [Compose a chain of color lookup tables and write it back out as one file](../BLUEPRINTS-MediaAndVision.md#compose-a-chain-of-color-lookup-tables-and-write-it-back-out-as-one-file).
- Carry a data corpus as ordinary content on the Core library and resolve it beside the running
  executable, with the test project linking the same files:
  [Ship a data corpus as content items and find it under the application base directory](../BLUEPRINTS-ProjectLayoutAndPackaging.md#ship-a-data-corpus-as-content-items-and-find-it-under-the-application-base-directory).
- Decide what a folder offers with a rule and a reasoned exclusion list rather than a list of names in
  the code:
  [Offer a data folder by rule rather than by a hard-coded list](../BLUEPRINTS-DocumentsAndData.md#offer-a-data-folder-by-rule-rather-than-by-a-hard-coded-list).
- Make the hop to the UI thread certain before showing a picker, and hand the chosen path back to the
  awaiting command:
  [Marshal a save dialog onto the UI thread from a command handler](../BLUEPRINTS-PlatformServices.md#marshal-a-save-dialog-onto-the-ui-thread-from-a-command-handler).

## Building, running and testing

There are two solutions, and both open on Linux, macOS and Windows, because every desktop head targets plain
.NET and the Android head needs nothing beyond the android workload and the Android SDK:

| Solution | Holds | Needs |
| --- | --- | --- |
| `SimpleCbxVideoPlayer.slnx` | The shared UI project, the Core project, the desktop heads, the playback library under a `Libraries` solution folder and the test projects under a `Tests` solution folder | The plain .NET 10 SDK |
| `SimpleCbxVideoPlayer.WithAndroid.slnx` | Everything in `SimpleCbxVideoPlayer.slnx`, plus the Android head and the `.Android.csproj` twins of Core and the playback library | The .NET Android workload and the Android SDK as well |

Open `SimpleCbxVideoPlayer.slnx` if you only have the .NET 10 SDK; open
`SimpleCbxVideoPlayer.WithAndroid.slnx` to also get the Android head.

> **The Android projects are disabled for now.** The Android head, `SimpleCbxVideoPlayer.Core.Android.csproj` and
> `SimpleCbxVideoPlayer.SkiaVideo.Android.csproj` still build on SkiaSharp-based packages, while the source they
> share with the desktop projects has moved to CodeBrix.GraphicsCore. Their files stay in the repository and their
> entries in `SimpleCbxVideoPlayer.WithAndroid.slnx` are commented out, to be brought back when their packages
> move. What this document says about Android describes those projects as they are when enabled.

| Head project | Platform |
| --- | --- |
| `src/SimpleCbxVideoPlayer.Linux` | Linux, in an X11 or a Wayland session |
| `src/SimpleCbxVideoPlayer.LinuxFrameBuffer` | Linux, framebuffer (no display server) |
| `src/SimpleCbxVideoPlayer.MacOS` | macOS |
| `src/SimpleCbxVideoPlayer.Windows` | Windows |
| `src/SimpleCbxVideoPlayer.Android` | Android phones, tablets and Android laptops |

Every desktop head targets `net10.0`, so the solution restores and builds on Linux, macOS and Windows alike;
each head runs on its own system only. The Linux head is one program for both kinds of session: a Wayland client
in a Wayland session and an X11 client in an X11 session. The Android head targets `net11.0-android37.1`,
builds on any of the three operating systems, and
runs on Android 13 (API level 33) and later. `SimpleCbxVideoPlayer.Core` and the playback library each have
two project files in one folder that compile the same sources, so a single change to either reaches every
head.

Prerequisites:

- The .NET 10 SDK. That alone builds `SimpleCbxVideoPlayer.slnx`, every desktop head and every test
  project.
- For `SimpleCbxVideoPlayer.WithAndroid.slnx` and the Android head only, the `android` workload
  (`dotnet workload install android`) and the Android SDK; to run the Android head, an Android device or
  emulator reachable with `adb`.
- All CodeBrix packages come from NuGet. No CodeBrix library is referenced as a source project, so this
  folder builds on its own.
- A graphics device for the color grade. The picture plays either way, but the lookup tables are applied
  on the graphics path only, and the application says so in its status line and greys the panel out when it
  has settled on the processor path.
- A sound device for the soundtrack. Every clip carries one; the transport works without one, and the
  scripted mode can switch the soundtrack off entirely.
- Nothing to download and nothing to supply. The clips and the lookup tables are carried in
  `src/SimpleCbxVideoPlayer.Core/Assets/` and copied to each desktop head's output folder by the build; the
  Android head packs the same folder into its application package instead.

Build and run one head from this folder:

```text
dotnet build SimpleCbxVideoPlayer.slnx
dotnet run --project src/SimpleCbxVideoPlayer.Linux
dotnet run --project src/SimpleCbxVideoPlayer.LinuxFrameBuffer
dotnet run --project src/SimpleCbxVideoPlayer.MacOS
dotnet run --project src/SimpleCbxVideoPlayer.Windows
```

The frame-buffer head wants a text console rather than a desktop session, and it draws on the processor, so
the lookup tables are off there. To see the same on a desktop head, run it with `CODEBRIX_RENDERER=software` in
the environment. Console logging is compiled in
only for Debug builds, so a Release run is silent.

Build the Android head, and install it on a device or emulator. The install target needs the device's
runtime identifier on the command line - `android-arm64` for most phones and tablets, `android-x64` for an
emulator or an x86-64 Android laptop - and it works per project, not on the solution. Add
`-p:AdbTarget="-s <serial>"` when more than one device is attached:

```text
dotnet build src/SimpleCbxVideoPlayer.Android/SimpleCbxVideoPlayer.Android.csproj -c Release
dotnet build src/SimpleCbxVideoPlayer.Android/SimpleCbxVideoPlayer.Android.csproj -c Debug -t:Install -p:RuntimeIdentifier=android-x64
dotnet build src/SimpleCbxVideoPlayer.Android/SimpleCbxVideoPlayer.Android.csproj -c Release -t:Install -p:RuntimeIdentifier=android-arm64
```

A Release build is trimmed and produces an installable `.apk` under
`src/SimpleCbxVideoPlayer.Android/bin/Release/net11.0-android37.1/`; it is large, because it carries the
whole clip corpus. A Debug build installs with fast deployment, so install it with the `Install` target
rather than copying its `.apk` to the device. The Android package name is
`com.codebrix.samples.simplecbxvideoplayer`. The Android head logs to logcat rather than to a console.

The application also has a scripted mode that opens the real window on the real head, plays a chosen clip,
captures one composed frame, optionally bakes and re-applies the grade, prints a line per step and leaves
with an exit code. It is the application's own end-to-end check and it is maintainer material rather than a
feature; the code is `Diagnostics/SmokeOptions.cs` in the playback library and the smoke region at the foot
of `src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs`.

The library's test project uses xUnit v3 with SilverAssertions, builds as `Exe` and sets
`UseMicrosoftTestingPlatformRunner`, so the test assembly is a self-executing binary. Name the project to run
with `--project`; running the produced executable directly works too:

```text
dotnet test --project tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/SimpleCbxVideoPlayer.SkiaVideo.Tests.csproj
./tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/bin/Debug/net10.0/SimpleCbxVideoPlayer.SkiaVideo.Tests
```

What the test projects need:

| Test project | Covers | Needs |
| --- | --- | --- |
| `tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests` | Decoder registration, the transport controller (including opening a real Mode3 master and drawing it, checkerboard and all, into an off-screen bitmap), the transparency checkerboard, chain composition and change detection, the panel's enablement rules, the catalog and corpus scans against the real bundled files, the scripted-run command-line parser, the bake file-name rule, and the frame comparer | The native CodeBrix.GraphicsCore libraries, referenced by the test project because the render-path tests build a real presenter; the bundled corpus, linked into the test output so the catalog tests read the same files the application does. No window, no graphics device and no sound device |
| `tests/SimpleCbxVideoPlayer.PlayTests` | The real page and view model driven through CodeBrix.Platform.PlayTest: the corpus line, the render path settling on the processor, the GPU-only failure message, the disabled lookup-table panel, Play, Pause, Stop, seeking, clip changes, the end of a clip, every container, drawn frames, a transparent master drawn over the checkerboard in both orientations, portrait layout and theme - see its README | The bundled 720p clips and the two HD transparent masters. No window and no graphics device; a sound device plays the soundtracks when there is one |

## How the projects and folders are organized

```text
SimpleCbxVideoPlayer/
  SimpleCbxVideoPlayer.slnx             UI, Core, the desktop heads, the library, the test projects
  SimpleCbxVideoPlayer.WithAndroid.slnx The same plus the Android head and both .Android.csproj twins (commented out for now); needs the android workload
  THIRD-PARTY-NOTICES.txt               The bundled clips and lookup tables, and the licenses they carry
  src/
    SimpleCbxVideoPlayer.UI/            Shared items project (.shproj + .projitems): the XAML every head compiles
      App.xaml                          Merged WinUI resources and the Roboto FontFamily resource
      App.xaml.cs                       Bootstrap: default font, font fallbacks, service resolver, design mode, window, logging
      Views/MainPage.xaml               The whole UI: two drop-downs, the video canvas, the lookup-table panel, the transport
      Views/MainPage.xaml.cs            Code-behind: paints the canvas, reports what it is drawn on, shows the save dialog
    SimpleCbxVideoPlayer.Core/          The library every head references; carries the shared packages
      SimpleCbxVideoPlayer.Core.csproj  net10.0, for the desktop heads and the PlayTests
      SimpleCbxVideoPlayer.Core.Android.csproj  The Android twin: same sources, own obj.android/ and bin.android/
      Helpers/HostHelper.cs             The host-builder provider SimpleServiceResolver builds its container from
      InternalsVisibleTo.cs             Lets the PlayTests read the view model's player
      Video/VideoCanvas.cs              The SKCanvasElement the video is drawn on, which hands the page the graphics context
      ViewModels/MainViewModel.cs       All application logic: corpus, transport, render path, chain, bake, scripted run
      ViewModels/LutListItem.cs         One row of the lookup-table panel: tick box, titles, percentage box
      ViewModels/RenderPathChoice.cs    One entry of the render-path drop-down
      ViewModels/VideoListItem.cs       One entry of the clip drop-down
      Assets/authoring/                 The clip corpus, copied to every head's output folder
      Assets/LUTs/                      The color lookup tables, their license texts and their manifest
    SimpleCbxVideoPlayer.Linux/         Head: Program.cs plus a csproj with one runtime package; X11 and Wayland
    SimpleCbxVideoPlayer.LinuxFrameBuffer/  Head: Program.cs plus a csproj with one runtime package
    SimpleCbxVideoPlayer.MacOS/         Head: Program.cs plus a csproj with one runtime package
    SimpleCbxVideoPlayer.Windows/       Same, plus a root namespace of its own
    SimpleCbxVideoPlayer.Android/       Head: the Android application and activity, the manifest, one runtime
                                        package, and the corpus packed as Android assets
    libs/
      SimpleCbxVideoPlayer.SkiaVideo/   The seam: the only library that names the video packages
        SimpleCbxVideoPlayer.SkiaVideo.csproj  net10.0, for Core and the library's tests
        SimpleCbxVideoPlayer.SkiaVideo.Android.csproj  The Android twin: same sources, own obj.android/ and bin.android/
        SkiaVideoRuntime.cs             Registers the AV1 and Opus decoders and the .cube reader, once per process
        VideoPlaybackController.cs      Open, play, pause, stop, seek, draw, take a context, apply a chain, bake it
        Assets/                         SampleAssets, the clip corpus scan, the lookup-table catalog
        Effects/                        A chain entry, the chain and its change detection, the effect factory
        Playback/                       Transport and render-path types, the panel policy, the bake naming rule
        Diagnostics/                    The scripted-run options, the frame comparer and its result
  tests/
    SimpleCbxVideoPlayer.PlayTests/     PlayTest UI tests of the shared page and view model
    libs/
      SimpleCbxVideoPlayer.SkiaVideo.Tests/   Mirrors src/libs/SimpleCbxVideoPlayer.SkiaVideo
```

Dependency direction is strictly one way. Each head project references `SimpleCbxVideoPlayer.Core` - a
desktop head `SimpleCbxVideoPlayer.Core.csproj`, the Android head `SimpleCbxVideoPlayer.Core.Android.csproj` -
and file-links the shared UI through an `Import` of `SimpleCbxVideoPlayer.UI.projitems`, so `App.xaml`,
`App.xaml.cs`, `MainPage.xaml` and `MainPage.xaml.cs` are compiled into every head rather than into a
library. That is why each head csproj repeats the `<Page Include="**\*.xaml" />` plus
`<None Remove="**\*.xaml" />` pair. `SimpleCbxVideoPlayer.Core` project-references the one library, carries
the platform and font packages, and owns the `Assets` folder; everything the heads share arrives
transitively through it. The library references nothing in the application and names every video package
itself, which is what makes it the seam.

Core and `SimpleCbxVideoPlayer.SkiaVideo` each have two project files side by side in their folder: `X.csproj`
targets `net10.0` and serves the desktop heads and the tests, and `X.Android.csproj` targets
`net11.0-android37.1` and serves the Android head. The Android twin compiles the same source files under the
same assembly name and root namespace, and keeps its build output in its own `obj.android/` and
`bin.android/` folders. `SimpleCbxVideoPlayer.Core.csproj` references the CodeBrix.Platform packages and
`SimpleCbxVideoPlayer.Core.Android.csproj` their CodeBrix.Android counterparts, together with the library's
Android twin. The two playback library projects name the same decoder packages. They differ in the presenter -
the Android twin still names the SkiaSharp-based one, which is why it is disabled - and in the sound device:
`SimpleCbxVideoPlayer.SkiaVideo.csproj` references CodeBrix.Audio, whose native backends
play on Linux, macOS and Windows, and `SimpleCbxVideoPlayer.SkiaVideo.Android.csproj` references
CodeBrix.Audio.Android, which `MainApplication` in the Android head initialises at start-up. Because each of
those folders holds two project files, a bare `dotnet build` there is ambiguous: build a solution, or name the
project file. The Android head adds no code of its own beyond its application and activity classes;
`App.xaml`, `MainPage.xaml` and the view model run unchanged.

## CodeBrix libraries and add-ins used

| Library or add-in | What it does in this application | Where |
| --- | --- | --- |
| CodeBrix.Platform | The XAML framework: `Application`, `Window`, `Frame`, `Page`, the controls on the page, the binding markup extension, `FeatureConfiguration.Font`, `SKCanvasElement`, the canvas the video is drawn on, which hands out the graphics context of the window, and the "Simple" toolkit (`SimpleViewModel`, `SimpleCommand`, `SimpleServiceResolver`, `IHostBuilderProvider`, `IXamlRootGetter`, `InvokeOnMainThread`) | `src/SimpleCbxVideoPlayer.Core/SimpleCbxVideoPlayer.Core.csproj`; used throughout `src/SimpleCbxVideoPlayer.UI/` and `src/SimpleCbxVideoPlayer.Core/` |
| CodeBrix.Platform runtime for each head | Exactly one runtime package per head supplies that head's windowing and Skia surface; `CodeBrixPlatformHostBuilder` selects it in `Program.Main` | The head csproj files and their `Program.cs` |
| CodeBrix.Platform.Fonts.Roboto | Supplies Roboto as the application-wide default text font, and the Noto faces registered as fallbacks for scripts Roboto has no glyph for | `src/SimpleCbxVideoPlayer.Core/SimpleCbxVideoPlayer.Core.csproj`, `src/SimpleCbxVideoPlayer.UI/App.xaml`, `src/SimpleCbxVideoPlayer.UI/App.xaml.cs` |
| CodeBrix.VideoPlayback | The demultiplexers (Matroska, and both versions of the bespoke CBVF container), the playback session and its clock - which pairs a master's alpha plane with its picture frame by frame - and the effect chain, which folds the lookup tables a presenter is given into one. Through its audio dependency it also decodes Vorbis and a master's FLAC | `src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs`, `src/libs/SimpleCbxVideoPlayer.SkiaVideo/Effects/LutEffectFactory.cs` |
| CodeBrix.VideoPlayback.GraphicsCore | The presenter: it takes decoded frames, applies the composed effect chain on the graphics device or converts on the processor, and blits the result into whatever CodeBrix.GraphicsCore canvas the application owns - blending a transparent master's premultiplied frames over what the canvas already holds | `src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs` |
| CodeBrix.VideoPlayback.Authoring (brings CodeBrix.Imaging) | Reads the `.cube` files: the playback library reads none until a provider is registered, once, at start-up. CodeBrix.Imaging, which it brings, holds the table classes the Bake button composes a chain with and writes the file with | `src/libs/SimpleCbxVideoPlayer.SkiaVideo/SkiaVideoRuntime.cs`, `src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs` |
| CodeBrix.GraphicsCore | `SKCanvas`, `SKRect`, `SKImage` and `SKGraphiteContext` - the canvas the presenter draws into and the context it needs for its graphics path. In the application it arrives with CodeBrix.Platform, which draws with it; its native packages are referenced by the library's test project so the render-path tests can build a presenter | `src/SimpleCbxVideoPlayer.Core/Video/VideoCanvas.cs`, `src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs`, `src/libs/SimpleCbxVideoPlayer.SkiaVideo/`, `tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/SimpleCbxVideoPlayer.SkiaVideo.Tests.csproj` |
| CodeBrix.VideoPlayback.Dav1d | The AV1 decoder, registered once at start-up. Nothing in this family is discovered by reflection, so without this registration nothing in the corpus plays. A master's alpha plane is a monochrome AV1 stream, decoded by the same package | `src/libs/SimpleCbxVideoPlayer.SkiaVideo/SkiaVideoRuntime.cs` |
| CodeBrix.Audio.Opus | The Opus decoder, registered in the same call. The Matroska, WebM and Mode1 clips carry Opus soundtracks; the Mode2 clips carry Vorbis and the Mode3 clips lossless FLAC, neither of which needs an extra package | `src/libs/SimpleCbxVideoPlayer.SkiaVideo/SkiaVideoRuntime.cs` |
| CodeBrix.Audio | The sound device on the desktop heads: the native audio backends for Linux, macOS and Windows behind the device-neutral audio core the playback packages use | `src/libs/SimpleCbxVideoPlayer.SkiaVideo/SimpleCbxVideoPlayer.SkiaVideo.csproj` |
| CodeBrix.Audio.Android | The same sound device on the Android head, initialised once in the head's `MainApplication` | `src/libs/SimpleCbxVideoPlayer.SkiaVideo/SimpleCbxVideoPlayer.SkiaVideo.Android.csproj`, `src/SimpleCbxVideoPlayer.Android/MainApplication.cs` |
| CodeBrix.Android | The Android implementation of the same framework, with the Android forms of the SkiaSharp.Views and Graphics3DGL add-ins; the Android head and `SimpleCbxVideoPlayer.Core.Android.csproj` reference these instead of the CodeBrix.Platform packages | `src/SimpleCbxVideoPlayer.Android/SimpleCbxVideoPlayer.Android.csproj`, `src/SimpleCbxVideoPlayer.Core/SimpleCbxVideoPlayer.Core.Android.csproj` |
| SilverAssertions | The assertion style in the test projects | `tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/`, `tests/SimpleCbxVideoPlayer.PlayTests/` |

Third-party libraries:

| Library | What it does in this application | Where |
| --- | --- | --- |
| Microsoft.Extensions.Hosting | `Host.CreateDefaultBuilder()` behind an `IHostBuilderProvider`, which `SimpleServiceResolver` uses to build the container | `src/SimpleCbxVideoPlayer.Core/Helpers/HostHelper.cs` |
| Microsoft.Extensions.Logging.Console | The `LoggerFactory` with a console provider wired into the platform's ambient logger in Debug builds | `src/SimpleCbxVideoPlayer.UI/App.xaml.cs` |
| xUnit v3 and Microsoft.Testing.Platform | The test framework and the runner for the test projects | `tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/SimpleCbxVideoPlayer.SkiaVideo.Tests.csproj`, `tests/SimpleCbxVideoPlayer.PlayTests/SimpleCbxVideoPlayer.PlayTests.csproj` |

## Worth studying in this application

### One library is the seam, and the application never names a video type

`SimpleCbxVideoPlayer.SkiaVideo` is the only library in the solution that references the playback packages,
and the view model talks to exactly one class in it: `VideoPlaybackController`. That class exposes open,
play, pause, stop, seek, "draw into this canvas", "here is a graphics context" and "apply this chain of
tables", plus a handful of events, and everything below it - demultiplexers, decoders, presenters,
effects - stays behind that surface. The Core project sees the library's own types and nothing else.

Two consequences are worth noticing. The application's packaging is trivially reasonable: Core carries the
framework and the font, the library carries the video packages, and each head
carries exactly one runtime package. And the library is testable on its own, with no window and no
graphics device, which is why the library's test project references only it. Read
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs` first, and then the constructor of
`src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs`, where six events are subscribed and every one
of them is marshaled with `InvokeOnMainThread`. See
[Carry every package in one Core library and give each head exactly one runtime package](../BLUEPRINTS-ProjectLayoutAndPackaging.md#carry-every-package-in-one-core-library-and-give-each-head-exactly-one-runtime-package),
[Know what a transitive package brings and name what you depend on](../BLUEPRINTS-ProjectLayoutAndPackaging.md#know-what-a-transitive-package-brings-and-name-what-you-depend-on)
and
[Set bound properties from a background thread with InvokeOnMainThread](../BLUEPRINTS-MVVM.md#set-bound-properties-from-a-background-thread-with-invokeonmainthread).

### Registering decoders, and what happens when one is missing

Nothing in this family finds a decoder by reflection. `SkiaVideoRuntime.Initialize()` configures the audio
output at the rate the media actually carries, so no sample-rate conversion happens at all, registers the
AV1 decoder, the Opus decoder and the reader of `.cube` files, and then asks whether AV1 really is supported rather than
trusting that the call did what it said. It is idempotent behind a lock, records a one-line `Summary` of
what it registered and an `ErrorMessage` of what went wrong, and the view model shows that message in the
status line instead of crashing. That shape - a static registrar in the library that owns playback, called
once, asserted afterwards - is the whole recipe. Read
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/SkiaVideoRuntime.cs`. See
[Turn on extra media codecs once at startup](../BLUEPRINTS-AppStructureAndStartup.md#turn-on-extra-media-codecs-once-at-startup)
and
[Report a failure as status text instead of throwing](../BLUEPRINTS-MVVM.md#report-a-failure-as-status-text-instead-of-throwing).

### One canvas, and handing the presenter the window's own graphics context

This is the part most worth copying into any application that composes pictures of its own on the graphics
device. The page holds one `VideoCanvas`, an `SKCanvasElement` declared in `MainPage.xaml`. It draws straight
into the frame the window is made of, so it is on the graphics device whenever the window is - on a head that
draws on the processor, the frame-buffer head for one, it is ordinary memory - and there is no second canvas to
fall back to.

An `SKCanvasElement` can read the Graphite context of the device its window is drawn with, but only its own
class can, and only while it is being painted. So `VideoCanvas` is a class with one event, `Paint`, which hands
the page the canvas, the size to fill and that context. The page gives the context to the view model and the
player before it draws, on every paint and not just the first, because the framework may replace it: after a
lost graphics device the window has another context, or none. `VideoPlaybackController.SetGraphicsContext`
compares and does nothing when it is the one it has, so the repeated call is free. When it is another one the
presenter lets go of the old one and builds the picture on screen again, a paused one included. The framework
owns the context, and nothing here ever disposes it.

What the canvas is drawn on is therefore known after the first paint. The page tells the view model then, and
again if it ever changes, through the dispatcher: a paint is the framework recording the window, and nothing
bound may change in the middle of it. Until that first report the status line says it is settling rather than
naming a canvas that may not be the one. The page hands its invalidate delegate over through `ICanvasBridge`, the
interface the view model implements for it, in the same `DataContextChanged` handler that supplies the
`XamlRoot` getter and the save dialog, so a head that supplies one of the three and not the others wires exactly
what it has.

The choice is also exposed to the person using the application, and that is deliberate: "GPU (auto)" takes
the device when there is one, "GPU (off the UI thread)" does the same and composes on a thread of the
presenter's own, "CPU" never takes the device, and "GPU only (no fallback)" insists - so when there is no
device the presenter's own message appears in the status line rather than the picture quietly degrading.
The line beside the drop-down reports what is running, not what was asked for, and says when that is off the
user-interface thread.
"CPU" on a window that is drawn on the device is not a contradiction: the presenter converts the picture on the
processor and uploads the finished one, because the canvas belongs to the device whatever the drop-down says.

The application starts with "GPU (off the UI thread)". Nearly all a video frame costs is copying its planes to
the graphics device, and this way that copy is not made on the thread that also runs the page; the presenter's
own guide recommends it for a window with a user interface. It asks for one promise in return. A thread that is
still at work on a graphics device when the device goes away can end the process, so the application has to stop
it first, and comparing contexts at the next paint is too late for that. `VideoCanvas` therefore has a second
event, `GraphicsContextGoingAway`, raised from the override `SKCanvasElement` offers for exactly this. The page
passes it on, and `VideoPlaybackController.ReleaseGraphicsContext` takes the context from the presenter, which
returns only when its thread is done. It lets go of the context in use and no other, because a window may have
been painted with its new device before the old one is announced. It reports nothing either: the next paint knows
whether there is another device. An element that has left its window hears nothing any more, so the page's
`Unloaded` handler, which disposes the player, is the other half of the promise.

The presenter could also compose on the recorder the window is drawn with, and this application leaves that
alone. It would forbid a screenshot inside the paint, which is where this application takes one: reading the
picture back would cut the framework's recording in two, and that recorder is not the application's to cut.

Read `src/SimpleCbxVideoPlayer.Core/Video/VideoCanvas.cs`, then `src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs`
beside the render-path region of `src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs`. See
[Offer a CPU fallback for a GPU rendering path behind one switch](../BLUEPRINTS-GraphicsAndRendering.md#offer-a-cpu-fallback-for-a-gpu-rendering-path-behind-one-switch),
[Let the page invalidate a canvas through a bridge interface](../BLUEPRINTS-PlatformServices.md#let-the-page-invalidate-a-canvas-through-a-bridge-interface),
[Hand a video presenter the window's graphics context on every paint](../BLUEPRINTS-GraphicsAndRendering.md#hand-a-video-presenter-the-windows-graphics-context-on-every-paint)
and
[Let go of the graphics context before its device goes away](../BLUEPRINTS-GraphicsAndRendering.md#let-go-of-the-graphics-context-before-its-device-goes-away).

### The lookup-table panel is a matrix, and the matrix is a testable class

The panel's rules are small and they are all decisions. The chain is applied when Play is pressed and only
then, so ticking a table changes the panel rather than the picture and the heading says how many tables are
waiting. The panel is read-only while the picture is running, because nothing should change a grade under a
running picture at a moment nobody chose. Reaching the end of a file counts as stopped, so the panel
becomes editable again the instant it happens - the only thing that can happen next is Play, and Play is
what applies a chain. The panel is off entirely whenever the picture is composed on the processor, with a
note saying why.

All of that lives in `LutPanelPolicy`, a static class of pure functions over two enums, which is what lets
the whole matrix be tested with no window and no video. The view model calls it from one place,
`UpdateUiState`, so there is exactly one path to the panel's enablement. `LutChain` beside it is the other
half: composing a chain walks tens of thousands of grid nodes, so the presenter's effects are rebuilt only
when the selection, the order or a percentage actually changed, which a signature string decides. Read
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Playback/LutPanelPolicy.cs`, then
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Effects/LutChain.cs`, then their test files. See
[Keep view model rules in a plain class so they can be tested](../BLUEPRINTS-Testing.md#keep-view-model-rules-in-a-plain-class-so-they-can-be-tested),
[Show a panel only when the last operation left something to say](../BLUEPRINTS-ViewsAndControls.md#show-a-panel-only-when-the-last-operation-left-something-to-say)
and
[Rebuild an expensive effect chain only when its signature changes](../BLUEPRINTS-GraphicsAndRendering.md#rebuild-an-expensive-effect-chain-only-when-its-signature-changes).

### Baking a grade, and where the file is allowed to go

The Bake button writes the chain the panel holds - the ticked tables, at their percentages, in list order -
out as a single `.cube` file. Two things about it are worth stealing. First, Play and Bake are independent:
neither reads the other's result, and a chain that has never been played bakes perfectly well, because
composing a chain is arithmetic on the tables and owes nothing to the frame on screen. They agree anyway,
because both compose at the same size with the same sampling, which is what makes the scripted round trip -
bake a grade, feed the file back at full strength, compare the frames - a real check rather than a
tautology.

Second, the application never chooses a folder. `BakeLocations` supplies only a stamped file name, so two
bakes in a row do not silently propose the same file, and the page, through the `IFileSaveBridge` the view
model implements, opens the platform's own save dialog with no suggested start location, so the dialog
opens where that person last was. A cancel writes nothing and says nothing, because deciding not to save is
not a failure. The picker code is careful in two more ways: it marshals onto the user-interface thread
first, because a `SimpleCommand` makes no promise about which thread runs its handler and a dialog belongs
to the window it is shown over, and it deletes the empty placeholder the picker creates at a brand-new
name, so a bake that fails leaves nothing behind that looks like a result. Read `PickSaveCubePathAsync` in `src/SimpleCbxVideoPlayer.UI/Views/MainPage.xaml.cs` and
`BakeChain` in `src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs`. See
[Save a file through a native dialog from the view model](../BLUEPRINTS-PlatformServices.md#save-a-file-through-a-native-dialog-from-the-view-model),
[Clean up the path a file picker returns](../BLUEPRINTS-PlatformServices.md#clean-up-the-path-a-file-picker-returns),
[Compose a chain of color lookup tables and write it back out as one file](../BLUEPRINTS-MediaAndVision.md#compose-a-chain-of-color-lookup-tables-and-write-it-back-out-as-one-file)
and
[Marshal a save dialog onto the UI thread from a command handler](../BLUEPRINTS-PlatformServices.md#marshal-a-save-dialog-onto-the-ui-thread-from-a-command-handler).

### The corpus is data the application carries, and a rule rather than a list

The clips and the tables are ordinary content: they sit under `src/SimpleCbxVideoPlayer.Core/Assets/`, the
Core csproj copies them to the output folder with one `None` item, and `SampleAssets` resolves them under
`AppContext.BaseDirectory`. No configuration file, no search of the file system, the same layout beside
every head's executable and beside the test binary. An application that has lost its `Assets` folder finds
nothing, which is why the status line says so rather than the drop-downs silently being empty.

An Android application has no folder beside its executable for a build to copy into, so the Android head
packs the same `Assets` folder into its application package as Android assets, and `MainApplication` copies
it out to `AppContext.BaseDirectory` the first time an installed build starts. `SampleAssets` then finds it
exactly as on the desktop, and nothing in the shared code knows the difference. A marker file names the
installed build the copy came from, so an update copies again and an ordinary start copies nothing. Read
`src/SimpleCbxVideoPlayer.Android/MainApplication.cs`.

What is offered is decided by a rule, not a list. `VideoCorpus` reads every sub-folder of the clip corpus
except the ones it names, and offers every file whose extension this family can open, so a folder added
tomorrow appears in the drop-down without a line of code changing. A folder of a new KIND of file is the
one exception, and it costs one word: the `CodeBrix-Mode3` folder needed `.cbvmaster` added to
`VideoCorpus.PlayableExtensions`, because a master is named for what it is even though the reader would
recognise it by its first bytes under any name. `LutCatalog` reads the generated tables
and then the found ones, searching recursively because the found ones keep a folder per upstream project,
and reads each file's `TITLE` line without parsing the table behind it - a large table is a megabyte of
numbers, and the full parse happens when a table is actually applied. Both classes are static, take a
folder and return a list, and are therefore tested against the real bundled files. Read
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Assets/SampleAssets.cs`, then `VideoCorpus.cs` and
`LutCatalog.cs` beside it. See
[Read a committed fixture from beside the test binary](../BLUEPRINTS-Testing.md#read-a-committed-fixture-from-beside-the-test-binary),
[Ship a data corpus as content items and find it under the application base directory](../BLUEPRINTS-ProjectLayoutAndPackaging.md#ship-a-data-corpus-as-content-items-and-find-it-under-the-application-base-directory)
and
[Offer a data folder by rule rather than by a hard-coded list](../BLUEPRINTS-DocumentsAndData.md#offer-a-data-folder-by-rule-rather-than-by-a-hard-coded-list).

### Transparent video: a master's alpha over a checkerboard

A CodeBrix Video Mode3 master (`.cbvmaster`) can carry an alpha plane beside its picture: the picture's
alpha channel as a second, monochrome AV1 track, in lock step with the first. Playing one needs nothing the
application did not already have. The playback session decodes both tracks with the one AV1 decoder and
attaches each alpha frame to its picture frame; the presenter composes PREMULTIPLIED colour with real
opacity on both render paths and blends it over whatever the canvas already holds.

That last part is the one the application has to answer for. The video area is black, for the
letterbox bars, and a transparent pixel blended over black is indistinguishable from a black one - so a
master's transparency would simply look like a dark picture. `VideoPlaybackController.Draw` therefore asks
the session whether the open file has an alpha plane (`HasAlpha`) and, when it does, fills the picture's own
rectangle with a `TransparencyBackdrop` checkerboard before the presenter draws. The rectangle comes from
`GraphicsCoreVideoPresenter.ComputeDestinationRect` - the same letterbox arithmetic `Draw` itself uses - so the
checkerboard lies exactly under the picture and the bars stay black. It is the convention every image and
video editor uses for "nothing here", and it costs nothing for an opaque clip, which never draws it.

The two transparent clips in the corpus, `CodeBrix-Mode3/landscape_hd_alpha.cbvmaster` and
`portrait_hd_alpha.cbvmaster`, are the phone recordings behind a soft elliptical matte: opaque in the
middle, fading to fully transparent at the ellipse's edge, and transparent in the corners. Read
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Playback/TransparencyBackdrop.cs` and `Draw` in
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/VideoPlaybackController.cs`.

### The transport, the clock and the scrub bar

Position comes from the audio clock while a soundtrack is playing, because that is what a listener is
actually hearing, so it advances in the mixer's steps rather than the decoder's. The scrub bar is bound two
way to a `double`, which means two small pieces of discipline. `PositionSeconds` and `DurationSeconds`
compare and notify by hand, with a comment saying why, because `SetProperty` has no overload for a value
type. And the setter seeks only when a person moved the bar: every time the view model sets the position
from a clock event it raises a suppression flag first, so the player is never asked to seek to where it
already is. Read the bindable-properties region and `SyncPosition` in
`src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs`. See
[Notify a value typed bindable property by hand](../BLUEPRINTS-MVVM.md#notify-a-value-typed-bindable-property-by-hand),
[Stop a two way bound selection from commanding the control back](../BLUEPRINTS-MVVM.md#stop-a-two-way-bound-selection-from-commanding-the-control-back)
and
[Write bound properties and commands the family way](../BLUEPRINTS-MVVM.md#write-bound-properties-and-commands-the-family-way).

### A sample that can check itself

The parts a unit test cannot reach - a real head, a real canvas, a real decode, a real composed frame -
are still checked, by a scripted mode that drives the view model's own commands and properties from the
command line. It opens the window the same way a person would, plays a clip, seeks to a fixed position so
that two runs capture the same picture, writes the composed frame out, and prints one machine-readable line
per step before leaving with a status. Anything it was asked for and could not deliver - a command line it
could not read, a clip or a table that matches nothing, a chain that did not end up holding what was asked
for - fails the run with a message rather than being carried past as a warning. Nothing about the mode
changes what the application does when it is not asked for.

The options parser is a plain class in the library with no platform types in it, which is why it is the
most heavily tested piece of the application. The frame comparer beside it measures two pictures channel by
channel with a tolerance and reports the first differences with their values. Read
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Diagnostics/SmokeOptions.cs` and
`src/libs/SimpleCbxVideoPlayer.SkiaVideo/Diagnostics/ImageComparison.cs`, then the smoke region at the foot
of `src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs`. See
[Drive a scripted end-to-end run of the whole application](../BLUEPRINTS-Testing.md#drive-a-scripted-end-to-end-run-of-the-whole-application),
[Compare rendered images pixel by pixel](../BLUEPRINTS-Testing.md#compare-rendered-images-pixel-by-pixel)
and
[Deliver a frame capture from inside the paint handler to the command that asked for it](../BLUEPRINTS-GraphicsAndRendering.md#deliver-a-frame-capture-from-inside-the-paint-handler-to-the-command-that-asked-for-it).

### What this application does not show

It is one page and one library, so come to it for playback, for the graphics context and for the grade, and
go elsewhere for the rest. It has:

- No file picker for opening media. The clip drop-down offers only what the application carries; there is
  no "open a file of your own", no drag and drop, no playlist and no recent-files list. The only path a
  person can name is a table fed to the scripted mode.
- No captions, chapters, multiple audio tracks, track selection, volume, mute, playback rate or looping.
  The transport is Play, Pause, Stop and seek, and nothing more.
- No settings and no persistence. The chosen clip, the render path and the ticked tables are not remembered
  between runs.
- No registered services. The registration lambda in `App.xaml.cs` is a comment, so the wiring is shown but
  no resolution is.
- No dialogs. The page wires an `IXamlRootGetter` so a view model could open one - it costs a line and is
  worth reading as the graceful-degradation pattern - but every message this application has to give goes
  into a status line instead. See
  [Give the view model a XamlRoot so its dialogs can show](../BLUEPRINTS-PlatformServices.md#give-the-view-model-a-xamlroot-so-its-dialogs-can-show).
- No converters, no custom controls, no styles or templates beyond one item template and four brushes, no
  second page and no navigation beyond the initial one, and no theming: the page pins its own dark panel
  colors rather than following the system preference.
- No effects on the processor path. The presenter can be told to allow them; this application deliberately
  leaves that alone, so that the difference between the two paths stays visible instead of being papered
  over.
- Nothing about the frame-buffer head's own picker and software keyboard. A bake there simply reports that
  it has no dialog to show. See
  [Enable a picker and the software keyboard on the Linux framebuffer head](../BLUEPRINTS-AppStructureAndStartup.md#enable-a-picker-and-the-software-keyboard-on-the-linux-framebuffer-head).

## Third-party content

[THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) in this folder covers everything bundled here: the video
corpus under `src/SimpleCbxVideoPlayer.Core/Assets/authoring/`, which is Public Domain, and the color
lookup tables under `src/SimpleCbxVideoPlayer.Core/Assets/LUTs/`, which are a mixture of CC0, public-domain
and MIT files from six independent open-source projects plus a set generated by the script bundled beside
them. The verbatim license text of every upstream project sits in `Assets/LUTs/LICENSES/`, and the
corpus's own `README.txt` and `MANIFEST.txt` record, table by table, where each file came from and how its
license was checked. The notices file also states that code dependencies arrive as NuGet packages carrying
their own licenses and notices, so those are not reproduced there; it does name the Android libraries the
Android head's package brings in. Note that the CodeBrix packages this
application uses are not all under the same license; the family's package-name suffix records each one's
license, so check the suffix in each csproj before shipping a derivative.

## License

SimpleCbxVideoPlayer is licensed under the Apache License, Version 2.0, see
[../LICENSE](../LICENSE).

Copyright (c) 2026 Jeremy Ellis and contributors
