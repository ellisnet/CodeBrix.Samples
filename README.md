# CodeBrix.Samples

This repository holds complete, runnable reference applications for the CodeBrix
family of .NET libraries. Each one is a real application rather than a snippet:
it opens files, talks to networks, draws, renders, encodes or publishes, and it
was built to show how the libraries are meant to be consumed from a
CodeBrix.Platform application. If you are building your own application and want
to see how something is actually done, open the application that does it and
read the code beside its README.

Every application follows the same house style. One shared view model and one
shared XAML UI drive every head; each head is a thin project that supplies only
its platform plumbing and references one runtime package. Most applications have
four CodeBrix.Platform heads: Linux (one head for X11 and Wayland sessions
alike), LinuxFrameBuffer, MacOS and Windows; GitHubIssueFinder, InannaOctaquetra
and Teleprompter have no framebuffer head. BrixInvaders, CodeBrixVideoTool,
GameEngineMusicDemo, GoddessTempleDiscovery and SimpleCbxVideoPlayer are built on
an earlier line-up instead: LinuxX11, LinuxWayland, MacOS and Win32Skia, to which
GameEngineMusicDemo and SimpleCbxVideoPlayer add LinuxFrameBuffer and WinWpfSkia.
Three applications (JustBetweenUs, PainDiagram and WikipediaPublisher)
additionally carry native WinUI 3 and WPF heads that reuse the same view model
without the CodeBrix.Platform UI stack, and JustBetweenUs adds a .NET MAUI head.
Most applications also carry an Android head, `<App>.Android`, built on the
CodeBrix.Android packages: the same shared XAML and the same Core sources,
compiled for Android by a twin project, `<App>.Core.Android.csproj`, that sits
beside `<App>.Core.csproj` and references the CodeBrix.Android twins of the
desktop's CodeBrix.Platform packages.

**The native WinUI 3, WPF and MAUI heads, and every Android project outside
CodeBrixVideoTool and SimpleCbxVideoPlayer, are disabled for now.** They still
build on SkiaSharp-based packages, while the source they share with the
CodeBrix.Platform desktop projects has moved to CodeBrix.GraphicsCore. Their files
stay in the repository and their entries in the solution files are commented out.
What the documentation says about them describes them as they are when enabled.

Each application's README says whether it has an Android head and what, if
anything, differs on a phone or tablet; the applications built on the game engine,
a camera or a Tcl/Tk canvas have none, because those libraries have no Android
support.
Libraries are consumed as packages, never as source references, so each
application folder is self-contained and can be opened and built on its own.

Everything in this repository is licensed under the Apache License, Version 2.0.
This is the repository for the reference applications whose libraries are
permissively licensed. Two sibling repositories hold the others:
CodeBrix.Samples.Gpl2 (classic games) and CodeBrix.Samples.Gpl3 (applications
whose libraries land on GPL-3.0).

The documentation is organized in one predictable way. Every application folder
has a `README.md`, the detailed guide to that application - what it does, how it
is laid out, what it uses, and what is worth studying in it - and a
`THIRD-PARTY-NOTICES.txt`, its attribution record. At the root,
[BLUEPRINTS-Index.md](BLUEPRINTS-Index.md) indexes the blueprint files, which
collect how-tos mined from all of them.

## The applications

