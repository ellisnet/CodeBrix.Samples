# Teleprompter

Teleprompter turns pasted text into a scrolling prompter for someone reading to a camera or
an audience. The application has two views on one page. The editor is a large text box, a
Start button and, when there is something to say, a list of problems. The user pastes the
script, adds a few bracketed directives on lines of their own - a larger or smaller text size,
a faster or slower speed, a pause, a countdown on a blank screen - and presses Start. The
prompter then fills the window: white, centered text on black, rising from just below the bottom edge,
with each directive taking effect as its place in the text reaches a line across the middle of
the screen. Escape, the back arrow in the top-left corner, or Android's own Back returns to the
editor with the text still there. The same page runs on Linux, macOS, Windows and Android, and
on Android the prompter takes the whole screen and keeps it awake while it runs. The Android
head is switched off in the solutions for now; see
[Building, running and testing](#building-running-and-testing).

As a reference, this is the sample for per-frame animation driven from a view model. A
replaceable frame-ticker service delivers each display frame to the view model, a UI-free
state machine in a library decides where the text is and which directive is in force, the
page's code-behind does only what a page alone can do - lay the text out, measure it and move
it - and the PlayTests swap the frame clock for one they step by hand, so a countdown or a
pause is checked to the frame. It also shows user-written input validated in full before
anything acts on it, two views switched on one page from one view-model flag, and a head
supplying its own display behavior through an interface.

## What this sample shows a CodeBrix.Platform developer

- Driving a per-frame animation from the view model through a frame-ticker interface whose
  default implementation listens to `CompositionTarget.Rendering` only while it runs, with each
  frame's step capped so a stall is not caught up in one jump:
  [Drive a per frame animation from the view model through a replaceable frame ticker](../BLUEPRINTS-MVVM.md#drive-a-per-frame-animation-from-the-view-model-through-a-replaceable-frame-ticker).
- Announcing the one value that changes every frame through a plain event rather than a
  property-change notification:
  [Announce a value that changes every frame through a plain event](../BLUEPRINTS-MVVM.md#announce-a-value-that-changes-every-frame-through-a-plain-event).
- Keeping the whole of playback - scrolling, the directive markers, pauses, countdowns, a
  resize that keeps the reader's place - in a state machine with no clock and no controls in
  it, fed by the layout the page measured and the time each frame reports:
  [Keep a playback timeline in a UI free state machine fed by layout and elapsed time](../BLUEPRINTS-MVVM.md#keep-a-playback-timeline-in-a-ui-free-state-machine-fed-by-layout-and-elapsed-time).
- Parsing a script the user wrote, refusing to start while anything in it is wrong, and listing
  every problem with its line number at once:
  [Parse a user written script and report every problem before acting on it](../BLUEPRINTS-DocumentsAndData.md#parse-a-user-written-script-and-report-every-problem-before-acting-on-it).
- Hosting two views on one page, showing one or the other from a single view-model flag, and
  moving the keyboard focus with them:
  [Show one of two views on a page from a view model flag and move the focus with it](../BLUEPRINTS-ViewsAndControls.md#show-one-of-two-views-on-a-page-from-a-view-model-flag-and-move-the-focus-with-it).
- Building text blocks from the view model's lines, measuring them on the spot and reporting
  where each zero-height directive marker landed:
  [Measure laid out text synchronously and report where marker lines land](../BLUEPRINTS-ViewsAndControls.md#measure-laid-out-text-synchronously-and-report-where-marker-lines-land).
- Making a text-size level mean the same on a phone and on a large monitor, and a speed level
  feel the same at every text size:
  [Scale text with the screen height so a level reads the same on every screen](../BLUEPRINTS-ViewsAndControls.md#scale-text-with-the-screen-height-so-a-level-reads-the-same-on-every-screen).
- Sending Escape, an on-screen back arrow and the system Back request to one view-model command:
  [Return to the previous view from Escape a back arrow and the system Back request](../BLUEPRINTS-ViewsAndControls.md#return-to-the-previous-view-from-escape-a-back-arrow-and-the-system-back-request).
- Keeping the screen awake and hiding the system bars on Android through an interface the
  view model calls and only the Android head implements:
  [Keep the screen awake and hide the system bars on Android through a head supplied service](../BLUEPRINTS-PlatformServices.md#keep-the-screen-awake-and-hide-the-system-bars-on-android-through-a-head-supplied-service).
- Giving the desktop heads a do-nothing implementation of that interface so every call site
  is unconditional:
  [Put a platform service behind an interface with a no-op default](../BLUEPRINTS-PlatformServices.md#put-a-platform-service-behind-an-interface-with-a-no-op-default).
- Stepping a hand-driven frame ticker from a PlayTest, so timing is asserted to the frame with
  no real time passing:
  [Step a hand driven frame ticker so a PlayTest checks timing to the frame](../BLUEPRINTS-Testing.md#step-a-hand-driven-frame-ticker-so-a-playtest-checks-timing-to-the-frame).
- Letting a head or a test register its own services first and filling in the defaults
  afterwards with `TryAddSingleton`:
  [Replace a service at the DI boundary before the view models are built](../BLUEPRINTS-Testing.md#replace-a-service-at-the-di-boundary-before-the-view-models-are-built).
- Declaring every service field with a working default and keeping it when the container has
  nothing better: [Initialize service fields to working defaults before the container replaces them](../BLUEPRINTS-MVVM.md#initialize-service-fields-to-working-defaults-before-the-container-replaces-them).
- Writing the view model's bound properties and commands with `[AffectsAllCommands]` and
  `[AffectsProperties]`: [Write bound properties and commands the family way](../BLUEPRINTS-MVVM.md#write-bound-properties-and-commands-the-family-way).
- Driving the error list, the countdown number and the two views from computed `Visibility`
  properties: [Show and hide panes with computed Visibility properties](../BLUEPRINTS-MVVM.md#show-and-hide-panes-with-computed-visibility-properties).
- Subscribing each view to the view model once and dropping the subscription on unload:
  [Subscribe to a view model once and unsubscribe when the page unloads](../BLUEPRINTS-ViewsAndControls.md#subscribe-to-a-view-model-once-and-unsubscribe-when-the-page-unloads).
- Guarding the view-model constructor for the XAML designer:
  [Guard a view model constructor for the XAML designer](../BLUEPRINTS-MVVM.md#guard-a-view-model-constructor-for-the-xaml-designer).
- Drawing the back arrow from a `FontIcon` glyph:
  [Use FontIcon glyphs so icons survive on a device with no system fonts](../BLUEPRINTS-ViewsAndControls.md#use-fonticon-glyphs-so-icons-survive-on-a-device-with-no-system-fonts).
- Declaring the page's XAML namespaces and its view model in markup:
  [Declare a Skia page and bind with the platform Binding markup extension](../BLUEPRINTS-ViewsAndControls.md#declare-a-skia-page-and-bind-with-the-platform-binding-markup-extension).
- Keeping the rules in a library a test can construct without an application host:
  [Keep view model rules in a plain class so they can be tested](../BLUEPRINTS-Testing.md#keep-view-model-rules-in-a-plain-class-so-they-can-be-tested).
- Writing each head's `Program.Main` so it differs from its siblings by one `Use…()` call:
  [Start each head from a Program Main and pick the platform backend](../BLUEPRINTS-AppStructureAndStartup.md#start-each-head-from-a-program-main-and-pick-the-platform-backend).
- Setting fonts, the service resolver and design mode in the `App` constructor, in the order
  that works: [Bootstrap the application in the App constructor](../BLUEPRINTS-AppStructureAndStartup.md#bootstrap-the-application-in-the-app-constructor).
- Creating the window and navigating a `Frame` to the page in `OnLaunched`:
  [Create the main window and navigate to the first page](../BLUEPRINTS-AppStructureAndStartup.md#create-the-main-window-and-navigate-to-the-first-page).
- Choosing the size the window opens at, on every launch:
  [Set the window's launch size](../BLUEPRINTS-AppStructureAndStartup.md#set-the-windows-launch-size).
- Supplying a generic-host builder to `SimpleServiceResolver` from the Core library:
  [Supply a generic host builder to SimpleServiceResolver](../BLUEPRINTS-AppStructureAndStartup.md#supply-a-generic-host-builder-to-simpleserviceresolver).
- Wiring a console logger into the platform's ambient logging in Debug builds only:
  [Turn on console logging only in Debug builds](../BLUEPRINTS-AppStructureAndStartup.md#turn-on-console-logging-only-in-debug-builds).
- Making Roboto the default text font and registering the Noto Sans faces as fallbacks:
  [Set a bundled font as the default text font and register script fallbacks](../BLUEPRINTS-AppStructureAndStartup.md#set-a-bundled-font-as-the-default-text-font-and-register-script-fallbacks).
- Adding an Android head with a twin of the Core project beside the desktop one:
  [Add an Android head with a twin Android project beside Core](../BLUEPRINTS-ProjectLayoutAndPackaging.md#add-an-android-head-with-a-twin-android-project-beside-core).
- Keeping the Android head in a solution of its own so the plain one needs only the SDK:
  [Keep the Android head and the twins in a WithAndroid solution](../BLUEPRINTS-ProjectLayoutAndPackaging.md#keep-the-android-head-and-the-twins-in-a-withandroid-solution).
- Compiling one copy of `App.xaml` and the views into every head through a shared project:
  [Share App xaml and the views across heads with a shared project](../BLUEPRINTS-ProjectLayoutAndPackaging.md#share-app-xaml-and-the-views-across-heads-with-a-shared-project).
- Declaring the shared packages once in Core and one runtime package per head:
  [Carry every package in one Core library and give each head exactly one runtime package](../BLUEPRINTS-ProjectLayoutAndPackaging.md#carry-every-package-in-one-core-library-and-give-each-head-exactly-one-runtime-package).
- Giving the Core library the application's root namespace:
  [Set the Core library root namespace to the application namespace](../BLUEPRINTS-ProjectLayoutAndPackaging.md#set-the-core-library-root-namespace-to-the-application-namespace).
- Laying the application out as `src/libs` plus `tests/libs` around a shared UI project:
  [Organize an application as src libs plus tests libs around a shared UI project](../BLUEPRINTS-ProjectLayoutAndPackaging.md#organize-an-application-as-src-libs-plus-tests-libs-around-a-shared-ui-project).
- Setting up the library's xUnit v3 test project on the Microsoft.Testing.Platform runner, with
  the library's internals opened to it:
  [Set up an xUnit v3 test project for a CodeBrix library](../BLUEPRINTS-Testing.md#set-up-an-xunit-v3-test-project-for-a-codebrix-library)
  and [Expose library internals to its test project](../BLUEPRINTS-Testing.md#expose-library-internals-to-its-test-project).
- Building the PlayTest suite on the shared fixture that gives each test a fresh page:
  [Share one launch and reset per test with the SampleFixture base class](../BLUEPRINTS-Testing.md#share-one-launch-and-reset-per-test-with-the-samplefixture-base-class).

## Writing a teleprompter script

Everything on the page is text to show, except the directives. A directive is a line of its
own that, once leading and trailing white space is trimmed, is wholly in square brackets:
`[Name:Value]`. The name is not case-sensitive, and white space anywhere inside the brackets
is ignored, so `[ speed : 6 ]` and `[SPEED:6]` are both `[Speed:6]`. A directive line is never
shown; it marks the place in the text where the directive takes effect.

| Directive | Value | What it does |
| --- | --- | --- |
| `[Fontsize:N]` | a level from 1 (smallest) to 10 (largest); 5 before any Fontsize line | Sets the text size of every line below it, up to the next Fontsize line |
| `[Speed:N]` | a level from 1 (slowest) to 10 (fastest); 5 before any Speed line | Sets the scrolling speed from its place in the text on |
| `[Pause:N]` | a whole number of seconds, 1 or more | Holds the text still for that long, then scrolling carries on |
| `[Countdown:N]` | a whole number of seconds, 1 or more | Hides the text and counts N, N-1 ... 1 down in large white numbers, each shown for one whole second, then shows the text again and carries on scrolling |

Values are digits only: no sign, no decimal point and no thousands separator.

When a directive takes effect:

- **At the middle line.** Each directive takes effect when its place in the text reaches a
  horizontal line across the middle of the screen. A Pause therefore stops the text with the
  last line before it just above the middle of the screen, which is where a reader's eyes are.
- **At once, at the top.** Directives with no visible text above them - blank lines do not
  count - take effect the moment Start is pressed. A script that opens with
  `[Countdown:5]` counts down straight away, and a `[Speed:3]` or `[Fontsize:8]` at the top
  sets the script up before the first line arrives.
- **In order.** Directives on consecutive lines take effect one after the other. A Pause or a
  Countdown runs to its end before the directive under it is looked at, so
  `[Countdown:3]` followed by `[Pause:2]` counts down and then holds the text.

How the levels behave:

- **Fontsize follows the screen.** A level is a share of the screen's height, in steps of equal
  ratio from Fontsize 1 (a small share) to Fontsize 10 (a little over a fifth of the height),
  so the same level shows about the same number of lines on a phone, a laptop or a large
  monitor. Every line is centered across the screen, and a long line wraps at whole words to
  the width of the screen, inside a narrow margin on each side, with each wrapped line centered
  too.
- **Speed is measured in lines.** A level is a number of lines per second, again in steps of
  equal ratio from a slow crawl at Speed 1 to a brisk run at Speed 10, and a line is a line of
  the text size in force at the middle of the screen. So a level feels the same at every text
  size and on every screen, and a Fontsize change that reaches the middle line changes the
  speed in pixels while leaving it the same in lines.

What counts as an error, and what is just text:

- A known name with a value that is missing, not a whole number, or out of range is an error:
  `[Speed]`, `[Speed:]`, `[Speed:14]`, `[Pause:0]`, `[Pause:1.5]`.
- A bracketed line whose name is made only of letters and is followed by a colon, but is not
  one of the four directives, is an error. This catches a misspelt directive such as
  `[Speeed:5]` instead of showing it on screen. It also means a line such as
  `[Note: slow down here]` is reported rather than shown; leave out the colon, put a digit or
  another character in the name, or put it on a line with other text, to show it.
- Any other bracketed line is text and is shown as written: `[Applause]`, `[Scene 2: The Kitchen]`.
- A directive that shares its line with anything else is text: `Now [Pause:3] is just text`
  shows exactly that.

Start is enabled once the text box holds something other than white space. Pressing it checks
every directive in the script. If any is wrong, nothing scrolls: the editor shows
"Scrolling did not start. Please fix these directives:" followed by one line per problem,
each naming the line number, the line itself and what is wrong, for example
`Line 12: [Speed:14]: Speed must be a whole number from 1 to 10.` Fix them all and press Start
again; the list clears when the script is accepted.

Other details of the prompter:

- Blank lines are kept as spacing, one line high at the text size in force. Trailing white
  space on a line is dropped and leading indentation is kept. One newline at the very end of
  the pasted text is not a blank line of its own.
- The text starts just below the bottom edge, so the screen is black until the first line
  rises into view.
- Resizing the window, or turning a tablet, lays the text out again for the new size: the text
  size follows the new height, the wrapping follows the new width, and the point of the text
  that was on the middle line stays there.
- After the last line has left the top of the screen, the screen stays black. The back arrow
  is still there.
- Going back to the editor keeps the text. Pressing Start again plays the script from the
  beginning. Nothing is remembered between launches.

## Building, running and testing

There are two solutions, and both open on Linux, macOS and Windows. Each files the script
library under a `Libraries` solution folder and the test projects under a `Tests` solution
folder.

| Solution | What it holds | Needs |
| --- | --- | --- |
| `Teleprompter.slnx` | The shared UI project, the Core project, the desktop heads, the script library, its test project and the PlayTests UI suite | The plain .NET 10 SDK |
| `Teleprompter.WithAndroid.slnx` | Everything in `Teleprompter.slnx`, plus the Android head and `Teleprompter.Core.Android.csproj`, both disabled for now | The .NET 10 SDK; with the Android projects enabled, also the `android` workload and the Android SDK |

**The Android projects are disabled for now.** The Android head and
`Teleprompter.Core.Android.csproj` still build on SkiaSharp-based packages, while the source they
share with the desktop projects has moved to CodeBrix.GraphicsCore. Their files stay in the
repository and their entries in `Teleprompter.WithAndroid.slnx` are commented out, to be brought
back when their packages move. What this document says about Android describes those projects as
they are when enabled.

| Head project | Platform |
| --- | --- |
| `src/Teleprompter.Linux` | Linux, in an X11 or a Wayland session |
| `src/Teleprompter.MacOS` | macOS |
| `src/Teleprompter.Windows` | Windows |
| `src/Teleprompter.Android` | Android phones, tablets and Android laptops (disabled for now) |

The desktop heads target `net10.0` and all of them build on any of the three operating
systems; each runs only on the platform it is named for. On the desktop the prompter is the
same ordinary, sizeable window as the editor. The Android head targets `net11.0-android37.1`,
builds on any of the three operating systems as well, and runs on Android 13 (API level 33)
and later; there the prompter hides the status and navigation bars and keeps the screen awake
until the user goes back to the editor.

Prerequisites:

- The .NET 10 SDK. It is all that `Teleprompter.slnx`, the desktop heads and the test runs
  need.
- For the Android head, once it is enabled again, the `android` workload
  (`dotnet workload install android`) and the Android SDK; to run it, an Android device or
  emulator reachable with `adb`.
- A session appropriate to the head: a Linux desktop session (X11 or Wayland), macOS, Windows,
  or an Android device.
- Nothing else. There is no account, no network access, no configuration file and no data to
  download; the script is whatever the user pastes in.

Build the desktop heads, the library and the tests from this application folder:

```text
dotnet build Teleprompter.slnx
```

Run one head:

```text
dotnet run --project src/Teleprompter.Linux/Teleprompter.Linux.csproj
dotnet run --project src/Teleprompter.MacOS/Teleprompter.MacOS.csproj
dotnet run --project src/Teleprompter.Windows/Teleprompter.Windows.csproj
```

The Linux head is one program for both kinds of session: it is a Wayland client in a Wayland
session and an X11 client in an X11 session.

Once the Android projects are enabled again, build the Android head, and install it on a device
or emulator. The install target needs the
device's runtime identifier on the command line - `android-arm64` for most phones and tablets,
`android-x64` for an emulator or an x86-64 Android laptop - and it works per project, not on
the solution. Add `-p:AdbTarget="-s <serial>"` when more than one device is attached:

```text
dotnet build src/Teleprompter.Android/Teleprompter.Android.csproj -c Release
dotnet build src/Teleprompter.Android/Teleprompter.Android.csproj -c Debug -t:Install -p:RuntimeIdentifier=android-x64
dotnet build src/Teleprompter.Android/Teleprompter.Android.csproj -c Release -t:Install -p:RuntimeIdentifier=android-arm64
```

A Release build is trimmed and produces an installable `.apk` under
`src/Teleprompter.Android/bin/Release/net11.0-android37.1/`. A Debug build installs with fast
deployment, so install it with the `Install` target rather than copying its `.apk` to the
device. The Android package name is `com.codebrix.samples.teleprompter`.

`global.json` in this folder contains nothing but a test-runner selection - it sets the runner
to `Microsoft.Testing.Platform`. Every test project is a self-executing binary built as `Exe`.
Name the project to run with `--project`; running the built binary directly works too:

```text
dotnet test --project tests/libs/Teleprompter.Script.Tests/Teleprompter.Script.Tests.csproj -c Release
```

`Teleprompter.Script.Tests` needs nothing at all: no display, no network, no files. It covers
the parser (every directive, case and white space, the range ends, missing values, misspelt
names, bracketed text that stays text, line numbers and line endings, the Fontsize level each
line carries), the scale arithmetic, and the timeline (the start below the bottom edge,
directives at the top taking effect at once, a Pause and a Countdown at the middle line,
consecutive directives in order, a long frame crossing a marker exactly, the end of the text,
and resizes that keep the reader's place).

`tests/Teleprompter.PlayTests` drives the real page and view model through the
CodeBrix.Platform PlayTest head, headless by default: the editor's empty state and Start's
enablement, the full error list, the prompter's start, scrolling, a capped long frame, the
countdown and the pause timed frame by frame, text sizes, centering and wrapping, Escape and the back
arrow, a second Start, the black screen at the end, and a portrait screen. Its fixture
replaces the frame ticker with one the tests step by hand and the display service with a
recording fake. It runs through `dotnet test`; its README covers the visible preview and the
orientation and theme options:

```text
dotnet test --project tests/Teleprompter.PlayTests/Teleprompter.PlayTests.csproj -c Release
```

## How the projects and folders are organized

```text
Teleprompter/
  Teleprompter.slnx                     Everything but Android; needs only the .NET 10 SDK
  Teleprompter.WithAndroid.slnx         The same plus the Android head and Core.Android, disabled for now
  global.json                           Selects the Microsoft.Testing.Platform test runner
  THIRD-PARTY-NOTICES.txt               Attribution record for this application
  src/
    Teleprompter.UI/                    Shared project (.shproj + .projitems); produces no assembly
      App.xaml, App.xaml.cs             Bootstrap: fonts, services and their defaults, design mode, launch size, Debug logging
      Views/MainPage.xaml(.cs)          The one page: hosts both views; Escape and the system Back
      Views/EditorView.xaml(.cs)        The first view: the text box, the error list, Start
      Views/PrompterView.xaml(.cs)      The second view: builds, measures and moves the text
    Teleprompter.Core/                  The view model and services; carries every non-head package
      Teleprompter.Core.csproj          net10.0; CodeBrix.Platform; referenced by the desktop heads and the PlayTests
      Teleprompter.Core.Android.csproj  The Android twin: same sources, net11.0-android37.1, CodeBrix.Android, obj.android/ and bin.android/
      Helpers/HostHelper.cs             The IHostBuilderProvider handed to SimpleServiceResolver
      Services/IFrameTicker.cs          One callback per display frame; replaceable
      Services/CompositionTargetFrameTicker.cs   The ticker every head uses
      Services/IPrompterDisplay.cs      What a head does to the display while the prompter runs
      Services/NullPrompterDisplay.cs   The desktop heads' implementation: nothing
      ViewModels/MainViewModel.cs       The editor, the prompter, Start and Back
    Teleprompter.Linux/                 Head: Program.cs plus one runtime package; X11 and Wayland
    Teleprompter.MacOS/                 Head: Program.cs plus one runtime package
    Teleprompter.Windows/               Head: Program.cs plus one runtime package
    Teleprompter.Android/               Head (disabled for now): application, activity, manifest, one runtime package
      AndroidPrompterDisplay.cs         Keeps the screen awake and hides the system bars while prompting
    libs/
      Teleprompter.Script/              The script and its playback; no UI types and no package at all
        Parsing/                        ScriptParser, ScriptLine, ScriptDirective, DirectiveKind, ScriptError, ScriptParseResult
        Playback/                       PrompterTimeline, PrompterPhase, PrompterScale
        InternalsVisibleTo.cs           Opens internals to the .Tests assembly
  tests/
    libs/
      Teleprompter.Script.Tests/        xUnit v3 on Microsoft.Testing.Platform; mirrors the library
    Teleprompter.PlayTests/             PlayTest UI suite of the real page with a hand-stepped frame clock
```

Dependencies point one way. `Teleprompter.Script` is the bottom of the stack: it references
nothing beyond the framework and knows nothing about XAML, CodeBrix.Platform or view models, so
the same assembly serves every head, Android included, and its tests. `Teleprompter.Core`
project-references it and adds the CodeBrix.Platform, font and generic-host packages; it is the
only place a non-head package is declared. Each desktop head project-references
`Teleprompter.Core.csproj`, adds exactly one runtime package for its own platform, and
file-links the shared UI by importing `..\Teleprompter.UI\Teleprompter.UI.projitems`, so
`App.xaml` and the three views compile into every head rather than into an assembly of their
own. The library test project references only the library it mirrors; the PlayTests project
references Core and imports the shared UI the way a head does.

`Teleprompter.Core` is two project files in one folder. `Teleprompter.Core.csproj` targets
`net10.0`, references the CodeBrix.Platform package and serves the desktop heads.
`Teleprompter.Core.Android.csproj` targets `net11.0-android37.1`, references its CodeBrix.Android
counterpart and serves the Android head. It compiles the same source files under the same
assembly name and root namespace, and keeps its build output in its own `obj.android/` and
`bin.android/` folders. Because the folder holds two project files, build it through a solution
or by naming the project file. The Android head adds three small classes of its own - the
application, the activity and `AndroidPrompterDisplay` - and `App.xaml`, the views and the view
model run unchanged.

Core sets `RootNamespace` to `Teleprompter`, so the view model lives in
`Teleprompter.ViewModels` inside an assembly called `Teleprompter.Core`, and `MainPage.xaml`
names both: `xmlns:vm="clr-namespace:Teleprompter.ViewModels;assembly=Teleprompter.Core"`.

## CodeBrix libraries and add-ins used

| Library or add-in | What it does in this application | Where |
| --- | --- | --- |
| CodeBrix.Platform | The whole UI: `Application`, `Window`, `Frame`, `Page`, the two `UserControl` views and every control in them; `CompositionTarget.Rendering`, which paces the prompter; `SystemNavigationManager`, which delivers the system Back; and the Simple toolkit - `SimpleViewModel`, `SimpleCommand`, `SimpleServiceResolver`, `[AffectsAllCommands]`, `[AffectsProperties]` - and the ambient logger factory the view model writes to | `src/Teleprompter.Core/Teleprompter.Core.csproj`, `src/Teleprompter.UI/`, `src/Teleprompter.Core/` |
| CodeBrix.Platform runtime for each head | The per-platform runtime; exactly one package per desktop head, selected by its own `Use…()` call on the host builder | the desktop `src/Teleprompter.<Head>/*.csproj` files and their `Program.cs` |
| CodeBrix.Android | The Android implementation of the same framework, with the `CodeBrixApplication` and `CodeBrixActivity` base classes the head derives from; the Android head and the Android twin of Core reference it instead of the CodeBrix.Platform package | `src/Teleprompter.Android/`, `src/Teleprompter.Core/Teleprompter.Core.Android.csproj` |
| CodeBrix.Platform.Fonts.Roboto | Supplies Roboto as the default text font - so the prompter's text is Roboto - the `RobotoFont` resource the page uses, and the Noto Sans faces registered as fallbacks | `src/Teleprompter.UI/App.xaml`, `src/Teleprompter.UI/App.xaml.cs`, `src/Teleprompter.Core/Teleprompter.Core.csproj` |
| CodeBrix.GraphicsCore | Decodes the PlayTests' screenshots so they can count lit pixels; it arrives with CodeBrix.Platform, which draws with it, and no project here names it | `tests/Teleprompter.PlayTests/ApplicationTests.cs` |
| CodeBrix.Platform PlayTest head | The test head the PlayTests drive the real page through | `tests/Teleprompter.PlayTests/`, through `PlayTestSupport/CodeBrix.Sample.PlayTests.props` |
| SilverAssertions | The `Should()` assertion style in both test projects | `tests/libs/Teleprompter.Script.Tests/`, `tests/Teleprompter.PlayTests/` |

Third-party libraries:

| Library | What it does in this application | Where |
| --- | --- | --- |
| Microsoft.Extensions.Hosting | The generic host that backs `SimpleServiceResolver` | `src/Teleprompter.Core/Helpers/HostHelper.cs`, `src/Teleprompter.Core/Teleprompter.Core.csproj` |
| Microsoft.Extensions.Logging.Console | The Debug-only console logger factory handed to the platform's ambient logging, which is where the view model's Start lines go | `src/Teleprompter.UI/App.xaml.cs`, `src/Teleprompter.Core/ViewModels/MainViewModel.cs` |
| xUnit v3, Microsoft.NET.Test.Sdk | The test framework and the Microsoft.Testing.Platform host | `tests/libs/Teleprompter.Script.Tests/Teleprompter.Script.Tests.csproj`; the PlayTests get them through `PlayTestSupport/CodeBrix.Sample.PlayTests.props` |

## Worth studying in this application

### A frame clock the view model owns, behind an interface

The prompter moves once per display frame, and the view model is what moves it. `IFrameTicker`
is two methods and a flag: `Start(Action<TimeSpan>)`, `Stop()` and `IsRunning`. The
implementation every head uses, `CompositionTargetFrameTicker`, subscribes to
`CompositionTarget.Rendering` in `Start` and unsubscribes in `Stop`, measuring the time between
frames with a `Stopwatch`. The platform raises that event only while something is subscribed,
so an editor with no prompter running costs no frames at all.

`MainViewModel` starts the ticker from its Start command and stops it from Back, from
`Dispose`, and by itself when the timeline reports that the last line has gone - a finished
prompter stays black and needs no more frames. Each frame goes through `OnFrame`, which caps
the step at `MainViewModel.LongestFrame` before handing it to the timeline, so a stall (a window
being dragged, the application in the background) does not jump the text forward on the next
frame. `OnFrame` is public, which is what lets a test call it, and the ticker is resolved from
the container with a working default in the field, which is what lets a test replace it.

Read `src/Teleprompter.Core/Services/IFrameTicker.cs`, then
`CompositionTargetFrameTicker.cs` beside it, then `Start`, `Back` and `OnFrame` in
`src/Teleprompter.Core/ViewModels/MainViewModel.cs`.

See [Drive a per frame animation from the view model through a replaceable frame ticker](../BLUEPRINTS-MVVM.md#drive-a-per-frame-animation-from-the-view-model-through-a-replaceable-frame-ticker).

### Playback as a state machine with no clock and no controls

`PrompterTimeline` in `src/libs/Teleprompter.Script/Playback/PrompterTimeline.cs` is the whole of
playback, and it knows nothing about controls or time sources. It is constructed from a parsed
script with no errors, and it is fed two things: the layout the page measured, through
`SetLayout(viewportHeight, contentHeight, markerTops)`, and the time since the last frame,
through `Advance(TimeSpan)`. Out of it come `Offset`, `ContentTop`, `Phase` (waiting for
layout, scrolling, paused, counting down, finished), `CountdownNumber`, `IsTextVisible` and the
levels in force.

`Advance` spends the time it is given exactly. It scrolls up to the next directive's trigger
point if that comes first, applies the directive, and carries on with the time left over -
through a pause, through a countdown, into the next scroll - all within one call. So one long
frame crosses a marker at the right place rather than overshooting it, and a countdown ends on
the frame it should. A directive's trigger point is its distance from the top of the text plus
half the screen height, which is the moment it reaches the middle line; a directive with no
visible text above it triggers at an offset of zero, which is why it takes effect at once.

`SetLayout` is called again on every resize. Because the text size follows the screen height,
a resize changes every measurement, so the timeline keeps the same point of the text on the
middle line - or, before the text has reached the middle, the same share of the screen
scrolled - and a finished prompter stays finished, past the new end.

The view model is a thin observable wrapper around it: `ApplyTimeline()` copies the phase, the
text visibility and the countdown text into bound properties after every frame and every
layout. Everything that decides anything is in the library, and the library's tests exercise
it with plain numbers.

See [Keep a playback timeline in a UI free state machine fed by layout and elapsed time](../BLUEPRINTS-MVVM.md#keep-a-playback-timeline-in-a-ui-free-state-machine-fed-by-layout-and-elapsed-time)
and [Keep view model rules in a plain class so they can be tested](../BLUEPRINTS-Testing.md#keep-view-model-rules-in-a-plain-class-so-they-can-be-tested).

### One value that changes every frame, and the event that carries it

Most of the prompter's state is ordinary bound properties: `IsPrompting`, `TextVisibility`,
`CountdownText`, `CountdownVisibility`, `Phase`. `ContentTop` - where the top of the text goes,
in pixels - is not. It changes on every frame, and routing it through `INotifyPropertyChanged`
would send a property-name string past every listener on every frame for the sake of one
consumer that already knows what it wants. So `ContentTop` is a plain read-only property and the
view model raises `FrameAdvanced`, an ordinary `EventHandler`, after every frame and every
layout. `PrompterView` subscribes to it alongside `PropertyChanged`, reads `ContentTop` and sets
one `TranslateTransform.Y` on the text panel. A render transform moves the text without asking
for a new layout pass.

Before the first layout the view model reports a `ContentTop` far below any screen, and the view
clamps what it applies to a few screen heights, so the text waits off screen with a finite
transform.

See [Announce a value that changes every frame through a plain event](../BLUEPRINTS-MVVM.md#announce-a-value-that-changes-every-frame-through-a-plain-event).

### The page part of playback: build, measure, report, move

Only a page can lay text out, so `PrompterView.xaml.cs` does that part and nothing else. When the
view model's `Timeline` changes, `Build()` turns each of its lines into one child of a
`StackPanel`: a white, centered `TextBlock` for a line of text, an empty `Border` for a blank line, and a
zero-height `Border` for a directive line, each tagged with its `ScriptLine`. `LayOut()` then
sizes every child for the current surface - the text size and line height from the view model's
`FontSizeFor` and `LineHeightFor`, the column width from the surface width less a margin on each
side - and calls `Measure` on the panel right there, so every line has its wrapped height at
once instead of after the next layout pass. Walking the children and summing their desired
heights gives the height of the whole text and the top of every zero-height marker; those go to
`MainViewModel.SetLayout`, which hands them to the timeline.

Three details make this hold together. The text blocks use `LineStackingStrategy.BlockLineHeight`
with an explicit `LineHeight`, so a wrapped line is exactly as tall as the arithmetic says, and
`IsTextScaleFactorEnabled` is off so the system text scale cannot change it. The view is
collapsed until Start shows it and has no size until then, so it lays the text out on the first
frame that finds the timeline still waiting for a layout, by which time it has a real size. And `SizeChanged` on the surface
lays everything out again, which is how a resize or a rotation reaches the timeline.

See [Measure laid out text synchronously and report where marker lines land](../BLUEPRINTS-ViewsAndControls.md#measure-laid-out-text-synchronously-and-report-where-marker-lines-land)
and [Let the page do the layout arithmetic only it can do](../BLUEPRINTS-ViewsAndControls.md#let-the-page-do-the-layout-arithmetic-only-it-can-do).

### Levels that mean the same thing on every screen

`PrompterScale` turns the 1-to-10 levels into pixels, and it is plain arithmetic in the library.
A Fontsize level is a share of the screen height, and a Speed level is a number of lines per
second, each in steps of equal ratio between two constants, so every step up is the same
proportional change. Measuring the text size against the height means a phone and a large
monitor show about the same number of lines at the same level; measuring the speed in lines of
the current text size means a level reads at the same pace whatever the text size and screen.
The pixel speed is therefore lines per second times the line height of the Fontsize level that
last reached the middle line - which is a separate value from the size each line was laid out
at, and the timeline tracks it as `FontLevel`.

The view model exposes the arithmetic the view needs as three static helpers, `FontSizeFor`,
`LineHeightFor` and `CountdownFontSizeFor`, so the view never names the library's scale type.

See [Scale text with the screen height so a level reads the same on every screen](../BLUEPRINTS-ViewsAndControls.md#scale-text-with-the-screen-height-so-a-level-reads-the-same-on-every-screen).

### Checking the whole script before anything moves

`ScriptParser.Parse` in `src/libs/Teleprompter.Script/Parsing/ScriptParser.cs` returns a
`ScriptParseResult` holding every line and every problem, never throwing for bad input. Each
line is classified once: text, a directive, or an error. The rules are written for the person
typing the script. White space inside the brackets is removed before anything else and the name
is matched without regard to case, because a teleprompter script is typed in a hurry. A known
name with a bad value is an error with a message that says what the value must be. An unknown
name made only of letters and followed by a colon is an error too, because it is far more
likely to be a misspelt directive than text meant for the screen - and showing `[Speeed:5]` to a
reader mid-sentence is the worse failure. Everything else in brackets is text.

The parser keeps going after the first problem, so the user sees every one in a single pass.
`ScriptError.ToString()` writes the line the editor shows, and the view model joins them under
`MainViewModel.ErrorHeading` into one bound string, with a computed `ErrorsVisibility` so the
red panel appears only when there is something in it. `PrompterTimeline` refuses a script with
errors in its constructor, so playback can never start from one.

Each text line also carries the Fontsize level in force where it sits, worked out while parsing,
so the view lays each line out at its own size without re-reading the directives.

See [Parse a user written script and report every problem before acting on it](../BLUEPRINTS-DocumentsAndData.md#parse-a-user-written-script-and-report-every-problem-before-acting-on-it).

### Two views, one page, one flag

`MainPage.xaml` holds both views in one `Grid`, each a `UserControl` that inherits the page's
data context, so both bind to the one `MainViewModel` declared in `<Page.DataContext>`. The view
model's `IsPrompting` is listed in `[AffectsProperties]` with `EditorVisibility` and
`PrompterVisibility`, and in `[AffectsAllCommands]`, so one assignment swaps the views and
re-evaluates Start and Back together. There is no second page and no navigation.

What a binding cannot do is move the keyboard focus. `MainPage` watches `IsPrompting` and asks
the view that has just appeared to take it - the prompter focuses its back arrow, the editor its
text box - through a one-line public method on each view, so Escape and Tab keep working
after the switch.

See [Show one of two views on a page from a view model flag and move the focus with it](../BLUEPRINTS-ViewsAndControls.md#show-one-of-two-views-on-a-page-from-a-view-model-flag-and-move-the-focus-with-it)
and [Show and hide panes with computed Visibility properties](../BLUEPRINTS-MVVM.md#show-and-hide-panes-with-computed-visibility-properties).

### Three ways back, one command

The back arrow binds straight to `BackCommand`. Escape reaches the
page's `KeyDown` only when the focused control did not use the key, and the page passes it to
`MainViewModel.HandleKey`, which decides that Escape means Back and runs the command if it can
execute. The system Back -
Android's back button and back gesture - arrives through `SystemNavigationManager.BackRequested`,
which the page subscribes to on `Loaded` and drops on `Unloaded`. In the prompter the page runs
`BackCommand` and marks the request handled; in the editor `BackCommand` cannot execute, so the
request is left alone and the system does what it normally does, which on Android is to leave the
application.

See [Return to the previous view from Escape a back arrow and the system Back request](../BLUEPRINTS-ViewsAndControls.md#return-to-the-previous-view-from-escape-a-back-arrow-and-the-system-back-request).

### What the Android head adds

The view model calls `IPrompterDisplay.EnterPrompter()` when the prompter appears and
`ExitPrompter()` when it goes. `App` registers `NullPrompterDisplay` as the default with
`TryAddSingleton`, after running the services callback it was constructed with, so the desktop
heads get the do-nothing implementation and any head that registered its own keeps it. The
Android head does: `MainApplication.CreateApp()` constructs `App` with a callback that registers
`AndroidPrompterDisplay`.

`AndroidPrompterDisplay` sets the window's keep-screen-on flag, so a long script cannot outlast
the screen timeout, and hides the status and navigation bars through the window's insets
controller, with the behavior that lets a swipe from the edge show them for a moment. Leaving
the prompter clears the flag and shows the bars again. Android shows the bars again by itself
when an application returns to the front, so `MainActivity.OnResume` re-applies the current
state; the activity keeps a static reference to itself for that, set in `OnCreate` and
`OnResume` and cleared in `OnDestroy`.

`MainApplication` also sets `SoftInputAdjust` to `Resize`. The editor's text box fills the page,
and with the default pan behavior the soft keyboard would cover the part of it being typed in;
with `Resize` the page is laid out again above the keyboard and the caret stays in view.

See [Keep the screen awake and hide the system bars on Android through a head supplied service](../BLUEPRINTS-PlatformServices.md#keep-the-screen-awake-and-hide-the-system-bars-on-android-through-a-head-supplied-service),
[Put a platform service behind an interface with a no-op default](../BLUEPRINTS-PlatformServices.md#put-a-platform-service-behind-an-interface-with-a-no-op-default)
and [Add an Android head with a twin Android project beside Core](../BLUEPRINTS-ProjectLayoutAndPackaging.md#add-an-android-head-with-a-twin-android-project-beside-core).

### Testing time without waiting for it

The library tests drive `PrompterTimeline` with made-up layouts and `TimeSpan`s, so every rule
of playback is checked in plain numbers. The PlayTests go one level up and drive the real page.
`AppFixture` constructs `App` with a callback that registers a `ManualFrameTicker` - its `Start`
stores the callback, its `Step(TimeSpan)` invokes it - and a `RecordingPrompterDisplay` that
counts enters and exits. Because `App` adds its defaults only where nothing is registered, these
are what the view model gets. A test then advances playback by stepping frames from inside
`Page.EvaluateAsync`, on the UI thread, and asserts on the result: a countdown that still shows
"3" a hair under a second in and "2" just after, a pause that holds `ContentTop` exactly still,
a five-second frame capped to the longest step. No test sleeps, and no result depends on how
fast the machine is.

The screen checks decode `Page.ScreenshotAsync()` into a bitmap and count the share of pixels
that are not near black in a region: none at the start and at the end, a large white number in
the middle during a countdown. A portrait test checks that the text size follows the taller
screen.

See [Step a hand driven frame ticker so a PlayTest checks timing to the frame](../BLUEPRINTS-Testing.md#step-a-hand-driven-frame-ticker-so-a-playtest-checks-timing-to-the-frame)
and [Replace a service at the DI boundary before the view models are built](../BLUEPRINTS-Testing.md#replace-a-service-at-the-di-boundary-before-the-view-models-are-built).

## Known limits

- **Directives are the only controls.** While the prompter runs there is no key or button for
  faster, slower, larger or smaller; the script sets all of it. Escape and Back return to the
  editor, and Start plays the script again from the beginning.
- **The desktop prompter is the window itself.** It fills the window, not the screen; make the
  window as large as you want the prompter.
- **Nothing is kept.** The script lives only in the text box for as long as the application runs.

## Third-party content

[THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt) in this folder is the attribution record for
this application. Nothing third-party is bundled here: no fonts, no images, no vendored code.
The Roboto and Noto Sans fonts arrive inside their font package and third-party code arrives as
packages, each carrying its own license and notices. The scripts a user pastes in are their own,
and nothing of them is stored or redistributed.

## License

Teleprompter is licensed under the Apache License, Version 2.0, see [../LICENSE](../LICENSE).

Copyright (c) 2026 Jeremy Ellis and contributors
