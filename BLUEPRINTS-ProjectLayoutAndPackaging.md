# CodeBrix.Samples Blueprints: Project layout, packaging and native assets

These recipes cover how a multi-head application is laid out on
disk and how its packages are apportioned, so that adding a head
or a dependency does not mean editing every project file. They show
the Core-library-plus-one-runtime-package rule, the twin Android project that
lets the same Core sources serve an Android head, the shared project that
compiles App.xaml and the views into each head, the root-namespace settings
that keep libraries referencing CodeBrix.Platform from colliding, and the
src/libs plus tests/libs shape that lets non-UI work be tested without a
window. They also cover native payloads: fanning per-platform native packages
out across the heads, embedding assets with explicit logical names, letting a
Windows-targeting head restore on Linux and macOS, keeping separate solutions
where some heads cannot build everywhere, keeping the Android head in its own
solution, and recording bundled content
in a notices file. They finish with two rules about boundaries: the loose source
files linked into each head with a symbol that picks its UI stack, and keeping a
library's public surface down to the one type its host drives. Reach for this
file when a build error is coming from project configuration rather than from
code, or when you are setting up a new application's projects and want the
conventions the samples already follow.

This file is one of the CodeBrix.Samples blueprints. The [index](BLUEPRINTS-Index.md)
lists every recipe across all of the blueprint files and explains the
conventions the code blocks follow.

## Recipes in this file