| Application | What it is | Headline CodeBrix libraries |
| --- | --- | --- |
| [BrixInvaders](BrixInvaders/README.md) | Space Invaders game with five sectors, multi-section bosses, power-ups, high scores, keyboard and gamepad play, every sprite, sound and font read straight from five Kenney zips, and endless music written live by a model while it plays | CodeBrix.Platform.GameEngine with its KenneyAssets, Sdl2 and GeneratedMusic add-ins; the CodeBrix.Audio.MusicGeneration SkyTNT and MuPT models; the CodeBrix.Platform AppSettings add-in |
| [CodeBrixVideoTool](CodeBrixVideoTool/README.md) | Video converter and player for AV1 media, on the desktop and Android, with chapter and caption drop-downs, a resolution and quality ladder, and long conversions run with live progress and cancellation | CodeBrix.Platform.VideoPlayer add-in, CodeBrix.VideoPlayback, CodeBrix.VideoPlayback.Authoring, CodeBrix.VideoProcessing (Core, the ffmpeg engine and the Android engine); CodeBrix.Android |
| [DRAKON.Brix](DRAKON.Brix/README.md) | The DRAKON Editor, a visual algorithm-language editor whose entire Tcl/Tk program runs unmodified on a managed Tcl interpreter and Tk toolkit inside one XAML page, generating source code in many target languages and exporting diagrams to PDF | CodeBrix.Platform.TclTk, CodeBrix.Platform.TclTk.Extras, CodeBrix.Platform.TkCanvas.GraphicsCore |
| [GameEngineMusicDemo](GameEngineMusicDemo/README.md) | Control surface for the game engine's music system: buses, fades and crossfades, bar-quantized transitions, adaptive stems, MIDI through SFZ and Decent Sampler instruments, ducking, stingers and a global pause, with every asset generated on first run | CodeBrix.Platform.GameEngine |
| [GitHubIssueFinder](GitHubIssueFinder/README.md) | Finds the open issues and pull requests nobody has picked up across a GitHub user's or organization's public repositories, grouped by repository, paced to the anonymous API allowance with every wait shown on screen and five switchable color schemes | the CodeBrix.Platform FlexPanel and AppSettings add-ins |
| [GoddessTempleDiscovery](GoddessTempleDiscovery/README.md) | Educational cards-and-dice board game for two to four expeditions digging Holy Inanna's Eanna precinct at Uruk through the twelve real campaigns of 1912 to 1939, on an Art Deco table whose every discovery opens as a newspaper extra, with computer opponents of three temperaments, original vector art for every card, and a Field Journal PDF of the whole game | CodeBrix.Platform.GameEngine with its CardsAndDice add-on, CodeBrix.PdfDocuments; the CodeBrix.Platform AppSettings add-in |
| [InannaOctaquetra](InannaOctaquetra/README.md) | Forty-card oracle deck of Sumer and Akkad laid by dragging cards onto the nine stations of the Octaquetra of Inanna - its gold band engraved in cuneiform, on royal purple velvet under a living starfield - read as written prose and composed into a print-quality PDF with vector card art and embedded fonts | CodeBrix.PdfDocuments, CodeBrix.Imaging, CodeBrix.Platform |
| [JustBetweenUs](JustBetweenUs/README.md) | Text-encryption utility (AES, Triple DES, Twofish) and the repository's "one view model, many heads" reference, the only application with two mobile heads side by side (CodeBrix.Android and .NET MAUI; both disabled for now) | CodeBrix.Cryptography, CodeBrix.Platform with its Svg and Lottie add-ins and its WinUI, WPF and Mobile support; CodeBrix.Android |
| [KenneyAssetBrowser](KenneyAssetBrowser/README.md) | Browser for downloaded kenney.nl game-asset packs: reads each zip without extracting it and previews images, SVG art, font specimens, Tiled maps, 3D models and audio | CodeBrix.Compression, CodeBrix.Imaging, CodeBrix.GraphicsCore.Svg; the CodeBrix.Platform Graphics3DGL, AudioPlayer, FlexPanel and AppSettings add-ins |
| [MediaPlayerDemo](MediaPlayerDemo/README.md) | One-page media player - an address box, a stretch picker and the element's own transport controls - and the smallest multi-head skeleton here | CodeBrix.Platform.MediaPlayer add-in |
| [NotionDocumentCreator](NotionDocumentCreator/README.md) | Turns selected pages from a Notion workspace into a single print-ready, book-designed PDF | CodeBrix.NotionApi, CodeBrix.PdfDocCreate, CodeBrix.Imaging, CodeBrix.VideoProcessing |
| [PainDiagram](PainDiagram/README.md) | Interactive pain- and symptom-mapping over a medical body map, drawn on three translucent highlighter layers and exported as a PNG | CodeBrix.Imaging.Drawing |
| [PalmVisualizer](PalmVisualizer/README.md) | Webcam toy whose GPU visuals follow the open palms a hand-tracking pipeline finds in the live camera feed: a plasma and starfield drawn through WebGPU or GPU-accelerated Skia, a compute-shader pool of rippling water, and a ray-marched golden Star of Inanna in a palm-swirled nebula, a garden of instanced quartz crystals the palms excite, and a meadow of eight-petalled flowers the palms light | CodeBrix.Platform.WebGpu, CodeBrix.GraphicsCore, CodeBrix.Webcam, CodeBrix.VideoProcessing.OpenCV5 |
| [PdfSideBySide](PdfSideBySide/README.md) | Opens two PDF documents side by side and steps, zooms and nudges them together or independently, so two editions can be compared page by page | CodeBrix.PdfRasterizer, CodeBrix.Imaging |
| [PicoScope.Brix](PicoScope.Brix/README.md) | One-page oscilloscope front end that streams live traces from a PicoScope 2204A into a chart, falls back to a simulated device that enforces the real instrument's limits, and drives the ps2000 driver from one interop library on Linux and Windows | CodeBrix.Plotter through the CodeBrix.Platform PlotterView add-in |
| [Pinta.Brix](Pinta.Brix/README.md) | Layered raster painting and image editor - tools, selections, adjustments and effects with live preview, and a scrubbable history; a port of Pinta | CodeBrix.Imaging, CodeBrix.GraphicsCore and CodeBrix.GraphicsCore.Svg, CodeBrix.PolygonTools; the CodeBrix.Platform AppSettings and TextLayout add-ins |
| [PolyHavenBrowser](PolyHavenBrowser/README.md) | Catalog browser for Poly Haven's CC0 3D model library, with a lazily filled card grid, real-progress downloads, a live on-screen 3D preview and a generated one-page PDF | CodeBrix.Platform.Graphics3DGL add-in, CodeBrix.Imaging, CodeBrix.PdfDocuments; the FlexPanel add-in |
| [PolyHavenBrowser_viewer_only](PolyHavenBrowser_viewer_only/README.md) | Three curated Poly Haven samples - a PBR texture, an HDRI panorama and a glTF model - rendered off screen with WebGPU, behind an interface that keeps the graphics API swappable, and composited onto one Skia canvas | CodeBrix.GraphicsCore (Skia and WebGPU), CodeBrix.Imaging |
| [RedisSetupTool](RedisSetupTool/README.md) | Desktop control panel for Redis on a local Docker daemon: thirteen topologies stood up, verified and torn down, every container on the daemon managed, images, networks and volumes handled, and a real interactive shell opened inside a container | CodeBrix.Docker, CodeBrix.Redis; the CodeBrix.Platform TerminalView add-in |
| [SimpleCbxVideoPlayer](SimpleCbxVideoPlayer/README.md) | Plays its bundled AV1 clips in Matroska, WebM and both CodeBrix Video container flavors straight through the playback library and grades the picture with a chain of color lookup tables it can bake back out as one file | CodeBrix.VideoPlayback, CodeBrix.VideoPlayback.Skia, CodeBrix.VideoPlayback.Dav1d, CodeBrix.Audio.Opus; the CodeBrix.Platform Graphics3DGL add-in |
| [Teleprompter](Teleprompter/README.md) | Scrolling prompter for pasted text, on the desktop and Android: white, centered text rising up a black screen, with bracketed directives in the script that change the text size and speed, pause the text or count down on a blank screen as they reach the middle line, and every directive problem listed before scrolling starts | CodeBrix.Platform; CodeBrix.Android |
| [WebcamPainter](WebcamPainter/README.md) | Hand-gesture painting: grab a still from the webcam, then spread highlighter ink across it by moving an open palm in front of the camera | CodeBrix.Webcam, CodeBrix.Imaging.Drawing, CodeBrix.VideoProcessing.OpenCV5 |
| [WebcamViewer](WebcamViewer/README.md) | Live webcam viewer on a Skia surface with a camera picker, an audio-monitor switch and a Photo button that writes the current frame as a PNG, and the smallest webcam skeleton here | CodeBrix.Webcam, CodeBrix.Imaging |
| [WikipediaPublisher](WikipediaPublisher/README.md) | Turns a Wikipedia article, chosen in an embedded WebView, into a book-designed print-ready PDF | CodeBrix.MarkupParse, CodeBrix.Imaging, CodeBrix.PdfDocCreate; the CodeBrix.Platform.WebView add-in |

## Blueprints

[BLUEPRINTS-Index.md](BLUEPRINTS-Index.md) is the entry point to a set of
how-tos for building CodeBrix.Platform applications, mined from the
applications in this repository and split into one file per topic.
Each blueprint says when you want it, gives the code, and names the application
and the files it came from, so you can open the real thing and read the rest of
it. The blueprints teach the shape the applications use: a view model derived
from `SimpleViewModel` owns the screen's state and behavior and exposes it as
bound properties and `SimpleCommand` commands; code-behind stays thin and
forwards only what a view alone can do; anything the view model needs from the
platform - a file dialog, a canvas to invalidate, the clipboard - arrives
through a small bridge interface the page implements; services live behind
interfaces and are resolved through `SimpleServiceResolver`; and work that takes
time happens off the UI thread and marshals its results back.

## Building and testing

The .NET 10 SDK is the only universal prerequisite. Open the solution in the
application's folder: `<App>.slnx` holds everything that builds with the plain
.NET 10 SDK, and needs nothing else. An application with an Android head also
has `<App>.WithAndroid.slnx`, which is `<App>.slnx` plus the Android head and
the `.Android` twin projects of Core and its libraries; open it if you also
want the Android head, which needs the android workload and the Android SDK.
JustBetweenUs also has three OS-specific `.slnx` files
(`JustBetweenUs.Windows.slnx`, `JustBetweenUs.Linux.slnx`,
`JustBetweenUs.MacOS.slnx`), and PainDiagram and WikipediaPublisher each have a
`.Windows.slnx` that adds the native heads; these platform-specific solutions
include the Android head too. Where those entries are commented out, as described
above, all of an application's solutions build the same projects, none of them
needs a workload, and `<App>.slnx` is the one to open. Because a folder that
holds a `.Android.csproj` twin holds two projects, build there by naming the
solution or the project rather than running a bare `dotnet build`.