- [Carry every package in one Core library and give each head exactly one runtime package](#carry-every-package-in-one-core-library-and-give-each-head-exactly-one-runtime-package)
- [Add an Android head with a twin Android project beside Core](#add-an-android-head-with-a-twin-android-project-beside-core)
- [Share App xaml and the views across heads with a shared project](#share-app-xaml-and-the-views-across-heads-with-a-shared-project)
- [Set the Core library root namespace to the application namespace](#set-the-core-library-root-namespace-to-the-application-namespace)
- [Give a library that references CodeBrix Platform its own root namespace](#give-a-library-that-references-codebrix-platform-its-own-root-namespace)
- [Fan native packages out across the heads](#fan-native-packages-out-across-the-heads)
- [Embed an asset with an explicit logical name and load it by reflection](#embed-an-asset-with-an-explicit-logical-name-and-load-it-by-reflection)
- [Let a Windows-targeting head build inside a cross-platform solution](#let-a-windows-targeting-head-build-inside-a-cross-platform-solution)
- [Restrict the solution platforms to what a WinUI head declares](#restrict-the-solution-platforms-to-what-a-winui-head-declares)
- [Ship a separate solution where some heads cannot build everywhere](#ship-a-separate-solution-where-some-heads-cannot-build-everywhere)
- [Keep the Android head and the twins in a WithAndroid solution](#keep-the-android-head-and-the-twins-in-a-withandroid-solution)
- [Organize an application as src libs plus tests libs around a shared UI project](#organize-an-application-as-src-libs-plus-tests-libs-around-a-shared-ui-project)
- [Code to the higher-level graphics package and let the binding arrive transitively](#code-to-the-higher-level-graphics-package-and-let-the-binding-arrive-transitively)
- [Know what a transitive package brings and name what you depend on](#know-what-a-transitive-package-brings-and-name-what-you-depend-on)
- [Record bundled third-party content in a notices file](#record-bundled-third-party-content-in-a-notices-file)
- [Copy a guest program tree beside the binaries and read it from there](#copy-a-guest-program-tree-beside-the-binaries-and-read-it-from-there)
- [Generate an application's whole asset set from arithmetic on first run](#generate-an-applications-whole-asset-set-from-arithmetic-on-first-run)
- [Bind a native driver by its bare name and resolve it yourself at run time](#bind-a-native-driver-by-its-bare-name-and-resolve-it-yourself-at-run-time)
- [Keep a third-party API inside one library with PrivateAssets and a module initializer](#keep-a-third-party-api-inside-one-library-with-privateassets-and-a-module-initializer)
- [Ship a data corpus as content items and find it under the application base directory](#ship-a-data-corpus-as-content-items-and-find-it-under-the-application-base-directory)
- [Depend on a native runtime the user installs instead of shipping a package](#depend-on-a-native-runtime-the-user-installs-instead-of-shipping-a-package)
- [Link shared source files into each head and select the stack with a symbol](#link-shared-source-files-into-each-head-and-select-the-stack-with-a-symbol)
- [Keep a library's public surface to the one type its host drives](#keep-a-librarys-public-surface-to-the-one-type-its-host-drives)

## Related blueprints

- [BLUEPRINTS-AppStructureAndStartup.md](BLUEPRINTS-AppStructureAndStartup.md) - the head entry points, App.xaml and service registration that these project files compile and reference
- [BLUEPRINTS-Testing.md](BLUEPRINTS-Testing.md) - how the mirrored test projects under tests/libs are written, including the native assets a headless test project must reference itself
- [BLUEPRINTS-DocumentsAndData.md](BLUEPRINTS-DocumentsAndData.md) - the UI-free service libraries and embedded resources these project shapes are built around
- [BLUEPRINTS-MediaAndVision.md](BLUEPRINTS-MediaAndVision.md) - the camera, playback and model-inference libraries whose native packages these recipes fan out across the heads

---

## Project layout, packaging and native assets

### Carry every package in one Core library and give each head exactly one runtime package

**When you want this.** Any multi-head application. You want to add a head, or a
package, without editing every head's project file.

**The MVVM shape.** Not a view-model concern. A plain class library named
`<App>.Core` holds the view models and every package the application uses -
CodeBrix.Platform itself, every add-in, the font package, the generic host and the
third-party libraries. Each head project-references it and adds exactly one
runtime package. Every head repeats the same comment, which is what keeps the rule
true.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/CodeBrixVideoTool/src/CodeBrixVideoTool.Core/CodeBrixVideoTool.Core.csproj -->
<!-- Package IDs and versions elided; see the project's csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>

    <!-- Match the namespace used by the app code -->
    <RootNamespace>CodeBrixVideoTool</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <!-- ... CodeBrix.Platform, the Roboto font package, the generic host and console logging ... -->

    <!-- The VideoPlayer add-in - the VideoPlayer element the main page hosts. Referenced ONCE here:
         every head inherits it transitively, and it is live on every head because the
         containers, the demultiplexer and the clock are all managed code. The two codec packages it
         plays through are the application's own and live in CodeBrixVideoTool.Playback. -->
    <!-- ... the VideoPlayer add-in package ... -->
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\libs\CodeBrixVideoTool.Processing\CodeBrixVideoTool.Processing.csproj" />
    <ProjectReference Include="..\libs\CodeBrixVideoTool.Playback\CodeBrixVideoTool.Playback.csproj" />
  </ItemGroup>
</Project>
```

```xml
<!-- Adapted from CodeBrix.Samples/PalmVisualizer/src/PalmVisualizer.Linux/PalmVisualizer.Linux.csproj
     (package ids and versions elided - see the project's csproj) -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <OutputType>Exe</OutputType>
</PropertyGroup>

<!-- Tell MSBuild to treat .xaml files as CodeBrix.Platform XAML pages -->
<ItemGroup>
  <Page Include="**\*.xaml" Exclude="bin\**\*.xaml;obj\**\*.xaml" />
  <None Remove="**\*.xaml" />
</ItemGroup>

<!-- Shared UI files (App.xaml + Views) -->
<Import Project="..\PalmVisualizer.UI\PalmVisualizer.UI.projitems" Label="Shared" />
<ItemGroup>
  <ProjectReference Include="..\PalmVisualizer.Core\PalmVisualizer.Core.csproj" />
</ItemGroup>

<!-- EXACTLY ONE platform head package; all other packages come from PalmVisualizer.Core -->
<ItemGroup>
  <PackageReference Include="(the Linux platform runtime package)" />
</ItemGroup>
```

| Head | Runtime package family |
| --- | --- |
| Linux (X11 and Wayland sessions alike) | CodeBrix.Platform Skia Linux runtime |
| LinuxFrameBuffer | CodeBrix.Platform Skia framebuffer runtime |
| MacOS | CodeBrix.Platform Skia macOS runtime |
| Windows | CodeBrix.Platform Skia Windows runtime |

BrixInvaders, GameEngineMusicDemo and GoddessTempleDiscovery are built on an
earlier line-up of heads - LinuxX11, LinuxWayland and Win32Skia projects, and
WinWpfSkia in GameEngineMusicDemo - each with the runtime package of that one
windowing system. The rule is the same there.

**Where to look.**
`CodeBrixVideoTool/src/CodeBrixVideoTool.Core/CodeBrixVideoTool.Core.csproj`
`PalmVisualizer/src/` (all the head project files)
`MediaPlayerDemo/src/` and `PdfSideBySide/src/` (the same multi-head shape)

**Also shown by.**
`JustBetweenUs`, `KenneyAssetBrowser`, `NotionDocumentCreator`, `WebcamPainter`,
`WikipediaPublisher`, `PolyHavenBrowser` - every application in the repository,
each with the rule written into every head as a comment.
`InannaOctaquetra/src/InannaOctaquetra.Core/InannaOctaquetra.Core.csproj` and the desktop head
projects (every head repeating the "EXACTLY ONE platform
head package" comment along with the `Nullable` and `ImplicitUsings` settings the
shared UI files compiled into it require)
`BrixInvaders/src/BrixInvaders.Core/BrixInvaders.Core.csproj` and the four head
projects (the heads keep the "EXACTLY ONE platform head package" comment, but
Core carries only the platform, font, hosting and logging packages; the engine,
its add-ins and the AppSettings add-in belong to the game library, which Core
references, and the csproj comment there states that ownership rule)

**Sharp edges.**
- A second runtime package on one head is a build the tooling will not warn you
  about and a run that will not work.
- An add-in goes on Core, once. Say in the comment why it works where it does -
  "live on every head because the containers, the demultiplexer and the clock are
  all managed code" is the kind of note that saves the next reader a
  test run.
- The page glob and the matching `None` removal are required in every head, or the
  shared XAML arrives as content and is never compiled.
- Where an application defines symbols for the platform's own conditional
  compilation, define them in Core and in every head that compiles shared source;
  only some of them are meant for application code.
- The documented exceptions to "exactly one platform package" are native payloads;
  see the native-assets blueprint below.

### Add an Android head with a twin Android project beside Core

**When you want this.** You want the application on a phone or tablet, on the
CodeBrix.Android packages, without touching the shared XAML or the Core
sources. The desktop heads must keep building with nothing but the plain .NET
SDK.

**The MVVM shape.** Not a view-model concern. `<App>.Core.csproj` targets
`net10.0` only and carries the CodeBrix.Platform package and its add-ins. In the
same folder, a twin, `<App>.Core.Android.csproj`, targets `net11.0-android37.1`
only, compiles the same source files under the same `AssemblyName` and
`RootNamespace`, and carries the CodeBrix.Android twins of those packages.
Everything else (the font package, the generic host, UI-free CodeBrix
libraries) is listed in both. Because the two projects share a
folder, the twin sets its own `obj.android/` and `bin.android/` folders before
the SDK props are imported, each project excludes the other's folders from its
items, and the twin therefore imports `Sdk.props` and `Sdk.targets` explicitly
instead of naming the SDK on the `Project` element. The desktop heads and the
test projects reference the plain project; the Android head is one more thin
project: the same page glob, the same shared-project import, a single project
reference to the Core twin, and exactly one runtime package, which here is the
CodeBrix.Android framework package. Its own files are an `[Application]`
subclass that creates the shared `App`, an `[Activity]` subclass for the
launcher, and a manifest. A library under `src/libs` gets its own `.Android`
twin when it references a CodeBrix.Platform package or add-in itself,
references a project that does, or needs a different package on Android; the
Android twins reference each other's twins, and a pure library has no twin and
is referenced unchanged by both.

The Android projects are disabled for now in every application that has them: they
still build on SkiaSharp-based packages, while the source they share with the
desktop projects has moved to CodeBrix.GraphicsCore. Their files are in the
repository and their entries in the solution files are commented out; what this
recipe says about them describes them as they are when enabled.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/GitHubIssueFinder/src/GitHubIssueFinder.Core/GitHubIssueFinder.Core.csproj -->
<!-- Package versions elided; see the project's csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <DefaultItemExcludes>$(DefaultItemExcludes);obj.android/**;bin.android/**</DefaultItemExcludes>

    <!-- Match the namespace used by the app code -->
    <RootNamespace>GitHubIssueFinder</RootNamespace>
  </PropertyGroup>

  <ItemGroup>
    <!-- ... the generic host, console logging and the Roboto font package ... -->
  </ItemGroup>

  <!-- The desktop heads: CodeBrix.Platform and its add-ins -->
  <ItemGroup>
    <PackageReference Include="CodeBrix.Platform.ApacheLicenseForever" Version="..." />
    <PackageReference Include="CodeBrix.Platform.FlexPanel.ApacheLicenseForever" Version="..." />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\libs\GitHubIssueFinder.GitHub\GitHubIssueFinder.GitHub.csproj" />
    <ProjectReference Include="..\libs\GitHubIssueFinder.Settings\GitHubIssueFinder.Settings.csproj" />
  </ItemGroup>
</Project>
```

```xml
<!-- Adapted from CodeBrix.Samples/GitHubIssueFinder/src/GitHubIssueFinder.Core/GitHubIssueFinder.Core.Android.csproj -->
<!-- Package versions elided; see the project's csproj -->
<Project>
  <!-- Its own obj/bin folders: this project sits beside GitHubIssueFinder.Core.csproj, which builds the same sources -->
  <PropertyGroup>
    <BaseIntermediateOutputPath>obj.android\</BaseIntermediateOutputPath>
    <BaseOutputPath>bin.android\</BaseOutputPath>
  </PropertyGroup>
  <Import Project="Sdk.props" Sdk="Microsoft.NET.Sdk" />

  <PropertyGroup>
    <TargetFramework>net11.0-android37.1</TargetFramework>
    <AssemblyName>GitHubIssueFinder.Core</AssemblyName>
    <DefaultItemExcludes>$(DefaultItemExcludes);obj/**;bin/**</DefaultItemExcludes>

    <!-- Match the namespace used by the app code -->
    <RootNamespace>GitHubIssueFinder</RootNamespace>
  </PropertyGroup>

  <PropertyGroup>
    <SupportedOSPlatformVersion>33</SupportedOSPlatformVersion>
  </PropertyGroup>

  <ItemGroup>
    <!-- ... the generic host, console logging and the Roboto font package, as in the plain project ... -->
  </ItemGroup>

  <!-- The Android head: the CodeBrix.Android twins of the same packages -->
  <ItemGroup>
    <PackageReference Include="CodeBrix.Android.ApacheLicenseForever" Version="..." />
    <PackageReference Include="CodeBrix.Android.FlexPanel.ApacheLicenseForever" Version="..." />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\libs\GitHubIssueFinder.GitHub\GitHubIssueFinder.GitHub.csproj" />
    <ProjectReference Include="..\libs\GitHubIssueFinder.Settings\GitHubIssueFinder.Settings.Android.csproj" />
  </ItemGroup>
  <Import Project="Sdk.targets" Sdk="Microsoft.NET.Sdk" />
</Project>
```

```xml
<!-- Adapted from CodeBrix.Samples/GitHubIssueFinder/src/GitHubIssueFinder.Android/GitHubIssueFinder.Android.csproj -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0-android37.1</TargetFramework>
    <SupportedOSPlatformVersion>33</SupportedOSPlatformVersion>
    <OutputType>Exe</OutputType>

    <!-- The Android package name and the name under the launcher icon -->
    <ApplicationId>com.codebrix.samples.githubissuefinder</ApplicationId>
    <ApplicationTitle>GitHubIssueFinder</ApplicationTitle>
    <ApplicationVersion>1</ApplicationVersion>
    <ApplicationDisplayVersion>1.0</ApplicationDisplayVersion>
  </PropertyGroup>

  <!-- Release builds are trimmed; an .apk can be installed directly (the default, .aab, is for app stores) -->
  <PropertyGroup Condition="'$(Configuration)' == 'Release'">
    <AndroidPackageFormat>apk</AndroidPackageFormat>
  </PropertyGroup>

  <!-- Tell MSBuild to treat .xaml files as CodeBrix.Platform XAML pages -->
  <ItemGroup>
    <Page Include="**\*.xaml" Exclude="bin\**\*.xaml;obj\**\*.xaml" />
    <None Remove="**\*.xaml" />
  </ItemGroup>

  <!-- Shared UI files (App.xaml + Views) -->
  <Import Project="..\GitHubIssueFinder.UI\GitHubIssueFinder.UI.projitems" Label="Shared" />
  <ItemGroup>
    <ProjectReference Include="..\GitHubIssueFinder.Core\GitHubIssueFinder.Core.Android.csproj" />
  </ItemGroup>

  <!-- EXACTLY ONE platform head package; all other packages come from GitHubIssueFinder.Core -->
  <ItemGroup>
    <PackageReference Include="CodeBrix.Android.ApacheLicenseForever" Version="..." />
  </ItemGroup>
</Project>
```

```csharp
// Adapted from CodeBrix.Samples/GitHubIssueFinder/src/GitHubIssueFinder.Android/MainApplication.cs
[Application]
public class MainApplication : CodeBrixApplication
{
    public MainApplication(IntPtr handle, JniHandleOwnership transfer)
        : base(handle, transfer)
    {
    }

    protected override Microsoft.UI.Xaml.Application CreateApp() => new App();
}
```

```csharp
// Adapted from CodeBrix.Samples/GitHubIssueFinder/src/GitHubIssueFinder.Android/MainActivity.cs
[Activity(
    Label = "GitHubIssueFinder",
    MainLauncher = true,
    Theme = "@style/Theme.Material3.DayNight.NoActionBar",
    ConfigurationChanges = CodeBrixActivity.HandledConfigurationChanges)]
public class MainActivity : CodeBrixActivity
{
}
```

Where a sample needs code that differs on Android, it is fenced with
`#if HAS_CODEBRIX_ANDROID`, a symbol the CodeBrix.Android package defines for
every project that references it; the `#else` branch is the desktop code, and no
project defines the symbol itself. Whole files that cannot compile for Android
are kept out of the build with a `Compile Remove` item in the `.Android` twin
rather than wrapped in the symbol.

**Where to look.**
`GitHubIssueFinder/src/GitHubIssueFinder.Core/GitHubIssueFinder.Core.csproj` and
`GitHubIssueFinder.Core.Android.csproj` beside it
`GitHubIssueFinder/src/GitHubIssueFinder.Android/` (the whole head: four files)
`GitHubIssueFinder/src/libs/GitHubIssueFinder.Settings/` (a library that
references an add-in, so it has an `.Android` twin; its sibling
`GitHubIssueFinder.GitHub` references none and has no twin)

**Also shown by.**
`Pinta.Brix/src/` (Core and all six libraries have `.Android` twins, because
every library either references an add-in or references one that does)
`PicoScope.Brix/src/PicoScope.Brix.Android/MainApplication.cs` (the head
registers the simulated instrument in its constructor, the one thing the
desktop heads do in `Program.cs` that the Android head does differently)
`PolyHavenBrowser_viewer_only/src/libs/PolyHavenBrowser.Rendering/PolyHavenBrowser.Rendering.Android.csproj`
(files that need a third-party package without an Android build kept out of the
twin with a `Compile Remove`, and the package listed only in the plain project;
the call sites that reach the image decoder among them fenced with the symbol)
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/` (a library with
no platform reference that has a twin because its audio output package differs:
the desktop CodeBrix.Audio natives in the plain project, CodeBrix.Audio.Android
in the twin)
`JustBetweenUs`, `PainDiagram`, `WikipediaPublisher` (the head and the twins
added to the `.WithAndroid.slnx` and to every platform-specific solution file
the application has)
`Teleprompter/src/Teleprompter.Android/MainApplication.cs` (`CreateApp()` passes `App` a
services callback that registers the head's one service of its own, and the constructor sets
`SoftInputAdjust` to `Resize` so a page-filling text box is laid out again above the soft
keyboard; see
[Keep the screen awake and hide the system bars on Android through a head supplied service](BLUEPRINTS-PlatformServices.md#keep-the-screen-awake-and-hide-the-system-bars-on-android-through-a-head-supplied-service))

**Sharp edges.**
- A folder that holds both `X.csproj` and `X.Android.csproj` makes a bare
  `dotnet build` there ambiguous. Build the solution, or name the project.
- The twin must set `BaseIntermediateOutputPath` before `Sdk.props` is
  imported, which is why it imports the SDK explicitly; and each project of the
  pair must exclude the other's output folders, or one project compiles the
  other's generated files.
- Keep the plain and the `.Android` projects in step: a source file, package or
  project reference added to one usually belongs in the other. Keep literal
  `Version` attributes in both; a version property hides the pin from the
  tooling that updates packages.
- The CodeBrix.Platform packages pinned in the plain project and the
  CodeBrix.Android packages pinned in the twin must come from matching
  releases: the Android release re-ships one Platform version, and the two
  projects compile against the same API only when the desktop pin is that
  version.
- Install per project with an explicit runtime identifier
  (`-t:Install -p:RuntimeIdentifier=android-arm64` or `android-x64`); a
  solution-level identifier fails.
- The Android build turns on XML documentation for libraries. A broken
  `<see cref>` that was silent on the desktop is a warning in the `.Android`
  twin, so fix the comment rather than suppress it.
- A `GetService<T>()` lookup for an optional service throws when nothing is
  registered. PlayTests register their own doubles and so never see it; the
  real head does. Use the overload that returns null for an unregistered
  service, and launch the real head once, not only the tests.
- A picked folder has no file-system path on Android. Code that stores
  `StorageFolder.Path` must handle an empty value by reading through the
  `StorageFolder` or by falling back to the application's own storage.

### Share App xaml and the views across heads with a shared project

**When you want this.** One `App.xaml` and one set of pages, compiled into every
head assembly rather than into a library.

**The MVVM shape.** A shared project (`.shproj` plus `.projitems`) holds only XAML
and its code-behind. Each head imports the `.projitems` with the shared label, so
the pages compile into the head itself and can see the head's own types.

**Code.**

```xml
<!-- From CodeBrix.Samples/PdfSideBySide/src/PdfSideBySide.UI/PdfSideBySide.UI.projitems -->
  <PropertyGroup Label="Configuration">
    <Import_RootNamespace>PdfSideBySide.UI</Import_RootNamespace>
  </PropertyGroup>
  <ItemGroup>
    <Page Include="$(MSBuildThisFileDirectory)App.xaml">
      <SubType>Designer</SubType>
      <Generator>MSBuild:Compile</Generator>
    </Page>
    <Page Include="$(MSBuildThisFileDirectory)Views\MainPage.xaml">
      <SubType>Designer</SubType>
      <Generator>MSBuild:Compile</Generator>
    </Page>
  </ItemGroup>
  <ItemGroup>
    <Compile Include="$(MSBuildThisFileDirectory)App.xaml.cs">
      <DependentUpon>App.xaml</DependentUpon>
    </Compile>
    <Compile Include="$(MSBuildThisFileDirectory)Views\MainPage.xaml.cs">
      <DependentUpon>MainPage.xaml</DependentUpon>
    </Compile>
  </ItemGroup>
```

```xml
<!-- From CodeBrix.Samples/PdfSideBySide/src/PdfSideBySide.Linux/PdfSideBySide.Linux.csproj -->
  <!-- Tell MSBuild to treat .xaml files as CodeBrix.Platform XAML pages -->
  <ItemGroup>
    <Page Include="**\*.xaml" Exclude="bin\**\*.xaml;obj\**\*.xaml" />
    <None Remove="**\*.xaml" />
  </ItemGroup>

  <!-- Shared UI files (App.xaml + Views) -->
  <Import Project="..\PdfSideBySide.UI\PdfSideBySide.UI.projitems" Label="Shared" />
  <ItemGroup>
    <ProjectReference Include="..\PdfSideBySide.Core\PdfSideBySide.Core.csproj" />
  </ItemGroup>
```

**Where to look.**
`PdfSideBySide/src/PdfSideBySide.UI/` (the `.shproj` and `.projitems` pair)
`MediaPlayerDemo/src/MediaPlayerDemo.UI/`
`PainDiagram/CodeBrixPlatform/PainDiagram.UI/`
`WebcamPainter/src/WebcamPainter.UI/`

**Also shown by.**
`JustBetweenUs`, `KenneyAssetBrowser`, `NotionDocumentCreator`, `PalmVisualizer`,
`PolyHavenBrowser`, `WikipediaPublisher`, `CodeBrixVideoTool`.
`InannaOctaquetra/src/InannaOctaquetra.UI/InannaOctaquetra.UI.projitems`
(a shared project carrying a plain `.cs` file, `Controls/Ornament.cs`, alongside
the three XAML pages and their code-behind, so the palette tokens and geometry
helpers the drawn scene needs compile into every head with the pages)

**Sharp edges.**
- The shared project's identifier and the item list's shared identifier are the
  same value; that pairing is what makes the shared project work.
- There is no globbing in the shared project: a new page and its code-behind must
  be added by hand, as a page item with the compile generator and as a compile
  item that depends upon its XAML.
- The shared project's import root namespace is deliberately not the namespace the
  files declare. The C# namespace and the XAML class attribute win; the head's own
  root namespace is what has to agree with them.
- The XAML compiles into the head, not into Core, which is why a page can reference
  Core types with an assembly-qualified XML namespace but Core cannot reference the
  page.
- The shared project produces no assembly, but list it in the solution anyway so it
  appears in the tree.

### Set the Core library root namespace to the application namespace

**When you want this.** The library carrying your view models is named
`<App>.Core`, but you want its types in the `<App>` namespace so shared XAML and
head code see them without extra qualification.

**The MVVM shape.** One property on the Core project. View models then live in
`<App>.ViewModels`, helpers in `<App>.Helpers`, and the shared XAML reaches them
with an assembly-qualified namespace.

**Code.**

```xml
<!-- From CodeBrix.Samples/MediaPlayerDemo/src/MediaPlayerDemo.Core/MediaPlayerDemo.Core.csproj -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <!-- ... -->
  <!-- Match the namespace used by the app code -->
  <RootNamespace>MediaPlayerDemo</RootNamespace>
</PropertyGroup>
```

```xml
<!-- From CodeBrix.Samples/MediaPlayerDemo/src/MediaPlayerDemo.UI/Views/MainPage.xaml -->
<Page
    x:Class="MediaPlayerDemo.Views.MainPage"
    xmlns="clr-namespace:Microsoft.UI.Xaml.Controls;assembly=CodeBrix.Platform.UI"
    xmlns:d="clr-namespace:Microsoft.UI.Xaml.Data;assembly=CodeBrix.Platform.UI"
    xmlns:a="clr-namespace:Microsoft.UI.Xaml.Automation;assembly=CodeBrix.Platform.UI"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:vm="clr-namespace:MediaPlayerDemo.ViewModels;assembly=MediaPlayerDemo.Core"
    FontFamily="{StaticResource OpenSansFont}"
    Background="{ThemeResource ApplicationPageBackgroundThemeBrush}">
```

A head that compiles linked shared source has the same problem and solves it the
same way, either by rewriting its own root namespace or by keeping its own and
letting the linked files declare theirs:

```xml
<!-- From CodeBrix.Samples/JustBetweenUs/JustBetweenUs.Wpf/JustBetweenUs.Wpf.csproj -->
<RootNamespace>$(MSBuildProjectName.Replace(" ", "_").Replace(".Wpf", ""))</RootNamespace>
```

The Windows head is the one head that must not keep its default root namespace,
and must not take Core's either, so it states a third one and says why:

```xml
<!-- From CodeBrix.Samples/MediaPlayerDemo/src/MediaPlayerDemo.Windows/MediaPlayerDemo.Windows.csproj -->
<!-- Not the default, the project's name: the code generated for the XAML would create a namespace MediaPlayerDemo.Windows,
     and "Windows.UI" in the application's own code would then mean that one. Not the .Core project's either: both
     projects would then generate a class MediaPlayerDemo.GlobalStaticResources (warning CS0436). -->
<RootNamespace>MediaPlayerDemo.WindowsHead</RootNamespace>
```

**Where to look.**
`MediaPlayerDemo/src/MediaPlayerDemo.Core/MediaPlayerDemo.Core.csproj` and
`MediaPlayerDemo/src/MediaPlayerDemo.Windows/MediaPlayerDemo.Windows.csproj`
`WebcamPainter/src/WebcamPainter.Core/WebcamPainter.Core.csproj`
`JustBetweenUs/JustBetweenUs.Wpf/JustBetweenUs.Wpf.csproj` and
`JustBetweenUs/JustBetweenUs.WinUI/JustBetweenUs.WinUI.csproj`

**Also shown by.**
`PdfSideBySide`, `PolyHavenBrowser`, `PolyHavenBrowser_viewer_only`,
`PainDiagram`, `WikipediaPublisher`, `NotionDocumentCreator`, `PalmVisualizer`,
`KenneyAssetBrowser`, `CodeBrixVideoTool`.
`InannaOctaquetra/src/InannaOctaquetra.Core/InannaOctaquetra.Core.csproj`
(`RootNamespace` of `InannaOctaquetra` in an assembly called `InannaOctaquetra.Core`, so
the page's `xmlns:vm` has to name both), beside
`InannaOctaquetra/src/libs/InannaOctaquetra.Reading/InannaOctaquetra.Reading.csproj`
(which keeps `RootNamespace` equal to its assembly name, because nothing in it is
ever addressed from XAML - the two conventions side by side in one folder)

**Sharp edges.**
- The namespace and the assembly name are deliberately different things: the XAML
  still says `assembly=<App>.Core` while the namespace says `<App>.ViewModels`.
- Core's root namespace also decides the manifest resource names of everything it
  embeds. Change it and every embedded-resource URI in the XAML has to change too.
- Either choice works for a head with linked source - rewrite the head's root
  namespace to match the files, or keep the head's own and let each file declare
  its namespace - as long as it is deliberate.
- Files whose folder and namespace no longer agree carry a one-line analyzer
  suppression saying so, rather than being moved.

### Give a library that references CodeBrix Platform its own root namespace

**When you want this.** You put XAML-facing code - a view model, a custom element -
in a library under `src/libs`, so the library references CodeBrix.Platform, and the
build starts reporting a duplicate type in the head.

**The MVVM shape.** Project configuration only, but it decides whether the build
succeeds. The Core project claims the application namespace; every library that
also sees CodeBrix.Platform must claim a different one.

**Code.**

```xml
<!-- From CodeBrix.Samples/CodeBrixVideoTool/src/libs/CodeBrixVideoTool.Playback/CodeBrixVideoTool.Playback.csproj -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <DefaultItemExcludes>$(DefaultItemExcludes);obj.android/**;bin.android/**</DefaultItemExcludes>

  <!-- This library hosts a SimpleViewModel-derived view model, so it references CodeBrix.Platform.
       Keep this library's OWN RootNamespace (not the app's "CodeBrixVideoTool") so the per-head
       generated GlobalStaticResources class does not collide across assemblies (CS0433). -->
  <RootNamespace>CodeBrixVideoTool.Playback</RootNamespace>
</PropertyGroup>
```

```xml
<!-- From CodeBrix.Samples/Pinta.Brix/src/libs/Pinta.Brix.Controls/Pinta.Brix.Controls.csproj -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <!-- ... -->
  <Nullable>enable</Nullable>
  <!-- Library referencing CodeBrix.Platform keeps its OWN RootNamespace
       (heads fail CS0433 on GlobalStaticResources otherwise) -->
  <RootNamespace>Pinta.Brix.Controls</RootNamespace>
</PropertyGroup>
```

**Where to look.**
`CodeBrixVideoTool/src/libs/*/`
`Pinta.Brix/src/libs/Pinta.Brix.Controls/Pinta.Brix.Controls.csproj`
`PalmVisualizer/src/libs/PalmVisualizer.Rendering/PalmVisualizer.Rendering.csproj`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/PolyHavenBrowser.Rendering.csproj`
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/KenneyAssetBrowser.Rendering.csproj`

**Also shown by.**
`BrixInvaders/src/libs/BrixInvaders.Game/BrixInvaders.Game.csproj` and
`BrixInvaders/src/libs/BrixInvaders.Music/BrixInvaders.Music.csproj` (neither
hosts a XAML-facing type; both set the property because CodeBrix.Platform
reaches them transitively through the engine packages, and the comment says so,
while the rules library and the asset library keep their defaults)

**Sharp edges.**
- The symptom is a duplicate-type error on the generated per-head resources class,
  reported in the head rather than in the library, so it is easy to misdiagnose.
- The rule is conditional and the samples say so: a library that hosts no
  XAML-facing type keeps its default root namespace, which is already its assembly
  name and therefore already distinct.
- Naming a library `<App>.<Something>` already gives it a distinct default. Setting
  the property anyway documents the rule and survives a project rename.
- One library goes the other way on purpose: it must not override the property,
  because its embedded fonts are looked up by a name derived from it. Decide which
  rule a library is under before you touch the property.
- A library that hosts a custom element usually needs a few more properties with
  it - documentation generation, and unsafe blocks where the element uploads
  matrices or binds vertex attributes.

### Fan native packages out across the heads

**When you want this.** A library you use has a native component, and each head has
to carry the native binaries for the platforms it can run on.

**The MVVM shape.** The library that calls the native API references only the
managed binding, so it stays runtime-independent. The native packages are
referenced by the head projects.

**Code.**

```xml
<!-- From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Vision/PalmVisualizer.Vision.csproj -->
<ItemGroup>
  <!-- OpenCV 5 (managed binding): TFLite model inference via the DNN module.
       The native OpenCV library comes from the per-platform
       CodeBrix.VideoProcessing.OpenCV5.{Platform} packages referenced by each head. -->
  <!-- ... the one managed binding package, and nothing platform-specific ... -->
</ItemGroup>
```

```xml
<!-- Adapted from CodeBrix.Samples/WebcamPainter/src/WebcamPainter.MacOS/WebcamPainter.MacOS.csproj
     (package IDs and versions removed - see the project's csproj for those) -->

<!-- EXACTLY ONE platform head package; all other packages come from WebcamPainter.Core -->
<ItemGroup>
  <PackageReference Include="(CodeBrix.Platform runtime for this head)" Version="(see csproj)" />
</ItemGroup>

<!-- Native OpenCV library for the hand-tracking (Paint Mode) pipeline -->
<ItemGroup>
  <PackageReference Include="(OpenCV native for macOS arm64)" Version="(see csproj)" />
  <PackageReference Include="(OpenCV native for macOS x64)"   Version="(see csproj)" />
</ItemGroup>
```

| Head | Native packages referenced |
| --- | --- |
| Linux, LinuxFrameBuffer | Linux x64 and Linux arm64 |
| MacOS | macOS arm64 and macOS x64 |
| Windows | Windows x64 and Windows arm64 |

An add-in with a platform-specific native backend is the same rule with a shorter
list - the add-in on Core, the native only where it is needed:

```xml
<!-- Adapted from CodeBrix.Samples/MediaPlayerDemo/src/MediaPlayerDemo.Windows/MediaPlayerDemo.Windows.csproj -->
<ItemGroup>
  <!-- EXACTLY ONE platform head package; all other packages come from MediaPlayerDemo.Core -->
  <PackageReference Include="(the CodeBrix.Platform Skia Windows runtime package)" Version="..." />
  <!--The following package is required on the Windows head for the CodeBrix.Platform.MediaPlayer add-in-->
  <PackageReference Include="(the VideoLAN libVLC for Windows package)" Version="..." />
</ItemGroup>
```

**Where to look.**
`PalmVisualizer/src/` (the head project files) and
`PalmVisualizer/src/libs/PalmVisualizer.Vision/PalmVisualizer.Vision.csproj`
`WebcamPainter/src/` (the head project files)
`MediaPlayerDemo/src/MediaPlayerDemo.Windows/`

**Sharp edges.**
- Put the native packages in the head, never in the library: a library that names a
  runtime identifier stops being reusable across heads.
- Heads reference both architectures of their platform unconditionally, so a head
  publishes for either without editing the project. Only a test project conditions
  on the build machine, because a test run needs one machine's binary.
- A native dependency an add-in needs on some heads is the documented exception to
  "exactly one platform package". Leaving it off builds cleanly and fails at run
  time, so put the reason in a comment beside it.
- Where an application says nothing about a platform's native requirement, that is
  not the same as saying none is needed; check the add-in's own documentation
  before shipping there.
- Some packages carry their own natives for every runtime identifier, with a
  license file beside each. Those need no fan-out at all and no system library
  installed - worth stating in a comment so nobody adds one.
- Where a package's identifier carries a license suffix, that suffix is how the
  family encodes the license. Read it before taking the dependency.

### Embed an asset with an explicit logical name and load it by reflection

**When you want this.** A model, an image or a font has to travel inside an
assembly rather than as loose content a deployment could forget - and the same
source file may be compiled into several assemblies.

**The MVVM shape.** The project embeds the file with an explicit logical name; the
code loads it from its own assembly by that exact name and fails with a message
that names the resource.

**Code.**

```xml
<!-- From CodeBrix.Samples/PainDiagram/CodeBrixPlatform/PainDiagram.Core/PainDiagram.Core.csproj -->
<!-- The body-map image the view model loads; the logical name must match
     MainViewModel.BodyMapResourceName -->
<ItemGroup>
  <EmbeddedResource Include="..\..\Shared\Assets\body_map_master.png" Link="Assets\body_map_master.png">
    <LogicalName>PainDiagram.Assets.body_map_master.png</LogicalName>
  </EmbeddedResource>
</ItemGroup>
```

```csharp
// From CodeBrix.Samples/PainDiagram/Shared/ViewModels/MainViewModel.cs
//The body-map image is embedded with this logical name by every head that compiles
//  this file (PainDiagram.Core, PainDiagram.WinUI, and PainDiagram.Wpf)
private const string BodyMapResourceName = "PainDiagram.Assets.body_map_master.png";
// ...
private void LoadBodyMapBackground()
{
    //The view model is compiled into a different assembly on each head, and each of those
    //  assemblies embeds the body-map image under the same logical resource name
    using Stream resourceStream = typeof(MainViewModel).Assembly.GetManifestResourceStream(BodyMapResourceName);
    if (resourceStream == null)
    {
        Debug.WriteLine($"Embedded body-map image not found: {BodyMapResourceName}");
        return;
    }

    using var buffer = new MemoryStream();
    resourceStream.CopyTo(buffer);
    _session.SetBackgroundImage(buffer.ToArray());
}
```

A library that owns a large binary asset does the same, with the file linked in
from outside the project directory:

```xml
<!-- From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Vision/PalmVisualizer.Vision.csproj -->
<ItemGroup>
  <EmbeddedResource Include="..\..\..\models\gesture_recognizer_2026-07-13\hand_landmarker\hand_detector.tflite"
                    Link="Models\hand_detector.tflite">
    <LogicalName>PalmVisualizer.Vision.Models.hand_detector.tflite</LogicalName>
  </EmbeddedResource>
  <!-- ... the second model, in the same form ... -->
</ItemGroup>
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Vision/PalmTracker.cs
internal static byte[] LoadEmbeddedModel(string resourceName)
{
    using Stream stream = typeof(PalmTracker).Assembly.GetManifestResourceStream(resourceName);
    if (stream == null)
    {
        throw new InvalidOperationException($"Embedded model not found: {resourceName}");
    }
    using var buffer = new MemoryStream();
    stream.CopyTo(buffer);
    return buffer.ToArray();
}
```

**Where to look.**
`PainDiagram/Shared/ViewModels/MainViewModel.cs` and the embedded-resource items in
`PainDiagram.Core.csproj`, `PainDiagram.WinUI.csproj` and `PainDiagram.Wpf.csproj`
`PalmVisualizer/src/libs/PalmVisualizer.Vision/` and
`WebcamPainter/src/libs/WebcamPainter.Vision/`
`JustBetweenUs/CodeBrixPlatform/JustBetweenUs.Core/JustBetweenUs.Core.csproj` and
`JustBetweenUs/JustBetweenUs.WinUI/JustBetweenUs.WinUI.csproj`

**Sharp edges.**
- The explicit logical name is the reliable form. Without it the name is derived
  from the root namespace and the link path, so it changes when the file moves or
  the project is renamed - and shared source compiled into several assemblies would
  get a different name in each of them.
- The link attribute only decides where the file appears in the IDE; the real file
  can stay at the application root where a notices file can point at it.
- Decide per asset whether a failure is fatal. A missing background logs and
  returns; a missing model throws with the resource name in the message.
- The same file can be embedded in one head and shipped as content in another, and
  a head that does not use it embeds nothing. Assets are a per-head decision.
- Where names are derived rather than stated - embedded fonts resolved by root
  namespace plus folder - the removal item must precede the embed item, or the
  files are included twice.
- Embedding only part of a downloaded bundle deserves a comment saying why the rest
  was left out; that comment is what stops someone re-adding it.

### Let a Windows-targeting head build inside a cross-platform solution

**When you want this.** One head needs Windows desktop APIs and the rest do not,
and you want the whole solution to restore and build on Linux and macOS.

**The MVVM shape.** Packaging only. A head built on WPF targets the Windows
framework moniker and turns on Windows targeting so a non-Windows machine can still
evaluate, restore and compile it. The CodeBrix.Platform `.Windows` head is not such
a head: it targets plain `net10.0`, like every other head, and needs none of this.

**Code.** A native WPF head, which also turns on the WPF build support (PainDiagram's
is disabled for now: the project is in the repository, and its solution entry is
commented out):

```xml
<!-- From CodeBrix.Samples/PainDiagram/PainDiagram.Wpf/PainDiagram.Wpf.csproj -->
<PropertyGroup>
  <OutputType>WinExe</OutputType>
  <!-- SkiaSharp.Views.WPF ships net10.0-windows10.0.19041 assets, so the TFM must
       carry (at least) that Windows platform version -->
  <TargetFramework>net10.0-windows10.0.19041.0</TargetFramework>
  <UseWPF>true</UseWPF>
  <RootNamespace>$(MSBuildProjectName.Replace(" ", "_").Replace(".Wpf", ""))</RootNamespace>
  <!-- Lets the project compile (not run) on Linux/macOS build hosts -->
  <EnableWindowsTargeting>true</EnableWindowsTargeting>
</PropertyGroup>
```

GameEngineMusicDemo, one of the applications on the earlier line-up of heads, has a
CodeBrix.Platform head that is hosted in WPF. It needs the same property and must not
turn on the WPF build support:

```xml
<!-- From CodeBrix.Samples/GameEngineMusicDemo/src/GameEngineMusicDemo.WinWpfSkia/GameEngineMusicDemo.WinWpfSkia.csproj -->
<PropertyGroup>
  <!--
    The WPF-hosted head must target net10.0-windows (the runtime package flows a
    Microsoft.WindowsDesktop.App.WPF FrameworkReference). Do NOT set <UseWPF> here -
    that would make the WPF build targets grab the CodeBrix.Platform XAML
    Page items. EnableWindowsTargeting lets this head compile inside the cross-platform
    solution on Linux and macOS build hosts.
  -->
  <TargetFramework>net10.0-windows</TargetFramework>
  <OutputType>Exe</OutputType>
  <EnableWindowsTargeting>true</EnableWindowsTargeting>
</PropertyGroup>
```

**Where to look.**
`PainDiagram/PainDiagram.Wpf/PainDiagram.Wpf.csproj`
`GameEngineMusicDemo/src/GameEngineMusicDemo.WinWpfSkia/GameEngineMusicDemo.WinWpfSkia.csproj`

**Sharp edges.**
- The WPF-support switch is the one to remember: the Skia head hosted in WPF
  targets the Windows moniker but must leave it off, or the WPF build targets claim
  the platform's XAML page items. A genuinely native WPF head does set it.
- A CodeBrix.Platform Windows head that is not hosted in WPF does not need the
  Windows moniker at all; it targets plain `net10.0` and needs no Windows targeting
  property.
- It compiles, it does not run. Heads that are Windows-only in a stronger sense -
  a native WinUI 3 head, a native WPF head - are usually kept out of the
  cross-platform solution entirely rather than given this property.
- A native WPF head's moniker may need a Windows platform version, because the
  graphics views package for WPF only ships assets for that platform.

### Restrict the solution platforms to what a WinUI head declares

**When you want this.** You add a native WinUI 3 head to a solution whose other
projects build as Any CPU.

**The MVVM shape.** Head configuration plus solution mapping. The head declares
the architectures it supports, its runtime identifiers, its publish profile pattern
and its packaging tooling; the solution declares the same platform list and maps
each one onto the head. The WinUI heads in this repository are disabled for now, so
their entries in the solution files are commented out; the platform list has stayed,
and the entry below is the one to restore with the head.

**Code.**

```xml
<!-- From CodeBrix.Samples/PainDiagram/PainDiagram.Windows.slnx -->
<!-- PainDiagram.WinUI only declares Platforms x86/x64/ARM64 (no Any CPU),
     so the solution platforms are restricted to match - otherwise VS offers
     "Any CPU" and fails to map it to the WinUI project. -->
<Configurations>
  <Platform Name="x86" />
  <Platform Name="x64" />
  <Platform Name="ARM64" />
</Configurations>
<!-- ... -->
<!-- <Project Path="PainDiagram.WinUI/PainDiagram.WinUI.csproj">
  <Platform Solution="*|x86" Project="x86" />
  <Platform Solution="*|x64" Project="x64" />
  <Platform Solution="*|ARM64" Project="ARM64" />
  <Deploy Solution="Debug|x64" />
</Project> -->
```

```xml
<!-- From CodeBrix.Samples/JustBetweenUs/JustBetweenUs.WinUI/JustBetweenUs.WinUI.csproj -->
<OutputType>WinExe</OutputType>
<TargetFramework>net10.0-windows10.0.19041.0</TargetFramework>
<TargetPlatformMinVersion>10.0.17763.0</TargetPlatformMinVersion>
<RootNamespace>JustBetweenUs.WinUI</RootNamespace>
<ApplicationManifest>app.manifest</ApplicationManifest>
<Platforms>x86;x64;ARM64</Platforms>
<RuntimeIdentifiers Condition="$([MSBuild]::GetTargetFrameworkVersion('$(TargetFramework)')) &gt;= 8">win-x86;win-x64;win-arm64</RuntimeIdentifiers>
<!-- ... -->
<PublishProfile>win-$(Platform).pubxml</PublishProfile>
<UseWinUI>true</UseWinUI>
<EnableMsixTooling>true</EnableMsixTooling>
<DefineConstants>$(DefineConstants);HAS_WINUI</DefineConstants>
```

**Where to look.**
`PainDiagram/PainDiagram.Windows.slnx` and `PainDiagram/PainDiagram.WinUI/`
`WikipediaPublisher/WikipediaPublisher.Windows.slnx`
`JustBetweenUs/JustBetweenUs.WinUI/JustBetweenUs.WinUI.csproj` and
`JustBetweenUs/JustBetweenUs.Windows.slnx`

**Sharp edges.**
- Without the platform mapping the solution will not build with Any CPU selected,
  because the head declares no such platform.
- The WinUI head is usually the only project in the solution with deploy entries,
  and the only one whose Any CPU configuration is redirected to a concrete
  architecture.
- The packaging capability blocks in the head are guarded so the tooling menus
  appear even before the Windows App SDK package has been restored.
- Two launch profiles are worth keeping, packaged and unpackaged: you do not have
  to package the application to run it.
- The cross-platform solution simply does not include this head, which is why it
  keeps the default configuration.

### Ship a separate solution where some heads cannot build everywhere

**When you want this.** Some heads only build on one operating system, and you want
a solution that opens cleanly and builds everything it contains.

**The MVVM shape.** Not a code pattern; a repository shape. One solution per
operating system - or one cross-platform solution plus a Windows superset - all
sharing the same project files. The Android, WinUI, WPF and Mobile projects named
below are disabled for now: the solutions list them, commented out, so until they
are enabled again all of an application's solutions build the same projects.

**Code.**

```text
JustBetweenUs.slnx              Skia desktop heads + Encryption + tests
JustBetweenUs.WithAndroid.slnx  JustBetweenUs.slnx + Android + Core.Android
JustBetweenUs.Windows.slnx      Skia desktop heads + Android + WinUI + WPF + Mobile + Encryption + tests
JustBetweenUs.Linux.slnx        Skia desktop heads + Android + Encryption + tests
JustBetweenUs.MacOS.slnx        Skia desktop heads + Android + Mobile + Encryption + tests
```

**Where to look.**
`JustBetweenUs/JustBetweenUs.slnx`, `JustBetweenUs.WithAndroid.slnx`,
`JustBetweenUs.Windows.slnx`, `JustBetweenUs.Linux.slnx`,
`JustBetweenUs.MacOS.slnx`
`PainDiagram/PainDiagram.slnx` and `PainDiagram/PainDiagram.Windows.slnx`
`WikipediaPublisher/WikipediaPublisher.slnx` and
`WikipediaPublisher/WikipediaPublisher.Windows.slnx`

**Sharp edges.**
- Beside the plain cross-platform solution (and its `.WithAndroid` partner),
  one Windows-only superset is the usual shape, all at the application root
  with a comment at the top saying which is which.
- Exclude a head only when it genuinely cannot restore. The `.Windows` head targets
  plain `net10.0` and so restores and builds anywhere even though it only runs on
  Windows; a native WinUI 3 or WPF head needs build tooling that only a Windows
  machine has.
- A mobile head belongs only in the solutions whose workloads can build it.
- Where a solution declares several platform names, every project except the WinUI
  head maps all of them to Any CPU.

### Keep the Android head and the twins in a WithAndroid solution

**When you want this.** The application has an Android head, and you want
anyone with only the plain .NET 10 SDK to open and build the application
without the Android workload.

**The MVVM shape.** Not a code pattern; a repository shape. `<App>.slnx` holds
every project that builds with the plain SDK - the shared UI project, the plain
Core, the desktop heads, the libraries and the tests - and no Android head and
no `.Android` twin. `<App>.WithAndroid.slnx` beside it is the same list plus the
Android head and every `.Android` twin, and is the one to open when you also
want the Android head; it needs the android workload
(`dotnet workload install android`) and the Android SDK. A comment at the top
of each solution says which is which.

In every application the Android entries are commented out for now, each under a note
that says why, and the solution then builds what the plain one builds. The shape does
not change: the entries stay in the file, in their places.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/GitHubIssueFinder/GitHubIssueFinder.WithAndroid.slnx
     (the entries of the .Android projects are shown enabled; in the file they are commented out) -->
<Solution>
  <!-- GitHubIssueFinder.WithAndroid.slnx
       The Android solution: everything in GitHubIssueFinder.slnx PLUS the Android head and the
       .Android twins of its library projects, which need the .NET Android workload.
       Open GitHubIssueFinder.slnx instead if you only have the plain .NET SDK. -->
  <Project Path="src/GitHubIssueFinder.UI/GitHubIssueFinder.UI.shproj" />
  <Project Path="src/GitHubIssueFinder.Core/GitHubIssueFinder.Core.csproj" />
  <Project Path="src/GitHubIssueFinder.Core/GitHubIssueFinder.Core.Android.csproj" />
  <!-- ... the desktop heads, as in GitHubIssueFinder.slnx ... -->
  <Project Path="src/GitHubIssueFinder.Android/GitHubIssueFinder.Android.csproj" />
  <Folder Name="/Libraries/">
    <Project Path="src/libs/GitHubIssueFinder.GitHub/GitHubIssueFinder.GitHub.csproj" />
    <Project Path="src/libs/GitHubIssueFinder.Settings/GitHubIssueFinder.Settings.csproj" />
    <Project Path="src/libs/GitHubIssueFinder.Settings/GitHubIssueFinder.Settings.Android.csproj" />
  </Folder>
  <!-- ... the Tests folder, as in GitHubIssueFinder.slnx ... -->
</Solution>
```

**Where to look.**
`GitHubIssueFinder/GitHubIssueFinder.slnx` and
`GitHubIssueFinder/GitHubIssueFinder.WithAndroid.slnx`
`CodeBrixVideoTool/CodeBrixVideoTool.WithAndroid.slnx` (Core and two library twins)
`Pinta.Brix/Pinta.Brix.WithAndroid.slnx` (Core and six library twins)

**Also shown by.**
Every application with an Android head.
`JustBetweenUs`, `PainDiagram`, `WikipediaPublisher` (whose platform-specific
solutions - `.Windows.slnx`, and for JustBetweenUs also `.Linux.slnx` and
`.MacOS.slnx` - also carry the Android head and the twins, so with those enabled
they need the android workload too)

**Sharp edges.**
- List every `.Android` twin in the `.WithAndroid` solution, not only the Core
  twin: Visual Studio on Windows needs each project that a solution builds
  listed in it.
- The plain solution must hold no Android project at all. One Android head or
  twin left in it makes the whole solution need the workload.
- Build the Android head by naming its project file
  (`dotnet build <path to the head csproj>`) or through the `.WithAndroid`
  solution; a plain-solution build never touches Android.

### Organize an application as src libs plus tests libs around a shared UI project

**When you want this.** Your application has more than a page and a view model, and
you want the non-UI work in libraries that can be unit tested without a window.

**The MVVM shape.** The shared project holds only XAML and its code-behind. Core
holds view models and helpers and carries the platform packages. Each self-contained
concern becomes a library under `src/libs` with a mirrored test project under
`tests/libs`. The view model is the only place the libraries meet.

**Code.**

```text
src/PalmVisualizer.UI/            .shproj + .projitems: App.xaml(.cs), Views/MainPage.xaml(.cs)
src/PalmVisualizer.Core/          view models + helpers; owns the platform and font packages
src/libs/PalmVisualizer.Camera/   capture + preview canvas       -> tests/libs/PalmVisualizer.Camera.Tests
src/libs/PalmVisualizer.Vision/   palm tracking + models         -> tests/libs/PalmVisualizer.Vision.Tests
src/libs/PalmVisualizer.Rendering/ visualizer sessions + renderers -> tests/libs/PalmVisualizer.Rendering.Tests
src/PalmVisualizer.<Head>/        one per head; imports the .projitems, references Core
```

```xml
<!-- From CodeBrix.Samples/PalmVisualizer/PalmVisualizer.slnx -->
<Folder Name="/Libraries/">
  <Project Path="src/libs/PalmVisualizer.Camera/PalmVisualizer.Camera.csproj" />
  <Project Path="src/libs/PalmVisualizer.Rendering/PalmVisualizer.Rendering.csproj" />
  <Project Path="src/libs/PalmVisualizer.Vision/PalmVisualizer.Vision.csproj" />
</Folder>
<Folder Name="/Tests/">
  <Project Path="tests/libs/PalmVisualizer.Camera.Tests/PalmVisualizer.Camera.Tests.csproj" />
  <Project Path="tests/libs/PalmVisualizer.Rendering.Tests/PalmVisualizer.Rendering.Tests.csproj" />
  <Project Path="tests/libs/PalmVisualizer.Vision.Tests/PalmVisualizer.Vision.Tests.csproj" />
  <Project Path="tests/PalmVisualizer.PlayTests/PalmVisualizer.PlayTests.csproj" />
</Folder>
```

```csharp
// From CodeBrix.Samples/PdfSideBySide/src/libs/PdfSideBySide.PdfRender/InternalsVisibleTo.cs
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("PdfSideBySide.PdfRender.Tests")]
```

**Where to look.**
`PalmVisualizer/PalmVisualizer.slnx` and the projects under `src/libs` and
`tests/libs`
`PolyHavenBrowser/PolyHavenBrowser.slnx`
`PdfSideBySide/PdfSideBySide.slnx`
`WebcamPainter/WebcamPainter.slnx`

**Also shown by.**
`PolyHavenBrowser_viewer_only`, `NotionDocumentCreator`, `KenneyAssetBrowser`,
`CodeBrixVideoTool`, `Pinta.Brix`.
`InannaOctaquetra/`
(`src/` with the shared UI project, the Core library and the heads, `src/libs/`
with the domain library, `tests/libs/` mirroring it exactly, and one `.slnx`
filing them under `Libraries` and `Tests` solution folders)
`BrixInvaders/BrixInvaders.slnx` (four libraries and four mirrored test
projects, with one deliberate exception to "libraries do not reference each
other": the game library references the rules, asset and music libraries and is
the one that composes them, so the view model builds only the game host)

**Sharp edges.**
- Each library owns the packages only it needs, and one of them usually states the
  ownership rule outright - the application's Core project depends on the library
  rather than referencing what the library wraps.
- Libraries do not reference each other. All composition happens in the view model,
  which is what keeps each library's seam a plain type.
- Every library carries an internals-visible file naming only its own test
  assembly, at the library root, holding nothing else.
- The solution folders are declarations; the folder names on disk are `src/libs`
  and `tests/libs`.
- Libraries commonly enable documentation generation, nullable annotations and
  implicit usings while the head projects and Core do not; a library doing pixel or
  interop work also needs unsafe blocks.
- A library with no platform reference is what keeps its test project free of UI
  packages - and a test project has no head, so it must reference the native assets
  it needs itself.

### Code to the higher-level graphics package and let the binding arrive transitively

**When you want this.** You want hardware 3D with a clean dependency graph, and you
are about to add a direct package reference to the low-level binding. Don't.

**The MVVM shape.** A packaging rule, recorded as a comment in every project that
touches the graphics API. Neither project declares the binding package; it arrives
through the element library.

**Code.**

```xml
<!-- From CodeBrix.Samples/PolyHavenBrowser/src/PolyHavenBrowser.Core/PolyHavenBrowser.Core.csproj -->
<!-- The 3D preview control (ModelSceneGlCanvas) lives in PolyHavenBrowser.Rendering and is
     built on Graphics3DGL's GLCanvasElement. The app codes to Graphics3DGL — never to
     CodeBrix.Platform.OpenGL directly — so the OpenGL binding is only ever a transitive
     dependency (Graphics3DGL -> CodeBrix.Platform.OpenGL). -->
```

```xml
<!-- From CodeBrix.Samples/PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/PolyHavenBrowser.Rendering.csproj -->
<!-- CodeBrix.Platform (base) supplies the FrameworkElement / DependencyProperty surface the
     GLCanvasElement subclass is built on. Graphics3DGL supplies GLCanvasElement itself and,
     transitively, the CodeBrix.Platform.OpenGL `GL` type the shader renderer draws with.
     The app codes to Graphics3DGL and never references CodeBrix.Platform.OpenGL directly. -->
```

**Where to look.**
`PolyHavenBrowser/src/PolyHavenBrowser.Core/PolyHavenBrowser.Core.csproj`
`PolyHavenBrowser/src/libs/PolyHavenBrowser.Rendering/PolyHavenBrowser.Rendering.csproj`
`KenneyAssetBrowser/src/libs/KenneyAssetBrowser.Rendering/KenneyAssetBrowser.Rendering.csproj`

**Sharp edges.**
- The rule is about the package reference, not the using directive: the code does
  name the binding's namespace, because that is where the graphics type lives. No
  project declares a package reference to it.
- The pay-off is that the canvas element gets its context from the head it runs on,
  so the application carries no platform loader of its own and works on every head.
- The element subclass needs both packages named: the base platform for the element
  and property surface it derives from, and the element library for the canvas
  itself.

### Know what a transitive package brings and name what you depend on

**When you want this.** You are wondering whether to add a package reference for a
type you can already see, and whether a rasterizer needs a system library
installed.

**The MVVM shape.** Not a view-model concern, but a real packaging fact. The
library's project file names one package; the code uses types from three.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/PdfSideBySide/src/libs/PdfSideBySide.PdfRender/PdfSideBySide.PdfRender.csproj
     (the package reference itself is elided - see the project's csproj) -->
  <ItemGroup>
    <!-- PDFium-backed page rasterizer (page counts + page-to-PNG); bundles its own natives -->
  </ItemGroup>
```

```csharp
// From CodeBrix.Samples/PdfSideBySide/src/libs/PdfSideBySide.PdfRender/Rendering/PageRenderer.cs
using CodeBrix.Imaging;
using CodeBrix.Imaging.Formats.Png;
using CodeBrix.PdfRasterizer;
```

```csharp
// From CodeBrix.Samples/PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/Helpers/TestPdfs.cs
using CodeBrix.PdfDocuments.Drawing;
using CodeBrix.PdfDocuments.Pdf;
```

**Where to look.**
`PdfSideBySide/src/libs/PdfSideBySide.PdfRender/PdfSideBySide.PdfRender.csproj`
`PdfSideBySide/src/libs/PdfSideBySide.PdfRender/Rendering/PageRenderer.cs`
`PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/Helpers/TestPdfs.cs`

**Also shown by.**
`BrixInvaders/src/libs/BrixInvaders.Music/BrixInvaders.Music.csproj` (the
generated-music add-in brings the engine and the music generation library with
it, and the synthesized instrument library arrives through them too, but it is
named directly because this library registers it; the same file switches off the
model and SoundFont copy for its own output, which it never loads from)

**Sharp edges.**
- The rasterizer brings the imaging library and the PDF authoring library with it,
  and the authoring library brings compression. That is why the renderer can encode
  images and the test helper can write PDFs without either project naming those
  libraries.
- Convenient, but an upgrade of the top package moves the others too. If you depend
  on one of them directly, say so directly.
- "Bundles its own natives" is worth stating literally when it is true: the package
  carries the native library for each supported runtime identifier, each with its
  own license beside it, so there is no per-head fan-out to arrange and no system
  library to install.

### Record bundled third-party content in a notices file

**When you want this.** Every application. Anything you bundle, download at run
time, or ship inside an assembly has a license, and the place to say so is one file
at the application root.

**The MVVM shape.** Not applicable. One `THIRD-PARTY-NOTICES.txt` per application
folder, listing bundled content by path, with its origin, copyright and license -
and saying what it deliberately does not cover.

**Code.**

```text
// From CodeBrix.Samples/PalmVisualizer/THIRD-PARTY-NOTICES.txt
Third-party CODE dependencies are consumed as NuGet packages. Each package
carries its own license and third-party notices in its own repository/package
(the CodeBrix.* packages ship their own THIRD-PARTY-NOTICES.txt), so those are
not reproduced here.

------------------------------------------------------------------------
MediaPipe models (bundled: models/**/*.tflite)
------------------------------------------------------------------------
```

```text
// From CodeBrix.Samples/PolyHavenBrowser/THIRD-PARTY-NOTICES.txt
------------------------------------------------------------------------
Poly Haven assets (downloaded at run time)
------------------------------------------------------------------------
...
None of these assets are redistributed as part of this repository; they are
fetched on demand and cached locally.
```

**Where to look.**
`PalmVisualizer/THIRD-PARTY-NOTICES.txt`
`PolyHavenBrowser/THIRD-PARTY-NOTICES.txt` (bundled fonts as well as downloaded
assets)
Every other application folder in the repository carries the same file.

**Also shown by.**
`InannaOctaquetra/THIRD-PARTY-NOTICES.txt`
(one typeface recorded twice because it arrives twice - embedded in the domain
library for the report and through a font package for the screen - with the
license text embedded beside the font files, and the application's own card
texts, art and templates called out as original)
`BrixInvaders/THIRD-PARTY-NOTICES.txt` (the bundled Kenney zips and their fonts,
recording where a font file's own embedded license field disagrees with the
pack's license, plus a section for the music models and recorded instruments
that arrive as packages rather than being bundled, summarizing what their own
notices say)

**Sharp edges.**
- Name the path each entry covers, so a reader can match a file on disk to its
  license.
- Say what the file does not cover: package dependencies carry their own notices,
  and content that is downloaded rather than redistributed is a different statement
  from content that ships in the repository.
- Bundled fonts count. A font embedded in a library needs its license text beside
  it and an entry here.
- Adding a bundled asset means editing this file in the same change, not later.

### Copy a guest program tree beside the binaries and read it from there

**When you want this.** The thing your application runs is a folder of files
rather than a package - a script program, a template set, a data tree - and it has
to be beside the binaries at run time on every head, with one lookup that does not
care where the build put the output.

**The MVVM shape.** Not a view-model concern, but the split matters. The asset tree
lives in the Core project, which is the project every head references; the library
that reads it takes the directory as a parameter and is therefore usable against a
tree anywhere. Exactly two project-file items do the copying, and the run-time side
of the contract is one lookup under the base directory.

**Code.**

```xml
<!-- From CodeBrix.Samples/DRAKON.Brix/src/DRAKON.Brix.Core/DRAKON.Brix.Core.csproj -->
  <!-- The vendored DRAKON Editor Tcl tree + the bootstrap glue script,
       copied beside the binaries so the runtime can source them. -->
  <ItemGroup>
    <None Include="Assets\bootstrap.tcl" CopyToOutputDirectory="PreserveNewest" />
    <None Include="Assets\drakon\**\*" CopyToOutputDirectory="PreserveNewest" />
  </ItemGroup>
```

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs
    WindowTree tree = host.Tree;
    string assets = Path.Combine(AppContext.BaseDirectory, "Assets");
    // ...
    string bootstrap = Path.Combine(assetsDirectory, "bootstrap.tcl");
    string editor = Path.Combine(assetsDirectory, "drakon", "drakon_editor.tcl");
```

The hosted start is the only place the base directory appears. Everything below it
works from the directory it was handed, which is what lets a headless caller point
the same boot sequence at the tree in the source folder instead of the output one.

**Where to look.**
`DRAKON.Brix/src/DRAKON.Brix.Core/DRAKON.Brix.Core.csproj`
`DRAKON.Brix/src/DRAKON.Brix.Core/Assets/` and
`src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs`
`DRAKON.Brix/THIRD-PARTY-NOTICES.txt`

**Sharp edges.**
- Both halves are required: the copy items in the project file and the
  base-directory lookup in the code. Either one alone fails at run time, and it
  fails on whichever head you did not test.
- Resolve from the base directory, never from a path relative to the project. A
  project-relative path works from the IDE and stops working the moment the
  application is published.
- Glob only what the guest actually reads at run time. Here the documentation,
  artwork and example-document folders are deliberately not copied: they exist to
  be opened by a person, and by the test suite, which copies them out one at a
  time. Copying them would cost build time and output size for nothing.
- Keep the tree in the project every head references, and keep the reader library
  free of it. A directory parameter costs one argument and buys the headless test
  path.
- A bundled third-party tree belongs in the notices file, with what it is and what
  license it arrives under.

### Generate an application's whole asset set from arithmetic on first run

**When you want this.** The application needs binary inputs to do anything at all -
audio, instruments, a folder-shaped export - and you do not want them in the
repository, downloaded, or asked of the user before the first button works. This is
[Build the binary inputs your tests need instead of committing them](BLUEPRINTS-Testing.md#build-the-binary-inputs-your-tests-need-instead-of-committing-them)
turned up to application scope: the same argument, but the writer ships inside the
product, runs on first launch beside the executable, and has to produce the layouts
real files come in rather than the smallest thing a reader will accept.

**The MVVM shape.** Not a view-model concern. A static factory in the same library
as the code that consumes the assets exposes a path per asset and one
`EnsureAssets()` the start-up path calls before anything is loaded.

**Code.**

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/MusicAssetFactory.cs
/// <para>
/// WHY GENERATE RATHER THAN SHIP FILES: this application ships no binary music assets, and a sample
/// that needs some cannot be run by anyone who does not have them. Everything here is written from
/// arithmetic, so the sample is self-contained on every platform and every checkout, and the
/// generated files are ordinary <c>.wav</c> / <c>.mid</c> / <c>.sfz</c> that can be opened in any
/// editor to see what the engine was given.
/// </para>
// ...
/// <para>
/// TWO OF THE ASSETS ARE FOLDERS, NOT FILES. A <c>.dspreset</c> points at sample files beside it,
/// and a stems export is a set of files that belong together and are named for each other. Both are
/// written as the real thing is laid out, because that is the part a game gets wrong.
/// </para>
```

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/MusicAssetFactory.cs
/// <summary>Where the generated assets live.</summary>
public static string AssetDirectory { get; } =
    Path.Combine(AppContext.BaseDirectory, "GeneratedMusic");

// ...

public static void EnsureAssets()
{
    Directory.CreateDirectory(AssetDirectory);

    // A chord that agrees with itself: C major, one layer per role.
    WriteIfMissing(StemPaths[0], () => Pad(new[] { 261.63, 329.63, 392.00 }));
    WriteIfMissing(StemPaths[1], () => Pulse(65.41, notesPerBar: 4, duty: 0.45));
    WriteIfMissing(StemPaths[2], () => Arpeggio(new[] { 523.25, 659.25, 783.99, 659.25 }));

    // ...

    EnsureInstrument();
    EnsureMidi();
    EnsureDecentSamplerInstrument();
    EnsureTempoChangeMidi();
    EnsureStemsExport();
}

private static void WriteIfMissing(string path, Func<float[]> render)
{
    if (File.Exists(path))
    {
        return;
    }

    WaveFileWriter.CreateWaveFile16(path, new BufferSampleProvider(render(), SampleRate, 2));
}
```

The two folder-shaped assets are where the recipe earns its keep. An instrument
preset is written into its own folder with the samples it points at beside it, and
the export is written under the file-naming convention a real download uses:

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/MusicAssetFactory.cs
// A .dspreset is not one file: it POINTS AT sample files beside it, so the folder is as much
// part of the instrument as the XML is. Written here the same way as everything else, so the
// sample still ships no binary assets.
private static void EnsureDecentSamplerInstrument()
{
    var instrumentFolder = Path.GetDirectoryName(DecentSamplerPresetPath);
    var samplesFolder = Path.Combine(instrumentFolder, "Samples");
    Directory.CreateDirectory(samplesFolder);

    var samplePath = Path.Combine(samplesFolder, "bell.wav");
    // ...
}

// ----- the stems export -----

// A folder shaped exactly like a stems download: "<Title> (<Stem>).wav" files side by side, all
// the same length, rate and channel count, with the song's MIDI beside them. It is written at
// 48 kHz on purpose - a real download is, and this sample pins the device to 44.1 kHz, so the
// stems rate-convert as they decode rather than being rejected for disagreeing.
private static void EnsureStemsExport()
{
    Directory.CreateDirectory(StemsExportFolder);

    var beats = StemsBeatTimes();

    WriteStemIfMissing("Vocals", () => StemsPad(beats));
    WriteStemIfMissing("Drums", () => StemsPulse(beats, frequency: 180, gain: 0.30, decay: 26));
    WriteStemIfMissing("Bass", () => StemsPulse(beats, frequency: 65.41, gain: 0.34, decay: 6));

    EnsureStemsMidi();
}

private static void WriteStemIfMissing(string stemName, Func<float[]> render)
{
    var path = Path.Combine(StemsExportFolder, $"Fake Song ({stemName}).wav");

    if (!File.Exists(path))
    {
        WaveFileWriter.CreateWaveFile16(path,
            new BufferSampleProvider(render(), StemsExportSampleRate, 2));
    }
}
```

**Where to look.**
`GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/MusicAssetFactory.cs`
`GameEngineMusicDemo/tests/libs/GameEngineMusicDemo.Game.Tests/MusicAssetFactoryTests.cs`

**Sharp edges.**
- Write beside the executable through `AppContext.BaseDirectory`, never the working
  directory, and skip anything already there so only the first run pays. Deleting
  the folder is then the way to have it written again.
- Generate the layouts, not just the bytes: a preset with its samples folder, an
  export whose files are named for each other with its grid file beside them. The
  layout is the part an application gets wrong, and a flat folder of correct files
  proves nothing.
- Make the generated inputs disagree with the application on purpose where the
  application claims to cope - a different sample rate, a tempo that changes
  partway through - so the coping path runs on every machine rather than only on
  the one that had the real files.
- A format's own rules still apply: a note is two events, and the export step here
  sorts and closes a track without releasing anything, so a note written without
  its off event is still sounding at the end of the file and the reader reports it.
  Looping audio gets a very short fade at each end so the seam does not click.

### Bind a native driver by its bare name and resolve it yourself at run time

**When you want this.** The application talks to a native library that is
installed on the machine rather than shipped with the application - a device
driver, a vendor runtime - and it is not reliably anywhere the default probe
looks. Unlike
[Fan native packages out across the heads](BLUEPRINTS-ProjectLayoutAndPackaging.md#fan-native-packages-out-across-the-heads)
and
[Add the native assets a head would have supplied](BLUEPRINTS-Testing.md#add-the-native-assets-a-head-would-have-supplied),
there is no package to reference and nothing to copy to the output: the library
must be found where the user's own installation put it.

**The MVVM shape.** Not a view-model concern. One interop library holds the
declarations and one static loader holds the search. Every entry point calls the
loader's registration method first, so no caller has to remember to.

**Code.**

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData.Ps2000/Interop/Ps2000Api.cs
private const string Driver = Ps2000DriverLoader.LibraryName;

/// <summary>
/// Prepares the driver for use. Call before the first P/Invoke.
/// </summary>
public static void Initialise() => Ps2000DriverLoader.EnsureRegistered();

// ...

[DllImport(Driver, EntryPoint = "ps2000_open_unit")]
public static extern short ps2000_open_unit();
```

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData.Ps2000/Interop/Ps2000DriverLoader.cs
public static void EnsureRegistered()
{
    if (_registered) { return; }

    lock (SyncRoot)
    {
        if (_registered) { return; }

        NativeLibrary.SetDllImportResolver(typeof(Ps2000DriverLoader).Assembly, Resolve);
        _registered = true;
    }
}
```

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData.Ps2000/Interop/Ps2000DriverLoader.cs
private static IntPtr Resolve(string libraryName, Assembly assembly, DllImportSearchPath? searchPath)
{
    if (!string.Equals(libraryName, LibraryName, StringComparison.OrdinalIgnoreCase))
    {
        return IntPtr.Zero;
    }

    string fileName = DriverFileName;
    foreach (string directory in GetSearchPaths())
    {
        string candidate = Path.Combine(directory, fileName);
        if (!File.Exists(candidate)) { continue; }

        //Loading by absolute path also lets the OS resolve the driver's own
        //  dependencies (picoipp.dll on Windows) from beside it, which a
        //  plain name-based load would not do.
        if (NativeLibrary.TryLoad(candidate, out IntPtr handle))
        {
            LoadedFrom = candidate;
            return handle;
        }
    }

    //Fall through to the default probe, which covers the case where the
    //  driver has been copied next to the executable, put on PATH, or -- on
    //  Linux -- registered with the system loader by its package.
    return IntPtr.Zero;
}
```

Naming the library by its bare name is what lets one assembly serve every
operating system, which is why the project targets the plain framework rather
than the Windows-flavored one:

```xml
<!-- From CodeBrix.Samples/PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData.Ps2000/PicoScope.Brix.ScopeData.Ps2000.csproj -->
<!--
  Plain net10.0, not net10.0-windows: nothing in here is Windows-specific. The
  P/Invokes bind to the same ps2000 entry points on every operating system
  (ps2000.dll on Windows, libps2000.so on Linux), and the only per-OS code is
  where Ps2000DriverLoader looks for the driver.
-->
```

**Where to look.**
`PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData.Ps2000/Interop/Ps2000DriverLoader.cs`
`PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData.Ps2000/Interop/Ps2000Api.cs` and
`PicoScope.Brix.ScopeData.Ps2000.csproj`

**Sharp edges.**
- The resolver is registered per assembly, and it must be registered before the
  first call into that assembly's declarations. Calling it from every entry
  point, behind a flag and a lock, is cheaper than documenting the rule.
- Load by absolute path. A name-based load leaves the library's own dependencies
  to the default search, and a vendor library that sits beside its dependency in
  an unusual folder will not find it.
- Returning zero from the resolver means "I have nothing", not "fail": the
  runtime then runs its own probe, which is the normal path on a system whose
  package manager registered the library properly.
- Keep, and report, the path that was actually loaded. When the answer is wrong,
  the loaded path is the first thing anyone needs.
- A 32-bit host against a 64-bit library fails with a bad-image error rather
  than a missing-library error, and the two send you looking in different
  places.
- Do not commit the driver or bundle it. Record in the notices file that it is
  loaded at run time and never redistributed.

### Keep a third-party API inside one library with PrivateAssets and a module initializer

**When you want this.** One library is meant to be the only place a third-party
API is ever named - a device SDK, a daemon client, a vendor object model - and
you want that boundary enforced by the compiler rather than by review. A
downstream project that reaches past the library should fail to build, not merely
be frowned upon in a pull request.

**The MVVM shape.** Not a view-model concern. The library takes the package
reference with `PrivateAssets=all`, exposes its own data transfer types at the
seam and maps into them, so no third-party type crosses the boundary either.
Everything above it - the Core library, the heads, the other libraries and the
test projects - sees only the library's own surface.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/RedisSetupTool/src/libs/RedisSetupTool.DockerManagement/RedisSetupTool.DockerManagement.csproj
     (package ids and versions elided - see the project's csproj) -->
<!-- The CodeBrix Docker library - the whole reason this library exists. PrivateAssets=all keeps
     the reference from flowing to RedisSetupTool.Core and the heads, so the boundary is
     enforced by the compiler rather than by discipline: a downstream project that names a
     CodeBrix.Docker type fails with CS0234. -->
<ItemGroup>
  <PackageReference Include="(the CodeBrix Docker package)">
    <PrivateAssets>all</PrivateAssets>
  </PackageReference>
</ItemGroup>

<!-- PrivateAssets=all also stops the RUNTIME asset flowing, which would leave every consumer
     with a missing CodeBrix.Docker.dll at load time. Re-publish just the assembly as a
     copy-to-output item so consumers get the file without getting the compile-time reference.
     The assembly still does not appear in the consumer's deps.json, which is why
     DockerAssemblyResolver hooks AssemblyLoadContext to find it at load time. -->
<Target Name="FlowDockerAssemblyToConsumers" BeforeTargets="GetCopyToOutputDirectoryItems" DependsOnTargets="ResolveReferences">
  <ItemGroup>
    <AllItemsFullPathWithTargetPath Include="@(ReferencePath-&gt;WithMetadataValue('Filename', 'CodeBrix.Docker'))">
      <TargetPath>CodeBrix.Docker.dll</TargetPath>
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </AllItemsFullPathWithTargetPath>
  </ItemGroup>
</Target>
```

Copying the file out is only half of it. The consumer's dependency manifest still
does not mention the assembly, so the default load context will not find it; the
library closes that gap itself, once, in the one place that knows where its
private copy sits.

```csharp
// From CodeBrix.Samples/RedisSetupTool/src/libs/RedisSetupTool.DockerManagement/DockerAssemblyResolver.cs
//A module initializer is the trigger, not a static constructor on DockerManager: the runtime has to
//  resolve CodeBrix.Docker while it prepares that constructor's body, which is earlier than the
//  constructor's first statement. The module initializer runs before any code in this assembly does,
//  so the hook is always in place by then.
internal static class DockerAssemblyResolver
{
    private const string DockerAssemblyName = "CodeBrix.Docker";

    private static int _registered;

    //CA2255 warns that module initializers belong in application code. This is the one case the
    //  rule cannot cover: the hook has to be installed before any code in THIS assembly runs, and
    //  only this assembly knows where its private copy of CodeBrix.Docker.dll sits.
#pragma warning disable CA2255
    [ModuleInitializer]
    internal static void EnsureRegistered()
    {
        if (Interlocked.Exchange(ref _registered, 1) == 0)
        {
            AssemblyLoadContext.Default.Resolving += ResolveDockerAssembly;
        }
    }
#pragma warning restore CA2255

    private static Assembly ResolveDockerAssembly(AssemblyLoadContext context, AssemblyName name)
    {
        if (!string.Equals(name?.Name, DockerAssemblyName, StringComparison.Ordinal))
        {
            return null;
        }

        var directory = Path.GetDirectoryName(typeof(DockerAssemblyResolver).Assembly.Location);
        if (string.IsNullOrEmpty(directory))
        {
            return null;
        }

        var candidate = Path.Combine(directory, DockerAssemblyName + ".dll");
        return File.Exists(candidate) ? context.LoadFromAssemblyPath(candidate) : null;
    }
}
```

**Where to look.**
`RedisSetupTool/src/libs/RedisSetupTool.DockerManagement/RedisSetupTool.DockerManagement.csproj`
`RedisSetupTool/src/libs/RedisSetupTool.DockerManagement/DockerAssemblyResolver.cs` and
`Models/`, `Mapping/` (the data transfer types and the mappers that keep third-party
types off the seam)

**Sharp edges.**
- The private reference stops the runtime asset flowing as well as the
  compile-time one. Without the re-publish target the application builds cleanly
  and fails at load time, which is the worst place to find out.
- The timing is the whole trick. The runtime resolves the referenced assembly
  while it prepares the body of the first method that mentions one of its types,
  which is earlier than that method's first statement - so a static constructor on
  the facade is too late and a module initializer is not.
- Register the resolving handler once and guard it, because a module initializer
  can run more than once in a process that loads the assembly into more than one
  context.
- `PrivateAssets=all` alone does not hold the boundary: if the library returns a
  third-party type from a public method, every consumer needs the reference back.
  Publish your own types at the seam and map into them.

### Ship a data corpus as content items and find it under the application base directory

**When you want this.** Your sample or tool has to have something real to open the
moment it starts - clips, documents, tables, fixtures - and you want it to work
the same way beside every head's executable and beside the test binary, with no
configuration file, no installer step and no search of the file system. This is the
copied-to-output counterpart of
[Embed an asset with an explicit logical name and load it by reflection](BLUEPRINTS-ProjectLayoutAndPackaging.md#embed-an-asset-with-an-explicit-logical-name-and-load-it-by-reflection):
embed what the code reads as a stream, copy what a person browses, a library opens
by path, or a test compares against on disk.

**The MVVM shape.** Not a view-model concern in itself. The data lives under the
Core library that every head references, as ordinary content copied to the output
folder; a static class in the library that owns the feature resolves it under
`AppContext.BaseDirectory` and answers "is it there" with a path or null. The view
model asks that class once at startup and turns a null into a sentence a person can
act on.

**Code.**

```xml
<!-- From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/SimpleCbxVideoPlayer.Core.csproj -->
<!--
  The video corpus and the colour lookup tables the application plays and grades with. They are DATA:
  nothing here is compiled, and every head that references this project gets its own copy beside its
  executable, which is where SampleAssets looks for them. An Android application has no folder beside its
  executable to copy into, so the Android head packs this same folder into its APK instead and copies it
  out on first start (see SimpleCbxVideoPlayer.Android).
-->
<ItemGroup>
  <None Include="Assets\**\*" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/Assets/SampleAssets.cs
/// <remarks>
/// The corpus is ordinary data that the Core project copies to the output folder, so it sits beside the
/// running executable under <c>Assets/</c> - no configuration file, no search of the file system, and the
/// same layout on every head and in the test run. A copy of the application that has lost its
/// <c>Assets</c> folder finds nothing, which is why the user interface says so rather than failing.
/// </remarks>
public static class SampleAssets
{
    /// <summary>The video corpus, relative to the folder the application runs from.</summary>
    public const string AuthoringRelativePath = "Assets/authoring";

    /// <summary>The colour-lookup-table corpus, relative to the folder the application runs from.</summary>
    public const string LutsRelativePath = "Assets/LUTs";

    /// <summary>Finds the corpus beside the running application.</summary>
    /// <returns>The folder the corpus sits in, or null when the application carries no corpus.</returns>
    public static string FindAssetsRoot() => FindAssetsRoot(AppContext.BaseDirectory);

    /// <summary>Finds the corpus beside a folder of your choosing.</summary>
    /// <param name="applicationFolder">The folder the corpus is expected to sit in.</param>
    /// <returns>The folder itself when it holds the corpus, and null when it does not.</returns>
    public static string FindAssetsRoot(string applicationFolder)
    {
        if (string.IsNullOrWhiteSpace(applicationFolder)) { return null; }

        return Directory.Exists(GetAuthoringFolder(applicationFolder)) ? applicationFolder : null;
    }
    // ...
}
```

```csharp
// From CodeBrix.Samples/SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/ViewModels/MainViewModel.cs
private void LoadCorpus()
{
    var assetsRoot = SampleAssets.FindAssetsRoot();

    if (assetsRoot == null)
    {
        CorpusText = "The sample corpus was not found. The application plays the files under "
            + $"{SampleAssets.AuthoringRelativePath}, which is copied to the folder it runs from, so a "
            + "copy that has lost that folder has nothing to open.";
        return;
    }
    // ...
}
```

The test project links the same folder rather than keeping a second copy, so the
tests read the files the application reads, at the same relative paths:

```xml
<!-- From CodeBrix.Samples/SimpleCbxVideoPlayer/tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/SimpleCbxVideoPlayer.SkiaVideo.Tests.csproj -->
<!--
  The corpus the application ships, laid out beside the test binary exactly as it is laid out beside a
  head's executable, so the catalogue tests read the same files at the same relative paths the running
  application does. It is linked rather than copied: there is one corpus in this application.
-->
<ItemGroup>
  <None Include="..\..\..\src\SimpleCbxVideoPlayer.Core\Assets\**\*" Link="Assets\%(RecursiveDir)%(Filename)%(Extension)" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

**Where to look.**
`SimpleCbxVideoPlayer/src/SimpleCbxVideoPlayer.Core/SimpleCbxVideoPlayer.Core.csproj`
`SimpleCbxVideoPlayer/src/libs/SimpleCbxVideoPlayer.SkiaVideo/Assets/SampleAssets.cs` and
`tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/SimpleCbxVideoPlayer.SkiaVideo.Tests.csproj`
`SimpleCbxVideoPlayer/tests/libs/SimpleCbxVideoPlayer.SkiaVideo.Tests/SampleAssetsTests.cs`

**Also shown by.**
`BrixInvaders/src/BrixInvaders.Core/BrixInvaders.Core.csproj`,
`BrixInvaders/src/libs/BrixInvaders.Assets/Packs/KenneyPacks.cs` and
`BrixInvaders/tests/libs/BrixInvaders.Assets.Tests/BrixInvaders.Assets.Tests.csproj`
(the corpus is five downloaded zips, copied as `None` items rather than content
because the platform build targets re-root a non-head project's copy-to-output
content under its assembly name; `DefaultFolder` resolves them under
`AppContext.BaseDirectory`, and the test project links the same folder in the
same layout)

**Sharp edges.**
- Resolve from `AppContext.BaseDirectory`, never from the current directory: a
  shortcut, a debugger or a test runner can start a process anywhere.
- Put the content on the library every head references and let the copy fan out;
  one glob item then feeds six output folders, and a new head needs no build edit.
- Keep the relative path as a constant and build every other path from it, so the
  message shown when nothing is found names the same path the code looked in.
- Make "the folder is missing" a normal answer - a null and a sentence - rather
  than an exception. A copy that lost its content should still start and say what
  is wrong.
- Link the folder into the test project with the same relative layout rather than
  copying it; two corpora drift, and the drift shows up as a test that passes
  against files the application never sees.
- Preserve-newest keeps incremental builds cheap; a corpus of any size copied on
  every build is felt immediately.

### Depend on a native runtime the user installs instead of shipping a package

**When you want this.** A library you reference needs a native runtime on some
operating systems and not on others, and redistributing it is the wrong answer -
because of its license, its size, or because the machine usually has it already.
This is the opposite arrangement from
[Fan native packages out across the heads](BLUEPRINTS-ProjectLayoutAndPackaging.md#fan-native-packages-out-across-the-heads):
nothing in the build declares the dependency at all.

**The MVVM shape.** Not a view-model concern on the packaging side. The half that
is: a missing runtime has to arrive as a state the view model reports, not an
exception at startup, because the application must still open, still list what it
can, and still say what is wrong on a machine that does not have it.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/WebcamViewer/src/WebcamViewer.Core/WebcamViewer.Core.csproj
     (package ids and versions elided - see the project's csproj) -->
<ItemGroup>
  <!-- ... CodeBrix.Platform, the Open Sans font package, the generic host and console logging ... -->

  <!-- Webcam capture: device enumeration, live BGRA frames, in-memory photos -->
  <!-- ... the CodeBrix.Webcam package. This is the whole declaration: no native payload
       package here or on any head, because on Linux and macOS the capture session opens
       through a native media runtime the user installs. -->

  <!-- PNG encoding for the frame-photo feature -->
  <!-- ... the CodeBrix.Imaging package ... -->
</ItemGroup>
```

Because the build says nothing about it, the notices file and the README are the
only places the dependency is written down, and the notices entry has to be
explicit that it is not redistributed:

```text
// From CodeBrix.Samples/WebcamViewer/THIRD-PARTY-NOTICES.txt
------------------------------------------------------------------------
Native media runtime (not bundled; installed by the user)
------------------------------------------------------------------------
On Linux and macOS the webcam library opens a capture session through the
native libvlc runtime, which is published separately by VideoLAN under the
GNU Lesser General Public License, version 2.1 or later. It is NOT bundled
with, or redistributed by, this repository: on Linux it is installed with the
system package manager, and on macOS it is supplied by an installed VLC media
player application. On Windows no native runtime is used at all - capture
goes through the operating system's own media engine. "VideoLAN", "VLC" and
"LibVLC" are trademarks of VideoLAN; this sample is not affiliated with or
endorsed by VideoLAN.
```

The application-side half is one catch, placed where the runtime is first needed:

```csharp
// From CodeBrix.Samples/WebcamViewer/src/WebcamViewer.Core/ViewModels/MainViewModel.cs
        _session = _cameras.OpenSession(camera.Device);
        // ...
    }
    catch (Exception e)
    {
        StatusText = $"Could not start '{camera?.Device.FriendlyName}': {e.Message}";
    }
```

**Where to look.**
`WebcamViewer/src/WebcamViewer.Core/WebcamViewer.Core.csproj`
`WebcamViewer/THIRD-PARTY-NOTICES.txt` and
`WebcamViewer/README.md` (the prerequisites list, per operating system)

**Sharp edges.**
- Separate what works without the runtime from what does not, and say so. Here
  device enumeration works everywhere, so the dropdown fills on a machine with no
  runtime and the failure only appears when a session is started - which is
  exactly where the catch has to be.
- The notices entry says who publishes the runtime, under what license, that it is
  not redistributed, how it is obtained on each operating system, and that the
  names are trademarks the sample is not affiliated with. Leaving any of those out
  is what makes the file useless later.
- The README carries the install instruction per operating system, including the
  one where there is nothing to install. A reader on the platform that needs
  nothing should be told that explicitly rather than left to infer it.
- Operating-system consent is the same kind of undeclared dependency: a head run
  from the command line inherits the terminal's camera permission, while the same
  head packaged as a bundle has to declare its own usage descriptions or be
  refused. Neither is visible in any project file.

### Link shared source files into each head and select the stack with a symbol

**When you want this.** An application with heads on more than one UI stack keeps
some plain `.cs` files - a view model, a canvas subclass, a helper - in one folder
and compiles them into every head, rather than shipping them as a library. This is
the loose-file counterpart to
[Share App xaml and the views across heads with a shared project](BLUEPRINTS-ProjectLayoutAndPackaging.md#share-app-xaml-and-the-views-across-heads-with-a-shared-project),
which carries the XAML: a shared project is all-or-nothing, while an explicit
compile item is decided one file at a time, per project.

**The MVVM shape.** The `Shared` folder holds the source; each project names the
files it needs with a compile item and a link path, and defines the preprocessor
symbol that says which UI stack it is. The files themselves branch on the symbol
where the stacks genuinely differ and nowhere else.

**Code.**

```xml
<!-- From CodeBrix.Samples/PainDiagram/CodeBrixPlatform/PainDiagram.Core/PainDiagram.Core.csproj -->
<PropertyGroup>
  <!-- ... -->
  <!-- HAS_CODEBRIXPLATFORM selects the SKCanvasElement base for the shared DrawingCanvas
       (defined in both PainDiagram.Core.csproj and PainDiagram.Core.Android.csproj) -->
  <DefineConstants>$(DefineConstants);HAS_CODEBRIXPLATFORM</DefineConstants>
</PropertyGroup>
<!-- ... -->

<ItemGroup>
  <Compile Include="..\..\Shared\Drawing\DrawingCanvas.cs" Link="Drawing\DrawingCanvas.cs" />
  <Compile Include="..\..\Shared\Drawing\DrawingCanvasBinder.cs" Link="Drawing\DrawingCanvasBinder.cs" />
  <Compile Include="..\..\Shared\Helpers\FileDialogHelper.cs" Link="Helpers\FileDialogHelper.cs" />
  <Compile Include="..\..\Shared\Helpers\HostHelper.cs" Link="Helpers\HostHelper.cs" />
  <Compile Include="..\..\Shared\ViewModels\MainViewModel.cs" Link="ViewModels\MainViewModel.cs" />
</ItemGroup>
```

The native WinUI head links four of those five files, because its own save path does
not go through the file-dialog helper, and defines a different symbol. (That head and
the native WPF one are disabled for now; this describes them as they are when
enabled.)

```xml
<!-- From CodeBrix.Samples/PainDiagram/PainDiagram.WinUI/PainDiagram.WinUI.csproj -->
    <!-- HAS_WINUI selects the SKXamlCanvas base for the shared DrawingCanvas -->
    <DefineConstants>$(DefineConstants);HAS_WINUI</DefineConstants>
  </PropertyGroup>
  <!-- ... -->
  <ItemGroup>
    <Compile Include="..\Shared\Drawing\DrawingCanvas.cs" Link="Drawing\DrawingCanvas.cs" />
    <Compile Include="..\Shared\Drawing\DrawingCanvasBinder.cs" Link="Drawing\DrawingCanvasBinder.cs" />
    <Compile Include="..\Shared\Helpers\HostHelper.cs" Link="Helpers\HostHelper.cs" />
    <Compile Include="..\Shared\ViewModels\MainViewModel.cs" Link="ViewModels\MainViewModel.cs" />
  </ItemGroup>
```

A linked file branches on the symbol only where the stacks disagree - here the way
the canvas is painted, because an `SKCanvasElement` renders itself where the native
canvases raise a paint event, and the pointer events, because WPF has mouse events
instead - and the branches are kept next to each other in one method so a change to one is made in
sight of the other:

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

#if (HAS_CODEBRIXPLATFORM || HAS_WINUI)
    canvas.PointerPressed += (_, e) =>
    {
        // ...
    };

    // ... PointerMoved, PointerReleased, PointerCaptureLost and SizeChanged ...
#else
    canvas.MouseDown += (_, e) =>
    {
        // ...
    };

    // ... MouseMove, MouseUp and LostMouseCapture ...
#endif
}
```

**Where to look.**
`PainDiagram/Shared/` and the compile items in
`CodeBrixPlatform/PainDiagram.Core/PainDiagram.Core.csproj`,
`PainDiagram.WinUI/PainDiagram.WinUI.csproj` and
`PainDiagram.Wpf/PainDiagram.Wpf.csproj`
`WikipediaPublisher/Shared/` and the same items in its Core, WinUI and Wpf projects

**Also shown by.**
`JustBetweenUs`, whose heads rewrite their own root namespace instead so the
linked files land where the head expects them.

**Sharp edges.**
- Linked source has no transitive closure. When a shared file starts calling
  another shared helper, every project that links the first has to link the second
  as well, or that head alone stops compiling - and when a head stops calling one,
  its link is dead weight worth removing.
- The link path is what puts the file in a sensible folder in the editor; without
  it the file appears at the project root, which is how duplicate-looking trees
  start.
- One symbol per stack, defined in exactly one project each, and written down in a
  comment beside the definition. Adding a head means deciding which symbol it
  defines before anything else.
- A linked file compiles into every consuming assembly, so anything it reads at run
  time - an embedded resource, a resource name - has to exist in each of them.
- Keep the branch as small as the difference. A file where the whole body is
  duplicated under `#if` is two files that have not admitted it yet.

### Keep a library's public surface to the one type its host drives

**When you want this.** A library wraps something large and unruly - an embedded
interpreter, a device driver, a guest program - and you want the application to
hold exactly one object with an obvious lifecycle, while the tests still reach
everything inside.

**The MVVM shape.** One public class with the few members its host needs - a
start and a dispose, plus a replaceable quit action, a readiness flag and a
diagnostic event - and everything else in the library internal. The page or the view model drives the
facade; the test project reaches past it through the internals attribute, so
testability costs nothing in public surface.

**Code.**

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/RuntimeHost.cs
/// <summary>
/// The application-facing owner of the DRAKON Tcl runtime. UI code holds one of
/// these and drives its <see cref="Start"/>/<see cref="Dispose"/> lifecycle, so
/// ...
/// </summary>
public sealed class RuntimeHost : IDisposable
{
    private DrakonRuntime _runtime;
    // ...
    /// <summary>
    /// Creates and starts the DRAKON runtime inside the given host view. Call
    /// once, from the UI thread, after the host has loaded (its tree and
    /// dispatcher exist). Subsequent calls are ignored.
    /// </summary>
    /// <param name="host">The loaded Tk host view.</param>
    public void Start(TkHostView host)
    {
        if (host == null) { throw new ArgumentNullException(nameof(host)); }
        if (_runtime != null) { return; }

        _runtime = new DrakonRuntime();
        _runtime.Diagnostic += OnDiagnostic;
        _runtime.Start(host, code =>
        {
            Action<int> quit = QuitAction;
            if (quit != null) { quit(code); }
        });
    }
    // ...
    /// <summary>
    /// Stops the Tcl thread and disposes the runtime. Safe to call more than
    /// once, and safe to call when <see cref="Start"/> was never called.
    /// </summary>
    public void Dispose()
    {
        DrakonRuntime runtime = _runtime;
        _runtime = null;
        if (runtime != null) { runtime.Dispose(); }
    }
}
```

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs
internal sealed class DrakonRuntime : IDisposable
{
    // ...
    public void Start(TkHostView host, Action<int> onQuit)
    // ...
    internal void StartDirect(string assetsDirectory)
    // ...
    internal string EvaluateScriptForTest(string script)
    // ...
}
```

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/InternalsVisibleTo.cs
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DRAKON.Brix.TclBridge.Tests")]
```

**Where to look.**
`DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/RuntimeHost.cs` and
`src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs`
`DRAKON.Brix/src/DRAKON.Brix.UI/Views/MainPage.xaml.cs` (the page holds one
`RuntimeHost` field and calls the two members from its loaded and unloaded events)

**Sharp edges.**
- The facade is where the lifecycle rules live: a second start is ignored and a
  second disposal is safe, so the page can wire both to events that may fire more
  than once. The internal runtime behind it is written for one call of each.
- The application code never names the internal type, which is what lets the
  library change how the work is done without touching a head.
- Tests reach the internal entry points through
  [Expose library internals to its test project](BLUEPRINTS-Testing.md#expose-library-internals-to-its-test-project),
  which is the whole reason a second public entry point is not needed for them.
- Resist widening it early. Putting the facade behind an interface and a
  registration method is the right move the moment a second implementation or a
  second consumer exists, and premature before that - the note saying so belongs
  in the library, not in a commit message.