Every CodeBrix.Platform desktop head restores and compiles on all three operating
systems and runs only on the one it is named for. The WinWpfSkia heads of
GameEngineMusicDemo and SimpleCbxVideoPlayer target `net10.0-windows` and set
`EnableWindowsTargeting` for that; every other one targets plain `net10.0`.

Some applications need more than the SDK, and their own READMEs say exactly
what. In summary: the android workload and the Android SDK for the
`.WithAndroid.slnx` solutions of CodeBrixVideoTool and SimpleCbxVideoPlayer and
for building an Android head; the .NET MAUI workloads for JustBetweenUs's MAUI
head; the WPE WebKit system
packages for the Linux WebView (WikipediaPublisher); a webcam (WebcamPainter,
PalmVisualizer, WebcamViewer); network access for the applications that download content; a
Notion integration token (NotionDocumentCreator); ffmpeg and ffprobe on the
host for probing and conversion (CodeBrixVideoTool's desktop heads, and optionally
NotionDocumentCreator); a reachable Docker daemon (RedisSetupTool); and Pico's
ps2000 driver with a PicoScope 2204A attached for live traces, though
PicoScope.Brix runs on its simulated device without either.

Test projects use the Microsoft.Testing.Platform runner, selected by
`global.json` where an application has one and by properties in the test csproj
otherwise. From an application's folder, `dotnet test` runs the project named
with `--project` or the solution named with `--solution`; without either it
refuses to choose in a folder that holds more than one solution file:

```text
dotnet test --project tests/libs/<Project>.Tests/<Project>.Tests.csproj -c Release
```

An option that `dotnet test` does not know is handed to the test program, and a
test program that does not know it either stops there, so the run reports zero
tests. MSBuild's `-m` is one such option: build first when you want it, then test
with `--no-build`. Test assemblies are self-executing binaries, so running the
built executable directly works too.

Each application's README gives the working form for that application, along
with what its individual test projects need.

## Third-party notices

Each application folder carries its own `THIRD-PARTY-NOTICES.txt`, and that file
is the authoritative record for that application: the bundled fonts, models and
sample assets it ships, the code it ported or adapted, and the content it
fetches at run time, together with their licenses and upstream locations. The
root [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) is a pointer to them.
Third-party code arrives as packages, and each package carries its own notices.

## License

Everything in this repository is licensed under the Apache License, Version 2.0.
See [LICENSE](LICENSE) for the full text.

Copyright (c) 2026 Jeremy Ellis and contributors
