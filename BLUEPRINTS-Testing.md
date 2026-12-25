# CodeBrix.Samples Blueprints: Testing

These recipes cover getting a sample application under test when the
interesting code lives behind a running application host, a native library
or a real graphics stack. They start with the organizing constraint that
a SimpleViewModel cannot be constructed outside a running host, so the
rules move into plain classes a test can reach, then work through test
project setup: the family runner conventions, the property that swaps real
CodeBrix.Platform assemblies in for the reference ones, the native packages a
head would otherwise have supplied, and exposing library internals to the test
assembly. From there they show fixtures and test doubles - shared expensive
fixtures, synthetic inputs built rather than committed, stub message handlers,
mocks over rendering and API seams - along with headless graphics testing,
golden-image comparison, opt-in live tests, isolating a process-global store,
and proving that a library's own registration method registers what it
promises. They go on to the runs that need the whole application: a scripted
run on a real head, kept in a library behind a narrow interface onto the page,
and an open-ended diagnostic hook that drives a live application from an
environment variable. A pair after that is about assertions that can be exact:
fixtures pinned to fixed identifiers and a fixed timestamp, so the suite can
assert the sentence a generator wrote and the file name it suggested, and a
parser driven through a counting sink so its grammar is tested with no output
document at all. Three more come from a game: a whole game session walked
through its screens against a recording fake for every seam it takes, every
asset key read back by reflection and proved against the real asset zips, and
an autopilot that plays the running game through the player's own input path
while its saves are kept apart. The final four drive an application's real
screens through the PlayTest head: a fake service put in at the application's
own DI boundary before any view model is built, one shared fixture that
launches once per test class and gives each test a fresh page, a launch-once
fixture that resets the live page when a process-wide engine starts only once,
and a mouse button held down until a game that samples its input has seen it.
One more replaces the frame clock itself, so a PlayTest steps time by hand and
checks a countdown or a pause to the frame.
Reach for this file when you are adding a test project to an application, or
when something you need to prove will not run in a bare test host.

This file is one of the CodeBrix.Samples blueprints. The [index](BLUEPRINTS-Index.md)
lists every recipe across all of the blueprint files and explains the
conventions the code blocks follow.

## Recipes in this file

- [Keep view model rules in a plain class so they can be tested](#keep-view-model-rules-in-a-plain-class-so-they-can-be-tested)
- [Set up an xUnit v3 test project for a CodeBrix library](#set-up-an-xunit-v3-test-project-for-a-codebrix-library)
- [Build a test project against real CodeBrix Platform assemblies](#build-a-test-project-against-real-codebrix-platform-assemblies)
- [Add the native assets a head would have supplied](#add-the-native-assets-a-head-would-have-supplied)
- [Expose library internals to its test project](#expose-library-internals-to-its-test-project)
- [Test a service the way the container builds it](#test-a-service-the-way-the-container-builds-it)
- [Route logging from the code under test into test output](#route-logging-from-the-code-under-test-into-test-output)
- [Share one expensive fixture across every test class that needs it](#share-one-expensive-fixture-across-every-test-class-that-needs-it)
- [Build the binary inputs your tests need instead of committing them](#build-the-binary-inputs-your-tests-need-instead-of-committing-them)
- [Generate real media clips from a synthetic source](#generate-real-media-clips-from-a-synthetic-source)
- [Read a committed fixture from beside the test binary](#read-a-committed-fixture-from-beside-the-test-binary)
- [Test a document renderer against the object model it produces](#test-a-document-renderer-against-the-object-model-it-produces)
- [Assert on a generated document without a golden file](#assert-on-a-generated-document-without-a-golden-file)
- [Make live tests opt in and keep them out of the default run](#make-live-tests-opt-in-and-keep-them-out-of-the-default-run)
- [Test an HTTP client offline with a stub handler](#test-an-http-client-offline-with-a-stub-handler)
- [Mock a rendering or API seam with CodeBrix TestMocks](#mock-a-rendering-or-api-seam-with-codebrix-testmocks)
- [Test GL code headlessly with a surfaceless EGL context](#test-gl-code-headlessly-with-a-surfaceless-egl-context)
- [Prove every graphics backend with the same mirrored suite](#prove-every-graphics-backend-with-the-same-mirrored-suite)
- [Pin a fixed bug with a regression test that says why it is shaped that way](#pin-a-fixed-bug-with-a-regression-test-that-says-why-it-is-shaped-that-way)
- [Compare rendered images pixel by pixel](#compare-rendered-images-pixel-by-pixel)
- [Point a process-global store at a throwaway folder in tests](#point-a-process-global-store-at-a-throwaway-folder-in-tests)
- [Drive a scripted end-to-end run of the whole application](#drive-a-scripted-end-to-end-run-of-the-whole-application)
- [Run one boot sequence hosted on a thread and inline for tests](#run-one-boot-sequence-hosted-on-a-thread-and-inline-for-tests)
- [Copy a gold master fixture before a test that writes to it](#copy-a-gold-master-fixture-before-a-test-that-writes-to-it)
- [Check audible-only behavior with an opt-in unattended walkthrough](#check-audible-only-behavior-with-an-opt-in-unattended-walkthrough)
- [Ship a simulator that enforces the real device's limits rather than a stub](#ship-a-simulator-that-enforces-the-real-devices-limits-rather-than-a-stub)
- [Make a byte pump testable by writing to a sink interface instead of a control](#make-a-byte-pump-testable-by-writing-to-a-sink-interface-instead-of-a-control)
- [Move a scripted run into the library behind a surface interface](#move-a-scripted-run-into-the-library-behind-a-surface-interface)
- [Prove a registration extension registers what it promises](#prove-a-registration-extension-registers-what-it-promises)
- [Drive a running application from an environment variable and report to the log](#drive-a-running-application-from-an-environment-variable-and-report-to-the-log)
- [Pin every fixture to fixed ids and a fixed timestamp so tests can assert exact sentences](#pin-every-fixture-to-fixed-ids-and-a-fixed-timestamp-so-tests-can-assert-exact-sentences)
- [Test a parser through a counting sink that produces no document](#test-a-parser-through-a-counting-sink-that-produces-no-document)
- [Drive a game session through recording fakes for every seam it takes](#drive-a-game-session-through-recording-fakes-for-every-seam-it-takes)
- [Read every asset key back by reflection and prove each one against the real zips](#read-every-asset-key-back-by-reflection-and-prove-each-one-against-the-real-zips)
- [Let an autopilot play through the player's input path and keep its saves apart](#let-an-autopilot-play-through-the-players-input-path-and-keep-its-saves-apart)
- [Replace a service at the DI boundary before the view models are built](#replace-a-service-at-the-di-boundary-before-the-view-models-are-built)
- [Share one launch and reset per test with the SampleFixture base class](#share-one-launch-and-reset-per-test-with-the-samplefixture-base-class)
- [Launch once and reset the live page for a process-wide engine](#launch-once-and-reset-the-live-page-for-a-process-wide-engine)
- [Hold a mouse button until the game sees it](#hold-a-mouse-button-until-the-game-sees-it)
- [Step a hand driven frame ticker so a PlayTest checks timing to the frame](#step-a-hand-driven-frame-ticker-so-a-playtest-checks-timing-to-the-frame)

## Related blueprints

- [BLUEPRINTS-MVVM.md](BLUEPRINTS-MVVM.md) - shows the view model and command shapes these tests are built to reach around
- [BLUEPRINTS-ProjectLayoutAndPackaging.md](BLUEPRINTS-ProjectLayoutAndPackaging.md) - the src/tests/libs layout and native asset references these test projects mirror
- [BLUEPRINTS-GraphicsAndRendering.md](BLUEPRINTS-GraphicsAndRendering.md) - the renderers and backends the headless and golden-image recipes exercise
- [BLUEPRINTS-SettingsAndPersistence.md](BLUEPRINTS-SettingsAndPersistence.md) - the settings store whose real data the throwaway-folder recipe keeps tests away from

---

## Testing

### Keep view model rules in a plain class so they can be tested

**When you want this.** You want your rules covered, and a `SimpleViewModel`
cannot be constructed without a running application host.

**The MVVM shape.** Every decision lives in a static class of plain methods over
plain values; the view model is a thin observable wrapper that calls them and
raises change notifications. The view model keeps the wiring, the collections and
the commands; the class keeps the answers.

**Code.**

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/libs/CodeBrixVideoTool.Playback/Services/PlaybackSelection.cs
/// <remarks>
/// The rules live here rather than inside the view model because a view model derived from the
/// platform's SimpleViewModel cannot be constructed without a running application host, and rules
/// that cannot be tested are rules that quietly stop being true. The view model is a thin observable
/// wrapper over this.
/// </remarks>
public static class PlaybackSelection
{
    /// <summary>Whether the in-application player can open a file at all.</summary>
    /// <param name="item">What probing found in the file, or null.</param>
    /// <returns>True when the player can open it.</returns>
    public static bool CanOpen(SourceMediaInfo item) =>
        item is not null && MediaFormats.IsPlayable(item.Format);

    /// <summary>
    /// Why a file is not being played, in a sentence that says what to do about it instead of only
    /// what went wrong.
    /// </summary>
    /// <param name="item">What probing found in the file.</param>
    /// <returns>The sentence to show.</returns>
    /// <exception cref="ArgumentNullException">The item is null.</exception>
    public static string DescribeUnplayable(SourceMediaInfo item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return $"{MediaFormats.DisplayName(item.Format)} is not played in this application - " +
               "import it to one of the five supported formats first.";
    }

    // ... BuildChapterRows, BuildCaptionRows, ShouldShowChapters, ShouldShowCaptions, DescribeOpened ...
}
```

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/libs/CodeBrixVideoTool.Playback/ViewModels/PlaybackViewModel.cs
public void Open(SourceMediaInfo item)
{
    Close();

    if (item is null)
    {
        return;
    }

    CurrentItem = item;

    if (!PlaybackSelection.CanOpen(item))
    {
        IsUnplayableFormat = true;
        StatusText = PlaybackSelection.DescribeUnplayable(item);
        return;
    }

    if (surface is null)
    {
        StatusText = "The player is not ready yet.";
        return;
    }

    StatusText = $"Opening {item.FileName}...";
    surface.Open(item.Path);
}
```

**Where to look.**
`CodeBrixVideoTool/src/libs/CodeBrixVideoTool.Playback/Services/PlaybackSelection.cs`
`CodeBrixVideoTool/src/libs/CodeBrixVideoTool.Playback/ViewModels/PlaybackViewModel.cs`
`CodeBrixVideoTool/tests/libs/CodeBrixVideoTool.Playback.Tests/PlaybackSelectionTests.cs`

**Sharp edges.**
- The constraint is stated in three places in that application - the two class
  remarks and the test project file comment - which is a good sign it is the real
  organizing principle.
- The parts that cannot be reduced this way (the panel itself, the player element)
  are covered by a scripted run on a real head instead; see the last blueprint in
  this area.

### Set up an xUnit v3 test project for a CodeBrix library

**When you want this.** You are adding the first test project to an application
and want it to match the family conventions and actually be discovered.

**The MVVM shape.** Not applicable; project setup. A `global.json` at the
application root selects the runner for every project below it.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/PalmVisualizer.Rendering.Tests.csproj
     (package ids and versions elided - see the project's csproj) -->
<PropertyGroup>
  <TargetFramework>net10.0</TargetFramework>
  <!-- xUnit.net v3 test projects are self-executing binaries and
       must build as Exe; run via Microsoft.Testing.Platform,
       matching the CodeBrix family test convention. -->
  <OutputType>Exe</OutputType>
  <UseMicrosoftTestingPlatformRunner>true</UseMicrosoftTestingPlatformRunner>
</PropertyGroup>

<ItemGroup>
  <ProjectReference Include="..\..\..\src\libs\PalmVisualizer.Rendering\PalmVisualizer.Rendering.csproj" />
</ItemGroup>

<ItemGroup>
  <PackageReference Include="(xunit.v3, xunit.runner.visualstudio, Microsoft.NET.Test.Sdk)" />
  <PackageReference Include="(SilverAssertions)" />
</ItemGroup>
```

```text
// From CodeBrix.Samples/PalmVisualizer/global.json
{
    "test": {
        "runner": "Microsoft.Testing.Platform"
    }
}
```

Test bodies follow the family style - `<Class>Tests.cs`, snake_case method names,
`//Arrange` / `//Act` / `//Assert` comments, and the assertions library's
`Should()`:

```csharp
// From CodeBrix.Samples/PalmVisualizer/tests/libs/PalmVisualizer.Camera.Tests/WebcamCaptureServiceTests.cs
[Fact]
public void TryCopyLatestFrame_returns_false_before_any_frame()
{
    //Arrange
    using var service = new WebcamCaptureService();
    byte[] buffer = null;

    //Act
    bool copied = service.TryCopyLatestFrame(ref buffer, out int width, out int height);

    //Assert
    copied.Should().Be(false);
    width.Should().Be(0);
    height.Should().Be(0);
}
```

**Where to look.**
`PalmVisualizer/global.json` and the three project files under
`PalmVisualizer/tests/libs/`
`PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/PdfSideBySide.PdfRender.Tests.csproj`
`KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.Rendering.Tests/KenneyAssetBrowser.Rendering.Tests.csproj`

**Also shown by.**
`NotionDocumentCreator`, `WebcamPainter`, `Pinta.Brix`, `CodeBrixVideoTool` -
these test projects carry the same two properties and
the same comment. (`JustBetweenUs/tests/JustBetweenUs.Encryption.Tests` and
`WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests` set
neither property explicitly.)
`InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/InannaOctaquetra.Reading.Tests.csproj`
and `InannaOctaquetra/global.json`
(the runner selected once for the whole folder in `global.json` and again in the
csproj, whose `AssemblyName` carries a comment pinning it to the exact name the
library's `InternalsVisibleTo` grants)
`BrixInvaders/tests/libs/BrixInvaders.Game.Tests/BrixInvaders.Game.Tests.csproj`
and `AssemblyInfo.cs` (the same two properties and comment, plus the music
packages' model and SoundFont copy switched off because no test loads them, and
parallelization turned off for the whole assembly because the settings store and
the log sink are process-global)

**Sharp edges.**
- The output type must be `Exe`. The comment appears in every one of these
  projects: xUnit v3 test projects are self-executing binaries, and a library
  test project will not run.
- Because the runner is the Microsoft Testing Platform, an option that `dotnet test`
  does not know is handed to the test executable, and an executable that does not
  know it either stops there, so the run reports zero tests. MSBuild's `-m` is one:
  build first, then test with `--no-build`. In a folder with more than one solution
  file, name the project with `--project` or the solution with `--solution`.
- An application folder's own `global.json` selects the runner for every test
  project below it, even one that sets no property. BrixInvaders has no such file:
  its test projects rely on their properties, and on the `global.json` at the root
  of the repository. Give a new application the file shown above.
- Every async test passes `TestContext.Current.CancellationToken` to the method
  under test; it satisfies the analyzer that flags a missing token and makes the
  test cancellable. A test that waits on a background thread passes it to the
  wait as well.
- Enabling nullable annotations in a test project is worth a comment when the
  library under test is annotated, or a ported test file raises a wave of
  warnings about redundant annotations.

### Build a test project against real CodeBrix Platform assemblies

**When you want this.** Your test project references a library that references
CodeBrix.Platform, and calls into platform types.

**The MVVM shape.** Not a view-model concern. One project property.

**Code.**

```xml
<!-- From CodeBrix.Samples/Pinta.Brix/tests/libs/Pinta.Brix.Engine.Tests/Pinta.Brix.Engine.Tests.csproj -->
<!-- The published CodeBrix.Platform nuget ships REFERENCE assemblies in
     lib/; every method body throws NotSupportedException("Ref assembly").
     Application heads get the real implementations swapped in
     automatically, plain test projects do NOT. This is the lever that
     swaps them in, and without it every text-layout call would compile
     cleanly and then throw on first use. -->
<CodeBrixRuntimeIdentifier>skia</CodeBrixRuntimeIdentifier>
```

```xml
<!-- From CodeBrix.Samples/CodeBrixVideoTool/tests/libs/CodeBrixVideoTool.Playback.Tests/CodeBrixVideoTool.Playback.Tests.csproj -->
<!-- ... Note that even
     with the real assemblies present a SimpleViewModel cannot be constructed here, because its
     dispatcher needs a running application host; the view models are exercised by the
     application's own scripted run instead, and the rules under them live in plain classes
     these tests can reach. -->
<CodeBrixRuntimeIdentifier>skia</CodeBrixRuntimeIdentifier>
```

**Where to look.**
`Pinta.Brix/tests/libs/Pinta.Brix.Engine.Tests/Pinta.Brix.Engine.Tests.csproj`
`Pinta.Brix/tests/libs/Pinta.Brix.Effects.Tests/Pinta.Brix.Effects.Tests.csproj`
`CodeBrixVideoTool/tests/libs/` (both project files)

**Sharp edges.**
- Without the property, platform calls compile cleanly and then throw at run time.
  The failure looks like a test bug rather than a build-configuration one.
- The property does not lift the view-model construction limit: a `SimpleViewModel`
  still needs a running application host. Put the rules in plain classes (first
  blueprint in this area) and drive the view models from a scripted run (last
  blueprint in this area).

### Add the native assets a head would have supplied

**When you want this.** Your library binds to a native runtime - the Skia and
HarfBuzz inside CodeBrix.GraphicsCore, computer vision - and the tests exercise it
for real.

**The MVVM shape.** Not a view-model concern. The test project references the
native package for the current operating system, with an MSBuild platform
condition.

**Code.**

```xml
<!-- Adapted from CodeBrix.Samples/WebcamPainter/tests/libs/WebcamPainter.Vision.Tests/WebcamPainter.Vision.Tests.csproj
     (package IDs and versions removed - see the project's csproj) -->
<ItemGroup>
  <!-- The tests run real TFLite inference - the native OpenCV library must be present -->
  <PackageReference Include="(OpenCV native, Linux x64)"   Condition="$([MSBuild]::IsOSPlatform('Linux'))" />
  <PackageReference Include="(OpenCV native, Windows x64)" Condition="$([MSBuild]::IsOSPlatform('Windows'))" />
  <PackageReference Include="(OpenCV native, macOS arm64)" Condition="$([MSBuild]::IsOSPlatform('OSX'))" />
  <PackageReference Include="(OpenCV native, macOS x64)"   Condition="$([MSBuild]::IsOSPlatform('OSX'))" />
</ItemGroup>
```

```xml
<!-- Adapted from CodeBrix.Samples/Pinta.Brix/tests/libs/Pinta.Brix.Engine.Tests/Pinta.Brix.Engine.Tests.csproj
     (package IDs and versions removed - see the project's csproj) -->
<!-- The engine's CodeBrix.GraphicsCore reference is managed-only: an application head brings the
     native libraries (the Skia renderer and HarfBuzz) itself, a bare test project names the
     platform package of the machine it runs on. -->
<PackageReference Include="(GraphicsCore native, Linux x64)"   Condition="$([MSBuild]::IsOSPlatform('Linux'))" />
<PackageReference Include="(GraphicsCore native, macOS arm64)" Condition="$([MSBuild]::IsOSPlatform('OSX'))" />
<PackageReference Include="(GraphicsCore native, Windows x64)" Condition="$([MSBuild]::IsOSPlatform('Windows'))" />
```

**Where to look.**
`WebcamPainter/tests/libs/WebcamPainter.Vision.Tests/` and
`WebcamPainter.Painting.Tests/` project files
`Pinta.Brix/tests/libs/Pinta.Brix.Engine.Tests/Pinta.Brix.Engine.Tests.csproj`
`KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.Rendering.Tests/KenneyAssetBrowser.Rendering.Tests.csproj`
`PalmVisualizer/tests/libs/PalmVisualizer.Rendering.Tests/PalmVisualizer.Rendering.Tests.csproj`

**Also shown by.**
`BrixInvaders/tests/libs/BrixInvaders.Game.Tests/BrixInvaders.Game.Tests.csproj`
(the Linux Skia native for tests that only build engine draw lists: a text or
picture command holds a real typeface or image, so the game's painter tests need
the native library although nothing is ever rendered)

**Sharp edges.**
- In a running application the head's runtime package supplies these; a bare test
  host does not. The list is exactly what your library touches: the
  CodeBrix.GraphicsCore platform package for anything that rasterizes or lays out
  text (one package holds both natives), the vision native for anything that infers.
- Each native package is for one operating system and one architecture. Naming only
  the x64 one is enough until the tests run on an arm64 machine; PalmVisualizer and
  WebcamPainter name both for the libraries that draw, under one operating-system
  condition.
- Shader tests are worth this on their own: compiling and evaluating real shader
  source on raster surfaces needs the native library present, with no engine, no
  window and no GPU.

### Expose library internals to its test project

**When you want this.** A library keeps its implementation types internal and you
want to unit test them without widening the public surface.

**The MVVM shape.** One file per library, named after what it does, with one
attribute naming that library's test project.

**Code.**

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Vision/InternalsVisibleTo.cs
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("PalmVisualizer.Vision.Tests")]
```

```csharp
// From CodeBrix.Samples/PalmVisualizer/src/libs/PalmVisualizer.Vision/Internal/PalmDetector.cs
/// <summary>Exposed for unit tests: the anchor grid's X centers.</summary>
internal static float[] TestAnchorsX => AnchorsX;

/// <summary>Exposed for unit tests: the anchor grid's Y centers.</summary>
internal static float[] TestAnchorsY => AnchorsY;
```

**Where to look.**
`PalmVisualizer/src/libs/*/InternalsVisibleTo.cs`
`WebcamPainter/src/libs/*/InternalsVisibleTo.cs`
`Pinta.Brix/src/libs/Pinta.Brix.Engine/InternalsVisibleTo.cs`
`WikipediaPublisher/WikipediaPublisher.RenderArticle/InternalsVisibleTo.cs`

**Also shown by.**
`NotionDocumentCreator`, `KenneyAssetBrowser`, `CodeBrixVideoTool`,
`PolyHavenBrowser` (where it is also what lets a test reach the client factory's
internal constructor).
`InannaOctaquetra/src/libs/InannaOctaquetra.Reading/InternalsVisibleTo.cs`
(its own file at the library root holding nothing but the attribute, which is
what makes the interpretation templates, the page-flow cursor and the PDF palette
testable while they stay off the public surface)
`BrixInvaders/src/libs/BrixInvaders.Music/InternalsVisibleTo.cs` (with the
documented internal test accessor `MusicSetup.ResetForTesting`, which lets
`MusicSetupTests` run the once-only registration again, and the internal
constructor of the per-sector music entry)

**Sharp edges.**
- Every library that has tests carries the file, even one whose tests only touch
  public members; the convention is applied uniformly.
- When a test needs a value that is otherwise private, add a documented internal
  test accessor rather than making the field itself visible.
- Factoring one step of an expensive operation into an internal static method -
  compiling a shader, loading an embedded model - is what lets the test call it
  with nothing else running.

### Test a service the way the container builds it

**When you want this.** Unit tests that resolve the service under test the same
way the application does, with the same constructor dependencies.

**The MVVM shape.** A reusable test fixture base builds a small service
collection, exposes a typed resolve method, and offers one virtual registration
hook. The test project subclasses it once and registers what its tests need; test
classes take the subclass as a class fixture.

**Code.**

```csharp
// From CodeBrix.Samples/JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/EncryptionTestingFixture.cs
public class EncryptionTestingFixture : SimpleTestFixture
{
    protected override void RegisterCustomServices(
        IServiceCollection services,
        IHostEnvironment environment,
        IConfiguration config,
        Func<IServiceProvider> serviceResolver)
    {
        //Register my custom testing services here
        services.AddSingleton<IEncryptionService>(_ =>
            new EncryptionService(serviceResolver().GetService<ILogger<EncryptionService>>()));
    }
}
```

```csharp
// From CodeBrix.Samples/JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/Services/EncryptionServiceTests.cs
public class EncryptionServiceTests : IClassFixture<EncryptionTestingFixture>
{
    private readonly EncryptionTestingFixture _fixture;
    private readonly ITestOutputHelper _output;

    private IEncryptionService GetService() => _fixture.GetService<IEncryptionService>() as EncryptionService;

    public EncryptionServiceTests(EncryptionTestingFixture fixture,
        ITestOutputHelper output)
    {
        _fixture = fixture ?? throw new ArgumentNullException(nameof(fixture));
        _output = new SimpleTestOutputHelper(output);

        fixture.CreateAndRegisterLogger<EncryptionService>(_output);
    }

    private string CleanLineEndings(string text) => 
        (string.IsNullOrEmpty(text)) 
            ? text 
            : text.Replace("\r\n", "\n");

    [Fact]
    public void can_get_service() => GetService().Should().NotBeNull();

    [Fact]
    public async Task GetDefaultKey_retrieves_key() =>
        (await GetService().GetDefaultKey()).Should().NotBeNullOrEmpty();
    // ...
}
```

```xml
<!-- From CodeBrix.Samples/JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/JustBetweenUs.Encryption.Tests.csproj -->
<!-- Every configuration: EncryptionServiceTests uses the shared SimpleTestOutputHelper /
     CreateAndRegisterLogger helpers unconditionally, and those compile only under this symbol.
     A Debug-only define made the project fail to build in Release. -->
<PropertyGroup>
  <DefineConstants>$(DefineConstants);SIMPLE_OUTPUT_LOGGING</DefineConstants>
</PropertyGroup>

<ItemGroup>
  <Compile Include="..\..\Shared\Testing\SimpleTestFixture.cs" Link="SimpleTestFixture.cs" />
</ItemGroup>
```

**Where to look.**
`JustBetweenUs/Shared/Testing/SimpleTestFixture.cs`
`JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/EncryptionTestingFixture.cs`
`JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/Services/EncryptionServiceTests.cs`

**Also shown by.**
`WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/` (the same
fixture file, linked in).

**Sharp edges.**
- The fixture is a single file linked into the test project, not a package, and it
  is feature-gated by two compilation constants - one for the test-output logging,
  one for an HTTP client factory stub. Define the one your test classes rely on, in
  every configuration: classes that use the gated types unconditionally do not
  compile without it.
- The fixture also scans its own assembly for registration classes and calls their
  registration methods after checking that each names this fixture, which gives a
  second hook for tests that want their setup in a separate file.
- It reads optional settings files from the working directory and honors the
  environment name variable, defaulting to Development.
- Resolving a type that was never registered throws rather than returning null, so
  a missing registration fails the test with a readable message.

### Route logging from the code under test into test output

**When you want this.** The service under test logs through a logger abstraction
and you want those lines in the test report.

**The MVVM shape.** The fixture holds a logger factory that wraps the test
framework's output helper; the test class registers a logger for the type it is
testing in its constructor, and the fixture hands that logger out whenever the
container is asked for a logger.

**Code.**

```csharp
// From CodeBrix.Samples/JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/Services/EncryptionServiceTests.cs
_output = new SimpleTestOutputHelper(output);

fixture.CreateAndRegisterLogger<EncryptionService>(_output);
```

```csharp
// From CodeBrix.Samples/JustBetweenUs/Shared/Testing/SimpleTestFixture.cs
private void WriteText(string text, bool withEndOfLine = false)
{
    if (text != null)
    {
        // ...
        if (AlwaysWriteToConsole
            || (_wrappedOutput == null)
            || (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))) //Need to write test output to console on Linux
        {
            if (withEndOfLine) { Console.WriteLine(text); }
            else { Console.Write(text); }
        }
        else
        {
            try
            {
                //Note: writing to ITestOutputHelper can fail if the test has already completed
                if (withEndOfLine) { _wrappedOutput.WriteLine(text); }
                else { _wrappedOutput.Write(text); }
            }
            catch (Exception)
            {
                if (withEndOfLine) { Console.WriteLine(text); }
                else { Console.Write(text); }
            }
        }
    }
}
```

**Where to look.**
`JustBetweenUs/Shared/Testing/SimpleTestFixture.cs`
`JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/Services/EncryptionServiceTests.cs`

**Sharp edges.**
- Two platform notes are baked into the wrapper: the test output helper does not
  reliably reach the console on Linux, so output goes to the console there
  instead; and writing to it after a test has completed throws, so every write is
  wrapped and falls back to the console.
- The logger registration refuses an open generic type, because the logger key is
  built from the type's full name.
- Diagnostic output is also how a probe-style test earns its place: writing
  environment strings through the output helper lets an environment-specific
  failure be pinned before anyone edits platform code.

### Share one expensive fixture across every test class that needs it

**When you want this.** Setup that takes real work - generating media, running
imports, probing the results - and must not run once per test class.

**The MVVM shape.** Not a view-model concern. An async-lifetime fixture plus a
collection definition; each test class takes the fixture in its constructor.

**Code.**

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/tests/libs/CodeBrixVideoTool.Processing.Tests/SampleMediaFixture.cs
public sealed class SampleMediaFixture : IAsyncLifetime
{
    public string Root { get; } = Path.Combine(
        Path.GetTempPath(), "CodeBrixVideoTool.Tests", Guid.NewGuid().ToString("N"));

    // ... Mp4Path, CaptionsPath, ChaptersPath, RichMp4Path, Mode2Path, Mode1Path,
    //     MasterPath, AlphaMovPath, AlphaMasterPath ...

    public async ValueTask InitializeAsync()
    {
        // ... register the video-processing engine, and the AV1 decoder a master's MP4 export needs ...
        Directory.CreateDirectory(Root);

        await SampleClipFactory.WriteMp4Async(Mp4Path, Width, Height, Duration).ConfigureAwait(false);
        SampleClipFactory.WriteWebVtt(CaptionsPath, Duration);
        SampleClipFactory.WriteChapterMetadata(ChaptersPath, Duration);
        await SampleClipFactory.WriteAlphaMovAsync(AlphaMovPath, Width, Height, Duration).ConfigureAwait(false);

        // ... mux the three into RichMp4Path ...

        var probe = new MediaProbe();
        var runner = new ConversionRunner();

        RichMp4Info = await probe.ProbeAsync(RichMp4Path, CancellationToken.None).ConfigureAwait(false);
        AlphaMovInfo = await probe.ProbeAsync(AlphaMovPath, CancellationToken.None).ConfigureAwait(false);

        await ImportAsync(runner, RichMp4Info, MediaFormatKind.CodeBrixMode2, Mode2Path).ConfigureAwait(false);
        await ImportAsync(runner, RichMp4Info, MediaFormatKind.CodeBrixMode1, Mode1Path).ConfigureAwait(false);
        await ImportAsync(runner, RichMp4Info, MediaFormatKind.CodeBrixMaster, MasterPath).ConfigureAwait(false);
        await ImportAsync(runner, AlphaMovInfo, MediaFormatKind.CodeBrixMaster, AlphaMasterPath).ConfigureAwait(false);

        Mode2Info = await probe.ProbeAsync(Mode2Path, CancellationToken.None).ConfigureAwait(false);
        Mode1Info = await probe.ProbeAsync(Mode1Path, CancellationToken.None).ConfigureAwait(false);
        MasterInfo = await probe.ProbeAsync(MasterPath, CancellationToken.None).ConfigureAwait(false);
        AlphaMasterInfo = await probe.ProbeAsync(AlphaMasterPath, CancellationToken.None).ConfigureAwait(false);
        // ...
    }

    public ValueTask DisposeAsync()
    {
        try
        {
            if (Directory.Exists(Root))
            {
                Directory.Delete(Root, true);
            }
        }
        catch (IOException)
        {
            //A temporary folder that will not delete is not worth failing a test run over.
        }

        return ValueTask.CompletedTask;
    }
}

/// <summary>Shares one <see cref="SampleMediaFixture" /> across every test class that needs media.</summary>
[CollectionDefinition(Name)]
public sealed class SampleMediaCollection : ICollectionFixture<SampleMediaFixture>
{
    public const string Name = "sample media";
}
```

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/tests/libs/CodeBrixVideoTool.Processing.Tests/ConversionRunnerTests.cs
[Collection(SampleMediaCollection.Name)]
public class ConversionRunnerTests
{
    private readonly SampleMediaFixture media;

    public ConversionRunnerTests(SampleMediaFixture media) => this.media = media;

    [Theory]
    [InlineData(MediaFormatKind.Matroska)]
    [InlineData(MediaFormatKind.WebM)]
    [InlineData(MediaFormatKind.CodeBrixMode1)]
    [InlineData(MediaFormatKind.CodeBrixMode2)]
    [InlineData(MediaFormatKind.CodeBrixMaster)]
    public async Task an_import_writes_every_one_of_the_five_formats(MediaFormatKind destination)
    {
        //Arrange
        var output = Path.Combine(media.Root, "import-" + destination + MediaFormats.Extension(destination));
        var plan = ConversionPlanner.Create(media.RichMp4Info, destination, output, null);

        //Act
        var outcome = await new ConversionRunner()
            .RunAsync(plan, null, TestContext.Current.CancellationToken);

        //Assert
        outcome.Succeeded.Should().BeTrue(outcome.Failure ?? "");
        File.Exists(output).Should().BeTrue();
        outcome.SizeInBytes.Should().BeGreaterThan(0);
    }
    // ...
}
```

**Where to look.**
`CodeBrixVideoTool/tests/libs/CodeBrixVideoTool.Processing.Tests/SampleMediaFixture.cs`
`CodeBrixVideoTool/tests/libs/CodeBrixVideoTool.Processing.Tests/ConversionRunnerTests.cs`

**Sharp edges.**
- Keep the collection name as a constant on the definition class, so the attribute
  on each test class cannot be misspelled.
- Let the fixture's own setup use the production code path, so a break in the
  pipeline fails setup loudly rather than one test obscurely.
- The fixture writes everything under one uniquely named temporary folder and
  deletes it on disposal, swallowing the delete failure.

### Build the binary inputs your tests need instead of committing them

**When you want this.** You are testing a reader, a decoder or a renderer, and you
do not want binary fixtures in the repository.

**The MVVM shape.** Not applicable. A small internal builder in the test project
writes exactly the input each test needs, in memory or into a throwaway folder.

**Code.**

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.Rendering.Tests/TestData/TestAssets.cs
/// <summary>Builders for tiny in-memory test assets (no files on disk, no network).</summary>
internal static class TestAssets
{
    /// <summary>Encodes an SKBitmap-drawn solid-color PNG.</summary>
    public static byte[] BuildPng(int width, int height, SKColor color)
    {
        using var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Unpremul));
        bitmap.Erase(color);
        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(SKEncodedImageFormat.Png, 100);
        return encoded.ToArray();
    }

    /// <summary>
    /// Builds a single-triangle .glb via CodeBrix.Graphics3D.Gltf2: vertices (0,0,0), (1,0,0),
    /// (0,1,0) with a red, double-sided material, optionally translated.
    /// </summary>
    public static byte[] BuildTriangleGlb(Vector3? translation = null)
    {
        // ...
    }
    // ...
}
```

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.AssetRead.Tests/TestZipBuilder.cs
internal static class TestZipBuilder
{
    /// <summary>
    /// Writes a zip file containing the given entries.
    /// </summary>
    /// <param name="zipPath">The full path of the zip file to create.</param>
    /// <param name="entries">Entry path → entry bytes.</param>
    public static void Build(string zipPath, IReadOnlyDictionary<string, byte[]> entries)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(zipPath)!);
        using var fileStream = File.Create(zipPath);
        using var zipStream = new ZipOutputStream(fileStream);
        foreach (var (entryPath, bytes) in entries)
        {
            zipStream.PutNextEntry(new ZipEntry(entryPath) { Size = bytes.Length });
            zipStream.Write(bytes, 0, bytes.Length);
            zipStream.CloseEntry();
        }

        zipStream.Finish();
    }

    /// <summary>Encodes text as UTF-8 bytes for an entry.</summary>
    public static byte[] Text(string text) => Encoding.UTF8.GetBytes(text);
}
```

```csharp
// From CodeBrix.Samples/PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/Helpers/TestPdfs.cs
/// <summary>A fresh, empty temp folder for one test's files.</summary>
public static string CreateTempFolder()
{
    var folder = Path.Combine(Path.GetTempPath(), "PdfSideBySide.PdfRender.Tests", Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(folder);
    return folder;
}

/// <summary>
/// Writes a PDF with pageCount pages to folder as fileName; every page carries a
/// filled rectangle placed by page number so the pages are not blank.
/// </summary>
public static string WriteSamplePdf(string folder, string fileName, int pageCount)
{
    using var document = new PdfDocument();
    for (var i = 0; i < pageCount; i++)
    {
        var page = document.AddPage();
        using var graphics = XGraphics.FromPdfPage(page);
        graphics.DrawRectangle(XBrushes.Black, new XRect(50, 50 + i * 20, 200, 30));
    }

    var path = Path.Combine(folder, fileName);
    document.Save(path);
    return path;
}
```

**Where to look.**
`KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.Rendering.Tests/TestData/TestAssets.cs`
`KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.AssetRead.Tests/TestZipBuilder.cs`
`PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/Helpers/TestPdfs.cs`
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/TestData/TestAssets.cs`

**Also shown by.**
`PolyHavenBrowser_viewer_only` (its test assets hand-encode high-dynamic-range
image bytes as well as building a model file).

**Sharp edges.**
- A synthetic document has to differ page by page, or "different pages render to
  different images" is not testable; draw something placed by the page index.
- A fixture with whole-inch page dimensions lets the renderer tests assert exact
  pixel sizes rather than a tolerance.
- Give every test that writes files its own uniquely named folder, so tests using
  the same file name cannot collide and can run in parallel.
- Writing a deliberately corrupt input is how a warning path gets tested; the
  point of a warning list is that one bad file does not fail the whole load.
- A test project that builds an archive needs the compression library's writing
  side referenced explicitly, even when the library under test only reads.
- A fake image must be a real decodable image when the imaging back-end decodes
  eagerly; a placeholder byte array throws.
- Test classes that write files implement disposal and delete their temporary
  folder on a best-effort basis.
- A synthetic-document writer may reach its document library transitively; if that
  ever stops, the test project needs its own reference.

### Generate real media clips from a synthetic source

**When you want this.** You need real media to test against, and you do not want
binary files in the repository.

**The MVVM shape.** A factory in the production library, not the test project, so
the scripted run can use it too, writing clips from the media tool's own synthetic
sources into a folder the caller names.

**Code.**

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/libs/CodeBrixVideoTool.Processing/Samples/SampleClipFactory.cs
var filterGraph = string.Create(CultureInfo.InvariantCulture,
    $"testsrc2=size={width}x{height}:rate={frameRate}[out0]; sine=frequency=440:sample_rate=48000[out1]");

Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));

if (!ProcessingEngine.TryGetExternalTools(out var tools))
{
    //No FFmpeg test sources here (Android): draw the clip and write it through the engine's own writer.
    await Task.Run(() => DrawMp4(path, width, height, length, frameRate, cancellationToken), CancellationToken.None)
        .ConfigureAwait(false);
    return path;
}

var arguments = FfmpegLine.Start()
    .Add("-f lavfi").Add("-i").AddPath(filterGraph)
    .Add("-t " + Seconds(length))
    .Add("-c:v libx264")
    .Add("-crf 28")
    .Add("-preset ultrafast")
    .Add("-pix_fmt yuv420p")
    .Add("-c:a aac")
    .Add("-b:a 96k")
    .Add("-f mp4")
    .AddPath(path);

var run = await FfmpegLine.RunAsync(tools, arguments, TimeSpan.Zero, null, cancellationToken).ConfigureAwait(false);
```

**Where to look.**
`CodeBrixVideoTool/src/libs/CodeBrixVideoTool.Processing/Samples/SampleClipFactory.cs`
(`WriteMp4Async`, `WriteRichMp4Async`, `WriteWebVtt`, `WriteChapterMetadata`)

**Sharp edges.**
- The synthetic input is passed as an input with the filter-graph format forced
  (`-f lavfi`); the graph holds spaces, so it goes in through `AddPath`, which
  quotes it.
- Where the engine runs no FFmpeg (Android), the plain clip is drawn frame by
  frame and written, with its tone, through the contract's own standard writer -
  which every engine has. The clips that need FFmpeg's muxers (the one with
  captions and chapters, the one with an alpha channel) are refused there, and
  `SampleClipFactory.CanWriteRichClips` says so in advance.
- The interesting case is built in two passes: a plain clip, then a mux that adds
  a caption track and a chapter metadata file, copying the media rather than
  re-encoding it, with the metadata mapping pointing at the right input.
- The class documentation states the discipline: nothing is copied from anywhere
  and nothing is left behind - every clip is written where the caller asks.

### Read a committed fixture from beside the test binary

**When you want this.** One input really has to be a file a real tool produced -
a document, a photograph, a page of markup - and the tests need to find it.

**The MVVM shape.** Not applicable. Either copy it to the output folder and locate
it from the base directory, or embed it in the test assembly and read it through a
shared helper.

**Code.**

```xml
<!-- From CodeBrix.Samples/PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/PdfSideBySide.PdfRender.Tests.csproj -->
<!-- Real-world PDF the tests open and render (a WikipediaPublisher sample) -->
<ItemGroup>
  <None Include="assets\**" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

```csharp
// From CodeBrix.Samples/PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/Helpers/TestPdfs.cs
/// <summary>Full path of the <c>assets/Inanna.pdf</c> sample copied beside the test binary.</summary>
public static string InannaPath => Path.Combine(AppContext.BaseDirectory, "assets", "Inanna.pdf");
```

```xml
<!-- From CodeBrix.Samples/WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/WikipediaPublisher.RenderArticle.Tests.csproj -->
<ItemGroup>
  <!-- ... -->
  <Compile Include="..\..\Shared\Helpers\EmbeddedResourceHelper.cs" Link="Helpers\EmbeddedResourceHelper.cs" />
</ItemGroup>

<ItemGroup>
  <None Remove="Fixtures\cuneiform.html" />
  <EmbeddedResource Include="Fixtures\cuneiform.html" />
</ItemGroup>
```

```csharp
// From CodeBrix.Samples/WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/Internal/ArticleParserTests.cs
private const string FixtureResource = "WikipediaPublisher.RenderArticle.Tests.Fixtures.cuneiform.html";

private static string _fixtureHtml;

private static async Task<ParsedArticle> ParseFixture()
{
    _fixtureHtml ??= await EmbeddedResourceHelper.GetResourceAsString(
        FixtureResource, typeof(ArticleParserTests).Assembly);
    return new ArticleParser(FixtureUrl).Parse(_fixtureHtml);
}
```

**Where to look.**
`PdfSideBySide/tests/libs/PdfSideBySide.PdfRender.Tests/Helpers/TestPdfs.cs`
`WikipediaPublisher/Shared/Helpers/EmbeddedResourceHelper.cs`
`WebcamPainter/tests/libs/WebcamPainter.Vision.Tests/HandTrackerTests.cs`
`PalmVisualizer/tests/libs/PalmVisualizer.Vision.Tests/`

**Sharp edges.**
- A copied fixture needs both halves: the copy item in the project file and the
  base-directory lookup in the test. Either one alone fails at run time.
- An embedded resource is named by the default namespace with folder separators
  replaced by dots; the shared helper also offers a path-based overload and a
  name-lookup method for when the exact name is uncertain.
- Parse an embedded fixture once into a static field and reuse it across the tests
  in the class.
- The same helper family is what an embedded font resolver mirrors, so fixtures,
  licenses and fonts are all reached the same way.

### Test a document renderer against the object model it produces

**When you want this.** Your library builds a document rather than returning a
value, and you want tests that are fast, offline and specific.

**The MVVM shape.** A test helper builds a themed document, a section and a
renderer over a fresh context, then walks the produced object model (including
into table cells) so each test asserts on styles and text rather than on a
rendered file.

**Code.**

```csharp
// From CodeBrix.Samples/NotionDocumentCreator/tests/libs/NotionDocumentCreator.CreateDocument.Tests/TestDom.cs
/// <summary>Creates a styled document, one section, and a renderer over a fresh context.</summary>
public static (Document Document, Section Section, RenderContext Context, BlockRenderer Renderer)
    CreateRenderer(Action<RenderContext> configure = null)
{
    var theme = BookTheme.For(PageSizeOption.EightByTen);
    var document = new Document();
    BookStyles.Define(document, theme);
    var section = document.AddSection();
    var context = new RenderContext { Theme = theme };
    configure?.Invoke(context);
    return (document, section, context, new BlockRenderer(context));
}

/// <summary>Every paragraph in the section, including paragraphs inside table cells.</summary>
public static List<Paragraph> AllParagraphs(Section section) =>
    CollectParagraphs(section.Elements).ToList();

/// <summary>Every table in the section (top level only).</summary>
public static List<Table> AllTables(Section section) =>
    section.Elements.Cast<object>().OfType<Table>().ToList();

/// <summary>The concatenated plain text of one paragraph (line breaks become \n).</summary>
public static string TextOf(Paragraph paragraph) => TextOfElements(paragraph.Elements);
```

```csharp
// From CodeBrix.Samples/NotionDocumentCreator/tests/libs/NotionDocumentCreator.CreateDocument.Tests/BlockRendererTests.cs
private static (Section Section, RenderContext Context) Render(
    Action<RenderContext> configure, params NotionBlockNode[] nodes)
{
    var (_, section, context, renderer) = TestDom.CreateRenderer(configure);
    renderer.RenderPage(section, nodes);
    return (section, context);
    // ...
}

[Fact]
public void consecutive_paragraphs_get_the_classic_book_indent()
{
    //Act
    var (section, _) = Render(Para("First."), Para("Second."));

    //Assert
    var paragraphs = TestDom.AllParagraphs(section);
    paragraphs[0].Style.Should().Be("BodyOpen");
    paragraphs[1].Style.Should().Be("BodyIndented");
}
```

**Where to look.**
`NotionDocumentCreator/tests/libs/NotionDocumentCreator.CreateDocument.Tests/TestDom.cs`
`NotionDocumentCreator/tests/libs/NotionDocumentCreator.CreateDocument.Tests/BlockRendererTests.cs`
`NotionDocumentCreator/tests/libs/NotionDocumentCreator.CreateDocument.Tests/PageNumberingTests.cs`

**Sharp edges.**
- Walking the produced object model - including into table cells - is what makes
  the assertions specific: a style name and a string, not a rendered page.
- One helper that builds document, section, context and renderer together keeps
  every test's arrange step to a single line.
- Tests reach the internal renderer types only because the library exposes its
  internals to the test assembly.

### Assert on a generated document without a golden file

**When you want this.** You want the parse-compose-render path covered offline and
you have no golden output to compare against.

**The MVVM shape.** The test drives the internal classes directly, writes the
document to a folder under the test binary, and asserts on the file signature and
a lower bound on its size in pages.

**Code.**

```csharp
// From CodeBrix.Samples/WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/Services/ArticleRenderServiceTests.cs
[Fact]
public async Task Compose_and_render_fixture_offline_produces_multipage_pdf()
{
    //Arrange — parse the embedded article fixture (no network, no images)
    var html = await EmbeddedResourceHelper.GetResourceAsString(
        FixtureResource, typeof(ArticleRenderServiceTests).Assembly);
    var article = new ArticleParser(CuneiformUrl).Parse(html);
    article.Blocks.Should().NotBeEmpty();

    //Act — compose the book and render it to a PDF
    var composer = new BookComposer(article, BookTheme.For(PageSizeOption.EightByTen), DateTime.Now);
    var document = composer.Compose();
    var renderer = new PdfDocumentRenderer(unicode: true) { Document = document };
    renderer.RenderDocument();

    var outPath = Path.Combine(GetOutDirectory(), "cuneiform-offline.pdf");
    renderer.PdfDocument.Save(outPath);

    //Assert
    File.Exists(outPath).Should().BeTrue();
    VerifyPdfSignature(outPath);
    renderer.PdfDocument.PageCount.Should().BeGreaterThan(5);
    _output.WriteLine($"Rendered {renderer.PdfDocument.PageCount} pages to {outPath}");
}
```

**Where to look.**
`WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/Services/ArticleRenderServiceTests.cs`

**Also shown by.**
`InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/PdfReportBuilderTests.cs`
(the `%PDF-` signature, a plausible lower bound on length, `/Font` and `/Page`
present and the embedded typeface name found in the bytes - plus the comparative
assertions that a fuller reading produces a longer document than a single-card
one, which is how the sections are shown to be there at all without a fixture to
diff against)

**Sharp edges.**
- Asserting on the format signature plus a page count is a cheap, stable way to
  verify a generated document with no golden file to maintain.
- Write the output to a folder under the test binary's base directory, created by
  the test, so a failure leaves something to look at.
- Assertions about content that can change are written as lower bounds rather than
  equalities.

### Make live tests opt in and keep them out of the default run

**When you want this.** A few tests genuinely need the network or a real account,
and they must not fail the suite for anyone who does not have one.

**The MVVM shape.** Either the credentials come from environment variables and the
class skips itself when they are absent, or the live tests carry a category trait
and share one fixture so a filter can exclude the whole set.

**Code.**

```csharp
// From CodeBrix.Samples/NotionDocumentCreator/tests/libs/NotionDocumentCreator.CreateDocument.Tests/NotionDocumentServiceTests.cs
/// <summary>
/// Integration tests against the live Notion API. Opt-in: they skip unless both
/// NOTION_AUTH_TOKEN and NOTION_TEST_PAGE_ID environment variables are set (the
/// ...
/// </summary>
public class NotionDocumentServiceTests : IDisposable
{
    private readonly NotionDocumentService _service;
    private readonly string _authToken;
    private readonly string _testPageId;

    public NotionDocumentServiceTests()
    {
        _authToken = Environment.GetEnvironmentVariable("NOTION_AUTH_TOKEN");
        _testPageId = Environment.GetEnvironmentVariable("NOTION_TEST_PAGE_ID");

        Assert.SkipWhen(_authToken == null,
            "NOTION_AUTH_TOKEN environment variable is not set; skipping Notion integration tests.");
        Assert.SkipWhen(_testPageId == null,
            "NOTION_TEST_PAGE_ID environment variable is not set; skipping Notion integration tests.");

        _service = new NotionDocumentService();
    }
    // ...
    public void Dispose()
    {
        _service?.Dispose();
    }
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/Live/LiveApiFixture.cs
/// <summary>
/// Shares one factory and client across all live-API test classes so the whole live suite
/// reuses a single HTTP connection pool. Live tests carry
/// <c>[Trait("Category", "LiveApi")]</c> and can be excluded with
/// <c>dotnet test --filter Category!=LiveApi</c>.
/// </summary>
public sealed class LiveApiFixture : IDisposable
{
    public LiveApiFixture()
    {
        Factory = new DefaultPolyHavenClientFactory(new PolyHavenClientOptions
        {
            UserAgent = "PolyHavenBrowser.PolyHavenApiClient.Tests/1.0",
        });
        Client = Factory.GetClient();
    }
    // ...
}

[CollectionDefinition("LiveApi")]
public sealed class LiveApiCollection : ICollectionFixture<LiveApiFixture>;
```

```csharp
// From CodeBrix.Samples/WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/Services/ArticleRenderServiceTests.cs
//Regression for the "No readable article content" failure: the Uruk article carries more
//  than one .mw-parser-output container (a near-empty template wrapper plus the real body),
//  which used to make the parser walk the empty one and produce zero blocks. Fetches live
//  HTML and parses it WITHOUT downloading images, so it is fast.
[Theory]
[InlineData(UrukUrl, "Uruk")]
[InlineData(CuneiformUrl, "Cuneiform")]
public async Task Fetch_and_parse_finds_readable_content(string url, string expectedTitle)
```

**Where to look.**
`NotionDocumentCreator/tests/libs/NotionDocumentCreator.CreateDocument.Tests/NotionDocumentServiceTests.cs`
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/Live/`
`WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/Services/ArticleRenderServiceTests.cs`

**Also shown by.**
`PolyHavenBrowser_viewer_only` (the same fixture and trait, with the analyzer rule
about cancellation tokens suppressed in the project file and the reason written
down).

**Sharp edges.**
- Skipping in the constructor makes the whole class inert, so nobody has to
  remember an attribute per test.
- A live class takes the shared fixture and carries both the collection attribute
  and the category trait. The trait excludes nothing by itself: a run without a
  filter includes the live tests. Where they must stay out unless asked for, skip
  them on an environment variable, as the first excerpt does.
- Split the fast live test (fetch and parse, no downloads) from the slow
  end-to-end one, so a regression can be caught without paying for the rest.
- Assertions against live content are deliberately loose, because the content
  changes; assertions written against one specific account's data are a smoke test
  for that account rather than a portable suite.
- Keep an offline counterpart for the same code path - a stub handler, or a client
  pointed at a closed local port - so a normal run is entirely offline.
- The service under test is disposed by the test class, because the test class
  constructed it.

### Test an HTTP client offline with a stub handler

**When you want this.** Your API client should be almost entirely testable with no
network, including the exact URLs it builds.

**The MVVM shape.** A stub message handler that routes canned responses and
records every request, plus a tiny factory helper that wires it into the real
client.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/TestDoubles/TestClient.cs
internal static class TestClient
{
    public static (IPolyHavenApiClient Client, StubHttpMessageHandler Stub) Create(
        PolyHavenClientOptions? options = null)
    {
        var stub = new StubHttpMessageHandler();
        var factory = new DefaultPolyHavenClientFactory(stub, options);
        return (factory.GetClient(), stub);
    }
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/TestDoubles/StubHttpMessageHandler.cs
/// <summary>Serves <paramref name="json"/> for requests whose path-and-query matches exactly.</summary>
public void OnPath(string pathAndQuery, string json, HttpStatusCode statusCode = HttpStatusCode.OK) =>
    _routes.Add((
        request => request.RequestUri!.PathAndQuery == pathAndQuery,
        _ => new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        }));
```

**Where to look.**
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/TestDoubles/`
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/Unit/`

**Also shown by.**
`PolyHavenBrowser_viewer_only/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/TestDoubles/`
(with the canned JSON in its own file).

**Sharp edges.**
- Design the library so a test can hand it a handler: an internal constructor
  taking a message handler, reachable through the internals attribute, that never
  disposes what it was given.
- Recording the request URLs on the stub is what makes "did it build the right
  query string?" a one-line assertion.
- Return a not-found response naming the URL for anything unrouted, so a missing
  route reads as a missing route rather than as a client bug.

### Mock a rendering or API seam with CodeBrix TestMocks

**When you want this.** You want the code around an expensive or platform-bound
service covered without touching it.

**The MVVM shape.** This is the payoff for putting interfaces in front of the
concrete loader and renderer: the flow test needs neither a GPU nor a file on
disk.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/Mocked/MockedRenderingTests.cs
[Fact]
public void viewer_flow_loads_then_hands_the_model_to_the_renderer()
{
    //Arrange - the typical app flow: load a model, give it to the scene renderer
    var model = TestAssets.BuildTriangleModel();
    var loaderMock = new Mock<IModelLoader>(MockBehavior.Strict);
    loaderMock.Setup(l => l.LoadFile("model.glb")).Returns(model);

    var rendererMock = new Mock<IModelSceneRenderer>(MockBehavior.Strict);
    rendererMock.Setup(r => r.SetModel(model, true));

    //Act
    var loaded = loaderMock.Object.LoadFile("model.glb");
    rendererMock.Object.SetModel(loaded, frameCamera: true);

    //Assert
    loaderMock.VerifyAll();
    rendererMock.VerifyAll();
    rendererMock.VerifyNoOtherCalls();
}
```

**Where to look.**
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/Mocked/MockedRenderingTests.cs`
`PolyHavenBrowser_viewer_only/tests/libs/PolyHavenBrowser.PolyHavenApiClient.Tests/Mocked/`

**Sharp edges.**
- The mocks come from the CodeBrix TestMocks library, not a third-party mocking
  package.
- A mocked renderer can still hand out a real camera object, which is how pointer
  input wiring gets covered with no GPU at all.
- The loader interface exists in the production library specifically so the
  loading technology can be swapped or mocked; its own documentation comment says
  so.

### Test GL code headlessly with a surfaceless EGL context

**When you want this.** You want your renderer covered by real tests on a machine
or build agent with no window system.

**The MVVM shape.** A test double that creates the context and hands out the GL
object, plus a helper that skips cleanly when the machine cannot provide one.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/TestDoubles/EglTestContext.cs
private const string LibEgl = "libEGL.so.1";
private const int EGL_PLATFORM_SURFACELESS_MESA = 0x31DD;
// ...

// The core EGL 1.5 entry point: unlike eglGetPlatformDisplayEXT, this is a real
// exported symbol even under GLVND's dispatcher libEGL.
[DllImport(LibEgl)] private static extern IntPtr eglGetPlatformDisplay(int platform, IntPtr nativeDisplay, IntPtr attribs);
// ...

/// <summary>Tries to create a current GL context; returns <see langword="null"/> when the machine can't.</summary>
public static EglTestContext? TryCreate()
{
    if (!OperatingSystem.IsLinux())
    {
        return null;
    }

    try
    {
        var display = eglGetPlatformDisplay(EGL_PLATFORM_SURFACELESS_MESA, IntPtr.Zero, IntPtr.Zero);
        if (display == IntPtr.Zero || !eglInitialize(display, out _, out _))
        {
            return null;
        }
        // ... eglChooseConfig, eglCreateContext (client version 3), eglCreatePbufferSurface, eglMakeCurrent ...

        var gl = GL.GetApi(name => eglGetProcAddress(name));
        return new EglTestContext(display, context, surface, gl);
    }
    catch (DllNotFoundException)
    {
        return null;
    }
    catch (EntryPointNotFoundException)
    {
        return null;
    }
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/Gl/GlModelSceneRendererTests.cs
[Trait("Category", "RequiresGL")]
public class GlModelSceneRendererTests
{
    private static EglTestContext RequireGl()
    {
        var context = EglTestContext.TryCreate();
        Assert.SkipWhen(context is null, "No EGL/OpenGL stack available on this machine (install Mesa llvmpipe).");
        return context!;
        // ...
    }

    [Fact]
    public void renderer_initializes_and_renders_a_triangle_onto_the_background()
    {
        //Arrange
        using var egl = RequireGl();
        var gl = egl.Gl;
        const uint size = 64;
        var (fbo, colorRb, depthRb) = CreateFramebuffer(gl, size, size);

        var renderer = new GlModelSceneRenderer
        {
            BackgroundColor = (0f, 0f, 1f, 1f), // blue background, red triangle
        };

        try
        {
            //Act
            renderer.Initialize(gl);
            renderer.SetModel(TestAssets.BuildTriangleModel());
            renderer.Render(gl, size, size);

            var pixels = new byte[size * size * 4];
            gl.ReadPixels(0, 0, size, size, PixelFormat.Rgba, PixelType.UnsignedByte, pixels.AsSpan());

            //Assert - some pixels show the red triangle, some the blue background
            // ...
        }
        finally
        {
            renderer.Uninitialize(gl);
            gl.DeleteRenderbuffer(colorRb);
            gl.DeleteRenderbuffer(depthRb);
            gl.DeleteFramebuffer(fbo);
        }
    }
}
```

**Where to look.**
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/TestDoubles/EglTestContext.cs`
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/TestDoubles/GlDesktopTestContext.cs`
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/Gl/`

**Also shown by.**
`PolyHavenBrowser_viewer_only/tests/libs/PolyHavenBrowser.Rendering.Tests/TestDoubles/EglTestContext.cs`
(in the repository, but out of the build for now together with that application's
OpenGL renderer)

**Sharp edges.**
- Bind the core EGL 1.5 platform-display entry point, not the extension one: only
  the former is a real exported symbol under the vendor-neutral dispatcher.
- Two contexts are worth having. The surfaceless one gives OpenGL ES; a second
  binds the desktop GL API and asks for a core profile, which is the kind the
  Windows head and, in an X11 session, the Linux head hand you, while a Wayland
  session and the framebuffer head hand you OpenGL ES. A bug that only appears on
  desktop GL is invisible in an ES-only suite.
- Catch the two native-loading exceptions and return null, so a machine with no
  software GL stack skips instead of failing.
- Trait the class so the whole GPU suite can be excluded by filter, and delete
  every renderbuffer and framebuffer in a finally block.

### Prove every graphics backend with the same mirrored suite

**When you want this.** You ship more than one graphics backend and want the same
behaviors proven for each of them.

**The MVVM shape.** Not applicable; test infrastructure. Each backend gets a
requirement helper that skips with an actionable message, and each suite is
trait-tagged. The application this comes from has four such suites. The WebGPU one
is in the build; the OpenGL, Vulkan and Metal ones are disabled for now together
with their renderers, kept in the repository and taken out of the build by
`Compile Remove` items in the test project.

**Code.**

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/tests/libs/PolyHavenBrowser.Rendering.Tests/WebGpu/WebGpuSceneRendererTests.cs
[Trait("Category", "RequiresWebGpu")]
public class WebGpuSceneRendererTests
{
    private static void RequireWebGpu() =>
        Assert.SkipWhen(
            !WebGpuSceneRenderer.IsRuntimeAvailable(),
            "No WebGPU device available on this machine.");
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser_viewer_only/tests/libs/PolyHavenBrowser.Rendering.Tests/Vulkan/VulkanSceneRendererTests.cs
[Trait("Category", "RequiresVulkan")]
public class VulkanSceneRendererTests
{
    private static void RequireVulkan() =>
        Assert.SkipWhen(
            !VulkanSceneRenderer.IsRuntimeAvailable(),
            "No Vulkan stack available on this machine (install a Vulkan driver or Mesa lavapipe).");
```

**Where to look.**
`PolyHavenBrowser_viewer_only/tests/libs/PolyHavenBrowser.Rendering.Tests/WebGpu/`
(in the build), `.../Gl/`, `.../Vulkan/` and `.../Metal/` (disabled for now), and
`.../TestData/TestAssets.cs`

**Sharp edges.**
- The suites deliberately mirror each other test for test - draws a triangle
  onto the background, clearing the model renders only the background, resizing
  between frames renders at the new size, a textured material shows its texture
  color, the full path from model file to pixels, and the depth-ordering
  regression - so every backend proves the same behaviors.
- A backend that promises an orientation gets one test more: the WebGPU suite also
  checks that its readback is top-down.
- The backend that may hand back its pixels the other way up needs
  orientation-agnostic checks: scan the whole buffer, or assert on a vertically
  symmetric pixel.
- A requirement helper that names what to install, as the Vulkan one does, makes a
  skip actionable rather than mysterious.

### Pin a fixed bug with a regression test that says why it is shaped that way

**When you want this.** You fixed something subtle, and you want the test to
survive a later tidy-up that would make it useless.

**The MVVM shape.** Reproduce the cause in the test rather than the environment,
and put the reason in the arrange comment.

**Code.**

```csharp
// From CodeBrix.Samples/JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/Services/EncryptionServiceTests.cs
[Theory]
[InlineData("27544076", "This is a test.")]
public async Task AES_decrypt_tolerates_stray_control_chars_from_clipboard(string key, string message)
{
    //Arrange - reproduce the Intel/x64 macOS clipboard glitch where an invisible
    //  U+0001 control character was being prepended to the pasted Base64 text,
    //  which made IsBase64Text() return false and blocked decryption.
    var crypt = GetService();
    var encrypted = await crypt.AES_EncryptToBase64(key, message);
    var corrupted = "\u0001" + encrypted; //stray SOH char at index 0, as seen in the [DIAG] output

    //Act + Assert - the corrupted text must still be recognized as encrypted...
    crypt.IsBase64Text(corrupted).Should().BeTrue();

    //...and must still decrypt back to the original message.
    var decrypted = await crypt.AES_DecryptFromBase64(key, corrupted);
    decrypted.Should().Be(message);
}
```

```csharp
// From CodeBrix.Samples/PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/Gl/GlModelSceneRendererTests.cs
[Fact]
public void nearer_geometry_occludes_farther_geometry_regardless_of_draw_order()
{
    //Arrange - two large overlapping triangles centered on the origin: a near red one
    //(z=+0.5) and a far blue one (z=-0.5). Viewed from a ROTATED (non-axis-aligned)
    //camera, the near red triangle must win the center pixel no matter which is drawn
    //first. A rotated view is essential: a bad model-view-projection transpose collapses
    //the depth axis only for non-axis-aligned cameras (an axis-aligned view hides it).
    using var egl = RequireGl();
    var gl = egl.Gl;
    const uint size = 32;
    var center = (((int)size / 2) * (int)size + ((int)size / 2)) * 4;

    foreach (var nearDrawnFirst in new[] { false, true })
    {
        // ... render, read pixels ...

        //Assert - the near (red) triangle occludes the far (blue) one at the center
        pixels[center].Should().BeGreaterThan((byte)128);
        pixels[center + 2].Should().BeLessThan((byte)128);
    }
    finally
    {
        renderer.Uninitialize(gl);
        gl.DeleteRenderbuffer(colorRb);
        gl.DeleteRenderbuffer(depthRb);
        gl.DeleteFramebuffer(fbo);
    }
}
```

**Where to look.**
`JustBetweenUs/tests/JustBetweenUs.Encryption.Tests/Services/EncryptionServiceTests.cs`
`PolyHavenBrowser/tests/libs/PolyHavenBrowser.Rendering.Tests/Gl/GlModelSceneRendererTests.cs`

**Sharp edges.**
- Reproducing the corrupted input inside the test is what frees the test from the
  head the bug appeared on.
- Name both symptoms the fix protects, so a partial regression still fails.
- Assert on a single known pixel rather than an aggregate, and cover both draw
  orders; an aggregate passes with the depth axis flattened, and one order can
  happen to look right.
- Tests that assert an exact string produced from a source literal should
  normalize line endings on both sides, because the literal has whatever endings
  the checkout gave it. Anything with randomness in it is tested by round trip
  instead.

### Compare rendered images pixel by pixel

**When you want this.** Golden-image tests for rendering code - effects, charts,
report layout - that must be exact but tolerate one-bit rounding.

**The MVVM shape.** A test helper that loads the expected image, renders the
actual, compares with a tolerance, and reports the first few differences with
their values. A save hook makes accepting a new golden a one-line change.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/tests/libs/Pinta.Brix.Effects.Tests/Utilities.cs
public static void CompareImages (
	ImageSurface result,
	ImageSurface expected,
	int tolerance = 1)
{
	Assert.Equal (expected.GetSize (), result.GetSize ());

	ReadOnlySpan<ColorBgra> result_pixels = result.GetReadOnlyPixelData ();
	ReadOnlySpan<ColorBgra> expected_pixels = expected.GetReadOnlyPixelData ();

	int diffs = 0;
	StringBuilder details = new ();
	for (int i = 0; i < result_pixels.Length; ++i) {

		if (ColorBgra.ColorsWithinTolerance (result_pixels[i], expected_pixels[i], tolerance))
			continue;

		++diffs;

		// Display info about the first few failures.
		if (diffs <= 10)
			details.AppendLine ($"Difference at pixel {i}, got {result_pixels[i]} vs {expected_pixels[i]}, diff. of {ColorBgra.ColorDifference (result_pixels[i], expected_pixels[i])}");
	}

	if (diffs != 0)
		Assert.Fail ($"{diffs} pixel(s) differ beyond tolerance {tolerance}:{Environment.NewLine}{details}");
}

public static void TestEffect (
	BaseEffect effect,
	string result_image_name,
	string? save_image_name = null,
	string source_image_name = "input.png")
{
	using ImageSurface source = Utilities.LoadImage (source_image_name);
	using ImageSurface result = CairoExtensions.CreateImageSurface (Format.Argb32, source.Width, source.Height);
	using ImageSurface expected = LoadImage (result_image_name);

	effect.Render (source, result, [source.GetBounds ()]);

	// For debugging, optionally save out the result to a file.
	if (save_image_name != null)
		SaveImage (result, save_image_name);

	CompareImages (result, expected);
}
```

**Where to look.**
`Pinta.Brix/tests/libs/Pinta.Brix.Effects.Tests/Utilities.cs`
`Pinta.Brix/tests/libs/Pinta.Brix.Effects.Tests/Mocks/`
`Pinta.Brix/tests/libs/Pinta.Brix.Effects.Tests/EffectsTest.cs`

**Sharp edges.**
- Decode straight into the surface's own pixel format, or the comparison fails on
  conversion rounding rather than on the code under test.
- Report the first few differing pixels with both values and the delta; a bare
  count is not debuggable.
- The effects under test resolve their dependencies from a mock service provider
  built in the same helper, so no real chrome, workspace or palette is needed.
- The optional save hook is what turns "accept the new golden" into changing one
  argument.

### Point a process-global store at a throwaway folder in tests

**When you want this.** Your production code initializes a singleton store on
startup, and your tests must never touch the user's real data.

**The MVVM shape.** A module initializer in the test assembly opens the store at a
temporary path before any test runs, guarded by the store's own initialized flag.
Tests of the store itself take the opposite approach: a fresh directory per test.

**Code.**

```csharp
// From CodeBrix.Samples/Pinta.Brix/tests/libs/Pinta.Brix.Engine.Tests/TestSettingsStore.cs
// PintaCore's static constructor builds the palette manager, which reads
// settings, so touching PintaCore at all requires an open settings store.
// SettingsService is a process-global singleton, so it is pointed at a
// throwaway folder once per test assembly - never at the user's real
// ~/.config/Pinta.Brix/settings, which tests must never read or write.

using System;
using System.IO;
using System.Runtime.CompilerServices;
using Pinta.Brix.Settings;

namespace Pinta.Brix.Engine.Tests;

internal static class TestSettingsStore
{
	[ModuleInitializer]
	internal static void Initialize ()
	{
		if (SettingsService.IsInitialized)
			return;

		SettingsService.Initialize (Path.Combine (
			Path.GetTempPath (),
			"PintaBrix.Engine.Tests_" + Guid.NewGuid ().ToString ("N")));
	}
}
```

```csharp
// From CodeBrix.Samples/KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.Settings.Tests/SettingsStoreTests.cs
// These tests exercise the CodeBrix.Platform.AppSettings store that the
// KenneyAssetBrowser.Settings facade wraps. The add-in's store has no public test
// clock, so assertions about timestamped file names match on the naming
// pattern rather than exact names.
public class SettingsStoreTests : IDisposable
{
    readonly string root;
    readonly string directory;
    readonly string externalDirectory;

    public SettingsStoreTests()
    {
        root = Path.Combine(Path.GetTempPath(), "kenney-asset-browser-tests", Path.GetRandomFileName());
        directory = Path.Combine(root, "settings");
        // ...
    }

    public void Dispose()
    {
        try { Directory.Delete(root, recursive: true); } catch { /* best effort */ }
    }

    AppSettingsStore CreateStore() => new AppSettingsStore(SettingsService.AppName, directory);
    // ...
    // The auto-backup files whose names carry a parseable timestamp,
    // alphabetical (= chronological, the naming scheme's guarantee).
    string[] AutoBackupFiles() =>
        Directory.EnumerateFiles(directory, $"{AppSettingsStore.AutoBackupFilePrefix}*.sqlite")
            .Select(Path.GetFileName)
            .Where(HasParseableTimestamp)
            .OrderBy(name => name)
            .ToArray();
    // ...
}
```

**Where to look.**
`Pinta.Brix/tests/libs/Pinta.Brix.Engine.Tests/TestSettingsStore.cs` and the
matching file under `Pinta.Brix.FileFormats.Tests/`
`KenneyAssetBrowser/tests/libs/KenneyAssetBrowser.Settings.Tests/SettingsStoreTests.cs`

**Also shown by.**
`BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Support/TempSettingsStore.cs`
and `AssemblyInfo.cs` (the fresh-folder-per-test approach: a disposable helper
opens the store in a new temporary folder, can close and reopen it to prove a
value reached the disk, and deletes the folder on dispose; the assembly turns
test parallelization off because the store and the game's log sink are both
process-global)

**Sharp edges.**
- A module initializer is what guarantees the store is open before a static
  constructor in the library under test runs; a fixture would be too late.
- Each test assembly needs its own copy - two of them in one process would
  otherwise race on the guard.
- The store's own constants for file names, backup prefixes and timestamp formats
  are public, so tests assert against the real naming scheme rather than a copy of
  it, and against the guarantee that timestamped names sort chronologically.
- The corruption tests write junk over the store's file and assert that it is
  quarantined and restored from the newest backup; that path exists only because
  the add-in provides it.

### Drive a scripted end-to-end run of the whole application

**When you want this.** The parts a unit test cannot reach - a real head, a real
player element, a real visual tree - still need proving.

**The MVVM shape.** The page reads options from the environment in its constructor
and, when they are present, hooks its loaded event to start a run that lives in the
Core library. The run drives the view models' own commands and properties, prints
machine-readable lines and exits with a status. Nothing about the run changes what
the application does when the variables are not set.

**Code.**

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/CodeBrixVideoTool.UI/Views/MainPage.xaml.cs
//Optional scripted run: import, play and report without anyone touching the window.
if (SmokeOptions.FromEnvironment() is { } smoke)
{
    Loaded += (_, _) => StartSmokeRun(smoke);
}
```

Every line the run prints carries the same prefix, so one grep separates the run's
own output from everything else the application writes, and the process exit code
says pass or fail without anything having to read the log:

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/CodeBrixVideoTool.Core/Smoke/SmokeRun.cs
private static void Fact(string name, object value) =>
    Console.WriteLine($"CBVT-SMOKE: {name}={value?.ToString() ?? "(null)"}");

private void Check(string step, bool ok, string detail)
{
    Console.WriteLine($"CBVT-SMOKE: {(ok ? "PASS" : "FAIL")} {step} ({detail})");
    if (!ok)
    {
        failures++;
    }
}

private void Finish()
{
    Console.WriteLine($"CBVT-SMOKE: RESULT {(failures == 0 ? "PASS" : $"FAIL ({failures})")}");
    Console.Out.Flush();
    Environment.Exit(failures == 0 ? 0 : 1);
}
```

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/CodeBrixVideoTool.Core/Smoke/SmokeRun.cs
var outputPath = Path.Combine(
    options.WorkFolder, "smoke" + MediaFormats.Extension(options.Destination));
SetOutputPath(viewModel.Conversion, outputPath);

var outcome = await RunConversionAsync(viewModel.Conversion);
// ...

/// <summary>
/// Presses the action button and waits for the run to report itself finished. The outcome arrives
/// on an event rather than from the command, so the wait is a completion source subscribed before
/// the command is executed.
/// </summary>
private static async Task<ConversionOutcome> RunConversionAsync(ConversionViewModel conversion)
{
    var finished = new TaskCompletionSource<ConversionOutcome>();
    void OnFinished(object _, ConversionOutcome result) => finished.TrySetResult(result);
    conversion.ConversionFinished += OnFinished;
    conversion.RunCommand.Execute(null);
    var outcome = await finished.Task;
    conversion.ConversionFinished -= OnFinished;
    return outcome;
}

/// <summary>
/// Puts a fixed destination in place of the save dialog, through the bridge interface the
/// conversion view model implements. It is the only dialog in the way of an unattended run.
/// </summary>
private static void SetOutputPath(IOutputPathBridge bridge, string path) =>
    bridge.PickOutputPathAsync = (_, _) => Task.FromResult(path);
```

**Where to look.**
`CodeBrixVideoTool/src/CodeBrixVideoTool.Core/Smoke/` (`SmokeOptions`, `SmokeRun`
with `RunMp4ExportAsync` and `CheckLastRunNotes`, `ISmokeSurface`,
`SmokeFrameCounts`)
`CodeBrixVideoTool/src/CodeBrixVideoTool.UI/Views/MainPage.xaml.cs` (the page's own
part of it: `StartSmokeRun` and the surface members)

**Sharp edges.**
- The bridge delegate is what makes the script possible: assigned through the
  bridge interface the view model implements, a delegate that returns a fixed path
  removes the only dialog in the way.
- An event plus a completion source is how the script awaits a fire-and-forget
  command.
- Anything that happens off an event rather than in the command needs a bounded
  retry loop before the script asserts on it, rather than an assumption that it
  has landed.
- To prove a visual rule is real rather than only configured, the run asks the page
  to lay the list out and read the row's own opacity, and compares it against a
  control case - see
  [Move a scripted run into the library behind a surface interface](BLUEPRINTS-Testing.md#move-a-scripted-run-into-the-library-behind-a-surface-interface).
- Where a case is expected to fail a profile check, assert the expectation rather
  than success.

### Run one boot sequence hosted on a thread and inline for tests

**When you want this.** An application whose real work happens inside a long
startup sequence - create an engine, register extensions, source scripts, hand it
a surface - and you want a test suite to exercise that exact sequence rather than
a test-only approximation of it.

**The MVVM shape.** Not a view-model concern. One internal runtime class exposes
two entry points that differ only in how work reaches the engine: a hosted start
that the page calls, and a direct start that the tests call. Both funnel into one
private boot method, and the single thing that differs between them is captured as
a `dispatch` delegate, so the body below it is written once.

**Code.**

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs
public void Start(TkHostView host, Action<int> onQuit)
{
    // ...
    Task.Run(() =>
    {
        try
        {
            if (!Boot(tree, hosted: true, onQuit, new TkHostFileDialogs(), assets))
            {
                return;
            }
            RunHostedDiagnostics();
        }
        // ...
    });
}

/// <summary>
/// Starts DRAKON in DIRECT mode against a headless root window, inline on the
/// calling thread — the way tests run it. Runs the SAME registration and
/// sourcing sequence as <see cref="Start"/>, so the Tcl open path is
/// identical; only the marshalling differs (inline vs. a dedicated thread).
/// A no-op quit action is used so a stray <c>exit</c> cannot end the test
/// host. After this returns, evaluate Tcl through <see cref="EvaluateScriptForTest"/>.
/// </summary>
/// <param name="assetsDirectory">
/// The directory holding <c>bootstrap.tcl</c> and <c>drakon/drakon_editor.tcl</c>
/// (the application's <c>Assets</c> folder, in source or output).
/// </param>
internal void StartDirect(string assetsDirectory)
{
    if (assetsDirectory == null) { throw new ArgumentNullException(nameof(assetsDirectory)); }
    if (_started) { return; }
    _started = true;

    _directRoot = TkWindow.CreateRoot();
    _directRoot.SetForcedSize(1024, 768);

    Boot(_directRoot.Tree, hosted: false, code => { }, null, assetsDirectory);
}
```

The boot method is worth learning as an order, and each step that can fail is
reported rather than thrown, because by the time the later steps run there is no
caller left to catch anything:

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs
private bool Boot(
    WindowTree tree, bool hosted, Action<int> onQuit,
    TkHostFileDialogs fileDialogs, string assetsDirectory)
{
    Result createResult = null;
    _interpreter = Interpreter.Create(ref createResult);
    if (_interpreter == null)
    {
        Report("interpreter creation failed: " + createResult);
        return false;
    }

    //DRAKON re-draws diagrams by re-running the same Tcl procedure bodies
    //thousands of times per file open; cache their parsed form so each
    //body is tokenized once per interpreter instead of on every execution.
    _interpreter.CacheParsedScripts = true;

    //ProductionMode skips optional per-command engine work (readiness
    //checks, previous-result tracking, usage counters, ...) for another
    //large speedup; results are byte-identical. Trade-off: [interp cancel]
    //cannot interrupt a running script promptly — DRAKON never uses script
    //cancellation, so that is acceptable here. Remove this line if prompt
    //cancellation ever becomes necessary.
    _interpreter.ProductionMode = true;

    Result error = null;
    if (TkBootstrap.Register(_interpreter, ref error) != ReturnCode.Ok)
    {
        Report("TkBootstrap failed: " + error);
        return false;
    }

    error = null;
    if (TclTkExtras.RegisterAll(_interpreter, ref error) != ReturnCode.Ok)
    {
        Report("Extras registration failed: " + error);
        return false;
    }

    _bridge = hosted
        ? TkTclBridge.RegisterHosted(_interpreter, tree)
        : TkTclBridge.Register(_interpreter, tree);
    if (fileDialogs != null) { _bridge.FileDialogs = fileDialogs; }
    _bridge.BackgroundError += message => Report("bgerror: " + message);

    Action<Action<Interpreter>> dispatch;
    if (hosted) { dispatch = action => _bridge.Post(action); }
    else { dispatch = action => action(_interpreter); }
    // ...
}
```

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs
    string bootstrap = Path.Combine(assetsDirectory, "bootstrap.tcl");
    string editor = Path.Combine(assetsDirectory, "drakon", "drakon_editor.tcl");

    dispatch(interp =>
    {
        Result result = null;
        if (interp.EvaluateScript("source {" + bootstrap + "}", ref result) != ReturnCode.Ok)
        {
            Report("bootstrap.tcl failed: " + result);
            return;
        }

        result = null;
        if (interp.EvaluateScript("source {" + editor + "}", ref result) != ReturnCode.Ok)
        {
            Report("drakon_editor.tcl failed: " + result);
            return;
        }

        _ready = true;
        Report("DRAKON Editor is up.");
    });
```

Hosted mode also hands the bridge a file-dialog adapter, so the guest's own open
and save commands raise the platform's native dialogs; direct mode leaves it unset,
because a headless run has nobody to show a dialog to. That one argument, the quit
action and the dispatch delegate are the entire difference between the two modes.

**Where to look.**
`DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs`
`DRAKON.Brix/tests/libs/DRAKON.Brix.TclBridge.Tests/DrnFileOpenTests.cs` and
`tests/libs/DRAKON.Brix.TclBridge.Tests/DrakonRuntimeTests.cs`

**Sharp edges.**
- The order is load-bearing: engine first, then the toolkit, then the command
  shims, then the bridge, then the application's own commands, and only then the
  scripts. Sourcing is itself two steps, and the glue script has to have finished
  before the guest's first line runs.
- The direct mode creates its own root window with a forced size. A headless boot
  against a surface with no size fails inside the guest's own layout code, a long
  way from the cause.
- Report and return rather than throw. The hosted path runs the whole sequence
  inside a background task where an exception has no caller, so a failure that is
  not reported is a window that stays empty with no explanation.
- Make the direct entry point internal and reach it from the test project through
  an `InternalsVisibleTo.cs` that names only that assembly, rather than widening
  the library's public surface for testing.
- A performance switch that trades away a capability needs the trade written down
  in place: which capability, why this program does not need it, and what would
  make the trade invalid.

### Copy a gold master fixture before a test that writes to it

**When you want this.** The test's input is a committed real-world document, and
the code under test writes to it - a schema upgrade, an in-place migration, a
journal file left beside it. This is the write-back angle on
[Read a committed fixture from beside the test binary](#read-a-committed-fixture-from-beside-the-test-binary):
the fixture is not copied to the output at all, it is read from the source tree
and copied per test case, because a fixture that the test mutates cannot be shared.

**The MVVM shape.** Not a view-model concern. A small support class finds the
application root by walking up from the test assembly's base directory until it
sees the solution file, and derives every path from there. Each test case copies
its file into a temp directory it owns, runs the real code path against the copy,
and deletes the directory in a finally block.

**Code.**

```csharp
// From CodeBrix.Samples/DRAKON.Brix/tests/libs/DRAKON.Brix.TclBridge.Tests/Support/SampleLocations.cs
/// <summary>
/// Resolves paths inside the DRAKON.Brix sample by walking up from the test
/// assembly to the sample root (identified by <c>DRAKON.Brix.slnx</c>). The
/// gold-master example <c>.drn</c> files and the DRAKON <c>Assets</c> tree are
/// read from source — never copied into the test project — so there is a single
/// source of truth and no build-copy of the whole vendored Tcl tree.
/// </summary>
internal static class SampleLocations
{
    /// <summary>The DRAKON.Brix sample root directory.</summary>
    public static string SampleRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "DRAKON.Brix.slnx"))) { return dir.FullName; }
            dir = dir.Parent;
        }
        throw new InvalidOperationException(
            "Could not locate the DRAKON.Brix sample root (DRAKON.Brix.slnx) above " +
            AppContext.BaseDirectory);
    }

    /// <summary>The read-only gold-master example <c>.drn</c> directory.</summary>
    public static string ExamplesDir(string root) => Path.Combine(root, "examples");

    /// <summary>The DRAKON <c>Assets</c> directory (bootstrap.tcl + drakon/ tree).</summary>
    public static string AssetsDir(string root) =>
        Path.Combine(root, "src", "DRAKON.Brix.Core", "Assets");
}
```

```csharp
// From CodeBrix.Samples/DRAKON.Brix/tests/libs/DRAKON.Brix.TclBridge.Tests/DrnFileOpenTests.cs
[Theory]
[InlineData("01.Insertion.drn", "")]
// ... one case per committed example document ...
[InlineData("verilog_example.drn", "Verilog")]
public void A_real_drn_file_opens_through_the_app_boot_path(string fileName, string relativePath)
{
    //Arrange — locate the gold master and copy it into a test-owned temp dir.
    //relativePath is the directory (relative to the examples folder) holding
    //the file, forward-slash separated; it is empty for a file that lives
    //directly in the examples folder. fileName is the leaf name.
    string root = SampleLocations.SampleRoot();
    string examples = SampleLocations.ExamplesDir(root);
    string goldMaster = String.IsNullOrWhiteSpace(relativePath)
        ? Path.Combine(examples, fileName)
        : Path.Combine(examples, relativePath.Replace('/', Path.DirectorySeparatorChar), fileName);
    File.Exists(goldMaster).Should().BeTrue();

    string tempDir = Path.Combine(Path.GetTempPath(), "drnopen_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(tempDir);

    //DRAKON keeps drakon_editor.settings (its recent-files list included) under HOME.
    //HOME points at the test's own directory for the run, so opening an example never
    //rewrites the settings of whoever runs the tests.
    string home = Environment.GetEnvironmentVariable("HOME");
    Environment.SetEnvironmentVariable("HOME", tempDir);
    try
    {
        string copy = Path.Combine(tempDir, fileName);
        File.Copy(goldMaster, copy);

        var diagnostics = new List<string>();
        using var runtime = new DrakonRuntime();
        runtime.Diagnostic += diagnostics.Add;

        //Act — boot DIRECT (headless), then open through the exact app path.
        // ...
        runtime.StartDirect(SampleLocations.AssetsDir(root));
        var openTimer = Stopwatch.StartNew();
        string opened = runtime.EvaluateScriptForTest("ds::openfile {" + copy + "}");
        openTimer.Stop();

        //Assert — the editor came up and the file opened (openfile returns 1
        //only after mod::open + gate + upgrade + reload all succeed).
        diagnostics.Contains("DRAKON Editor is up.").Should().BeTrue();
        opened.Should().Be("1");

        //Report the file and how long the open/read (incl. any upgrade) took.
        string relPath = String.IsNullOrWhiteSpace(relativePath)
            ? fileName
            : relativePath + "/" + fileName;
        Console.WriteLine("DRN-OPEN: " + relPath + " — " + openTimer.ElapsedMilliseconds + " ms");
    }
    finally
    {
        Environment.SetEnvironmentVariable("HOME", home);
        Directory.Delete(tempDir, true);
    }
}
```

A suite like this also has to say how it may be run, because the thing under test
keeps process-global state:

```xml
<!-- From CodeBrix.Samples/DRAKON.Brix/tests/libs/DRAKON.Brix.TclBridge.Tests/DRAKON.Brix.TclBridge.Tests.csproj -->
  <ItemGroup>
    <!-- The bridge hosts CodeBrix.Platform.TclTk interpreters (which keep heavy
         process-global state); run tests strictly sequentially so concurrent
         interpreter creation cannot race/crash. -->
    <None Update="xunit.runner.json">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
  </ItemGroup>
```

**Where to look.**
`DRAKON.Brix/tests/libs/DRAKON.Brix.TclBridge.Tests/DrnFileOpenTests.cs`
`DRAKON.Brix/tests/libs/DRAKON.Brix.TclBridge.Tests/Support/SampleLocations.cs` and
`tests/libs/DRAKON.Brix.TclBridge.Tests/xunit.runner.json`

**Sharp edges.**
- Never open a gold master in place. An in-place upgrade rewrites the committed
  file and can leave a journal beside it, so the first run passes, the repository
  is dirty afterwards, and the second run tests something else.
- Delete the temp directory in a finally block, and give each case its own
  directory, so a failing case cannot leave state for the next one.
- Walk up to a file that identifies the root - the solution file will do - rather
  than counting parent segments from the test binary. A chain of parent hops
  breaks the moment the configuration, target framework or output layout changes.
- Reading fixtures from the source tree rather than copying them to the output is
  the right call when the tree is large and the suite touches a few files per run;
  it also keeps one source of truth.
- Turn parallelism off in the runner configuration when the code under test owns
  process-global state, and copy that configuration file to the output or it does
  nothing.
- Assert on both halves: that the subject came up, and that the operation returned
  success. Either one alone can pass while the other silently did not happen.

### Check audible-only behavior with an opt-in unattended walkthrough

**When you want this.** The behavior you most need to check is the behavior nobody
can assert on: whether a file really loaded through the instrument format you think
it did, what it said about its own tempo, whether a transition landed where a tempo
map said it should. This differs from
[Drive a scripted end-to-end run of the whole application](BLUEPRINTS-Testing.md#drive-a-scripted-end-to-end-run-of-the-whole-application),
which drives a page's commands through the view model and exits the process with a
status: this one lives inside the shipped library as an internal type, is started
by the code under test once it is running, drives a real engine from a worker
thread, and reports only to the log, because there is no window to look at and
nothing to exit.

**The MVVM shape.** The walkthrough is a maintainer tool in the library, not a
feature. Start-up asks it whether the environment wants it and hands it the running
object; the view model and the page know nothing about it.

**Code.**

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/GameEngineMusicDemoWalkthrough.cs
/// <para>
/// MAINTAINER TOOL, NOT A FEATURE OF THE SAMPLE. It runs only when the environment variable
/// <c>GAMEENGINEMUSICDEMO_SELFTEST</c> is set to <c>1</c>, so a person running the demo never sees it. It
/// exists because these are audible-only behaviours: on a machine with no sound card, and in a
/// terminal, the log is the only evidence that the music system did what it says.
/// </para>
// ...
internal static bool IsRequested =>
    string.Equals(Environment.GetEnvironmentVariable("GAMEENGINEMUSICDEMO_SELFTEST"), "1", StringComparison.Ordinal);

/// <summary>Starts the walkthrough on a worker thread and returns immediately.</summary>
/// <param name="demo">The running demo.</param>
internal static void Start(GameEngineMusicDemoGame demo) => Task.Run(() => Run(demo));
```

Each check compares a claim against what the engine reports, and says both numbers
rather than only its verdict:

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/GameEngineMusicDemoWalkthrough.cs
var timeline = sampler?.Timeline;
var wait = timeline?.TimeToNextBoundary(position, MusicTransitionQuantize.Bar) ?? TimeSpan.Zero;
var atOpeningTempo = timeline is null
    ? 0
    : timeline.SecondsPerBar - (position.TotalSeconds % timeline.SecondsPerBar);

Check(ref passed, ref total, "grid-follows-the-tempo-map",
    timeline is not null && Math.Abs(wait.TotalSeconds - atOpeningTempo) > 0.1,
    $"the map says {wait.TotalSeconds:0.000}s to the next bar; a grid fixed at the opening "
    + $"tempo would have said {atOpeningTempo:0.000}s");

demo.CrossfadeToTrackA(MusicTransitionQuantize.Bar);

Check(ref passed, ref total, "transition-queued",
    MusicManager.Instance.HasPendingTransition,
    $"waiting {wait.TotalSeconds:0.000}s for the next bar");
```

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/GameEngineMusicDemoWalkthrough.cs
Engine.Logger.LogInformation("{Prefix}: RESULT {Result} ({Passed}/{Total} checks)",
    Prefix, passed == total && total > 0 ? "PASS" : "FAIL", passed, total);
```

The one thing about it a unit test can hold is the guarantee that it stays off, and
the test project reaches the internal type to do it:

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/tests/libs/GameEngineMusicDemo.Game.Tests/GameEngineMusicDemoWalkthroughTests.cs
[Fact]
public void IsRequested_is_true_only_for_the_exact_opt_in_value()
{
    //Arrange
    Environment.SetEnvironmentVariable(VariableName, "1");

    //Act
    var optedIn = GameEngineMusicDemoWalkthrough.IsRequested;
    Environment.SetEnvironmentVariable(VariableName, "true");
    var somethingElse = GameEngineMusicDemoWalkthrough.IsRequested;
    Environment.SetEnvironmentVariable(VariableName, null);

    //Assert
    optedIn.Should().Be(true);
    somethingElse.Should().Be(false);
}
```

**Where to look.**
`GameEngineMusicDemo/src/libs/GameEngineMusicDemo.Game/GameEngineMusicDemoWalkthrough.cs`
`GameEngineMusicDemo/tests/libs/GameEngineMusicDemo.Game.Tests/GameEngineMusicDemoWalkthroughTests.cs`
and `src/libs/GameEngineMusicDemo.Game/InternalsVisibleTo.cs`

**Also shown by.**
`BrixInvaders/src/libs/BrixInvaders.Game/Session/AutoPilot.cs` (an opt-in
unattended run in the shipped game library that plays through the player's own
input path - see
[Let an autopilot play through the player's input path and keep its saves apart](BLUEPRINTS-Testing.md#let-an-autopilot-play-through-the-players-input-path-and-keep-its-saves-apart))

**Sharp edges.**
- Opt in on one exact value, and pin that with a test. An environment variable
  matched loosely is a maintainer tool that one day runs for a user.
- Drive the same methods the controls drive. A walkthrough with its own private
  path through the code checks a path nobody else takes.
- Let the first frames and the first audio blocks go by before asking anything
  about them, and wait out a queued transition before asserting that it landed.
- Wrap the run so a throw still produces a single machine-readable result line, and
  count the failure rather than losing it: a walkthrough whose output stops partway
  is indistinguishable from one that never started.

### Ship a simulator that enforces the real device's limits rather than a stub

**When you want this.** The application drives hardware, and it has to be
runnable, testable and demonstrable without it - but you do not want code that
works against the simulator and then fails against the instrument. This is the
hardware counterpart to
[Test an HTTP client offline with a stub handler](BLUEPRINTS-Testing.md#test-an-http-client-offline-with-a-stub-handler)
and
[Mock a rendering or API seam with CodeBrix TestMocks](BLUEPRINTS-Testing.md#mock-a-rendering-or-api-seam-with-codebrix-testmocks),
except that the fake ships in the product, not only in the tests.

**The MVVM shape.** Not a view-model concern. The capability set of the real
instrument is a plain data object in the contract library. The real
implementation rebuilds that object by interrogating whatever is attached; the
simulator loads the same object as a constant and validates every call against
it, so the two reject exactly the same things.

**Code.**

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData/Model/ScopeCapabilities.cs
public static ScopeCapabilities PicoScope2204A { get; } = new ScopeCapabilities
{
    Variant = "2204A",
    SupportedChannels = new[] { ChannelId.ChannelA, ChannelId.ChannelB },
    SupportedRanges = new[]
    {
        VoltageRange.Range50mV, VoltageRange.Range100mV, VoltageRange.Range200mV,
        VoltageRange.Range500mV, VoltageRange.Range1V, VoltageRange.Range2V,
        VoltageRange.Range5V, VoltageRange.Range10V, VoltageRange.Range20V
    },
    // ...
    MinTimebaseSingleChannel = 0,
    MinTimebaseMultiChannel = 1,
    MaxTimebase = 23,
    MaxSamplesSingleChannel = 8064,
    MaxSamplesMultiChannel = 3968,
    MaxOversample = 4,
    // ...
};
```

```csharp
// From CodeBrix.Samples/PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData/Simulation/SimulatedScopeDataDevice.cs
public void SetChannel(ChannelId channel, ChannelSettings settings)
{
    EnsureOpen("set a channel");

    if (!Capabilities.Supports(channel))
    {
        throw new ScopeCapabilityException(
            $"Channel {channel} is not present on a {Capabilities.Variant}.");
    }
    if (!Capabilities.Supports(settings.Range))
    {
        throw new ScopeCapabilityException(
            $"Range {settings.Range.ToDisplayString()} is not supported by a {Capabilities.Variant}.");
    }

    _channels[channel] = settings;
}
```

Because the limits are enforced, they can be asserted, and the assertions are
about the instrument rather than about the fake:

```csharp
// From CodeBrix.Samples/PicoScope.Brix/tests/libs/PicoScope.Brix.ScopeData.Tests/SimulatedScopeDataDeviceTests.cs
[Fact]
public void SetChannel_rejects_a_range_the_device_does_not_have()
{
    using var scope = Open();
    Assert.Throws<ScopeCapabilityException>(
        () => scope.SetChannel(ChannelId.ChannelA, new ChannelSettings(true, Coupling.Dc, VoltageRange.Range10mV)));
    Assert.Throws<ScopeCapabilityException>(
        () => scope.SetChannel(ChannelId.ChannelA, new ChannelSettings(true, Coupling.Dc, VoltageRange.Range50V)));
}

// ...

[Fact]
public async Task RunBlockAsync_rejects_more_samples_than_the_buffer_holds()
{
    using var scope = Open();
    await Assert.ThrowsAsync<PicoScopeException>(() => scope.RunBlockAsync(4000, 7, cancellationToken: TestContext.Current.CancellationToken));
}
```

**Where to look.**
`PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData/Simulation/SimulatedScopeDataDevice.cs`
`PicoScope.Brix/src/libs/PicoScope.Brix.ScopeData/Model/ScopeCapabilities.cs`
`PicoScope.Brix/tests/libs/PicoScope.Brix.ScopeData.Tests/SimulatedScopeDataDeviceTests.cs`
and `TestScopeDataDevice.cs`

**Sharp edges.**
- A fake that accepts what the hardware rejects is worse than no fake at all: it
  moves the failure from your test run to the one machine that has the device.
- Put the limits in one data object that both implementations read. The moment
  the simulator carries its own copy of the numbers, the two drift.
- The simulator enforces the lifecycle too - every call before the device is
  opened throws the same not-open exception the real one does.
- It is not a substitute for a scripted test double. The simulator synthesizes a
  noisy signal on purpose, so tests that need exact values use a separate
  scripted implementation of the same interface that plays back the samples it
  is handed and records what was asked of it.
- Making the fake wait roughly as long as the real operation would, capped so a
  slow setting does not make it unusable, keeps command enablement and busy
  flags honest.

### Make a byte pump testable by writing to a sink interface instead of a control

**When you want this.** Something in your application moves bytes between a
remote stream and a control - a terminal, a log tail, a serial monitor - and the
interesting behavior is all in the moving: chunk boundaries, ordering, resizes,
end of stream, failure banners. Talking straight to the control makes every one of
those tests need a window, a render backend and native libraries.

**The MVVM shape.** Put the pump in a library with no UI reference at all and give
it a small sink interface to write into. One adapter class is the only type in the
application that names the control. Tests then drive the pump with a fake session
on one side and a recording sink on the other, and assert on what came out, byte
for byte.

**Code.**

```csharp
// From CodeBrix.Samples/RedisSetupTool/src/libs/RedisSetupTool.TerminalView/ITerminalSink.cs
/// <summary>
/// Where the pump writes. Bytes go through untouched: decoding a partial read is exactly the bug this
/// seam avoids. Having it as an interface is also what lets the pump be tested with no control, no
/// Skia natives and no window.
/// </summary>
public interface ITerminalSink
{
    /// <summary>Writes bytes straight to the terminal.</summary>
    /// <param name="data">The buffer.</param>
    /// <param name="length">How many bytes of it are real.</param>
    void Feed(byte[] data, int length);

    /// <summary>Writes text the session generated itself, such as an exit banner.</summary>
    /// <param name="text">The text.</param>
    void Feed(string text);

    /// <summary>Resets the terminal.</summary>
    void Reset();
}
```

```csharp
// From CodeBrix.Samples/RedisSetupTool/src/libs/RedisSetupTool.TerminalView/ExecTerminalSession.cs
private async Task PumpAsync()
{
    var buffer = new byte[Math.Max(256, _options.ReadBufferSize)];

    try
    {
        while (!_cancellation.IsCancellationRequested)
        {
            var read = await _session.ReadAsync(buffer, _cancellation.Token)
                .ConfigureAwait(false);
            if (read.EndOfStream)
            {
                break;
            }

            _sink.Feed(buffer, read.Count);
        }

        ExitCode = await _session.WaitForExitAsync(_cancellation.Token).ConfigureAwait(false);

        if (_options.ExitBanner)
        {
            _sink.Feed("\r\n\x1b[2m[process exited with code "
                + ExitCode.ToString(CultureInfo.InvariantCulture) + "]\x1b[0m\r\n");
        }

        SetState(TerminalSessionState.Exited);
    }
    catch (OperationCanceledException)
    {
        //Disposal cancels the pump; that is not a failure.
    }
    catch (Exception exception)
    {
        Fail(exception);
    }
}
```

```csharp
// From CodeBrix.Samples/RedisSetupTool/src/libs/RedisSetupTool.TerminalView/TerminalControlSink.cs
/// <summary>
/// The only type in the application that names <c>TerminalControl</c>. Everything else drives the
/// console through <see cref="ITerminalSink"/>.
/// </summary>
public sealed class TerminalControlSink : ITerminalSink
{
    private readonly TerminalControl _control;

    // ...

    /// <inheritdoc />
    /// <remarks>The control's Feed is thread safe: it copies the buffer and enqueues on the
    /// dispatcher, so the pump can call it from a worker thread.</remarks>
    public void Feed(byte[] data, int length) => _control.Feed(data, length);

    /// <inheritdoc />
    public void Feed(string text) => _control.Feed(text);

    /// <inheritdoc />
    public void Reset() => _control.Reset();
}
```

The bug the seam exists to prevent then has a test of its own, and it needs
nothing but the SDK:

```csharp
// From CodeBrix.Samples/RedisSetupTool/tests/libs/RedisSetupTool.TerminalView.Tests/ExecTerminalSessionTests.cs
/// <summary>A read that splits a multi-byte sequence still produces the right text.</summary>
[Fact]
public async Task Pump_WhenAReadSplitsAUtf8Sequence_NeverDecodesAPartialRead()
{
    //Arrange
    var text = "café über";
    var bytes = Encoding.UTF8.GetBytes(text);
    var session = new FakeExecSession();
    var sink = new RecordingTerminalSink();
    await using var pump = new ExecTerminalSession(session, sink);

    //The split lands in the middle of the two-byte sequence for the accented letter.
    session.Emit(bytes[..4]);
    session.Emit(bytes[4..]);
    session.EndOfStream();

    //Act
    pump.Start();
    await WaitForAsync(() => pump.State == TerminalSessionState.Exited);

    //Assert
    sink.Chunks.Count.Should().Be(2);
    sink.DecodedText.Should().Be(text);
}
```

**Where to look.**
`RedisSetupTool/src/libs/RedisSetupTool.TerminalView/` (the sink, the pump, the
adapter and the factory that joins them)
`RedisSetupTool/tests/libs/RedisSetupTool.TerminalView.Tests/Fakes/` and
`tests/libs/RedisSetupTool.TerminalView.Tests/ExecTerminalSessionTests.cs`

**Sharp edges.**
- The sink takes a buffer and a length, not an array to keep. The pump reuses one
  buffer, so a recording fake that stores the reference records the same bytes
  over and over; copy the used prefix on the way in.
- Never decode inside the pump. A read can split a multi-byte sequence, and the
  test above is the whole reason the interface takes bytes rather than a string.
- Where the two sides disagree about argument order - here a control reporting
  columns then rows and a daemon taking rows then columns - do the swap in one
  place and have the fake record the far side's order, so the test asserts the
  swap rather than repeating it.
- The pump raises its state and size events on a worker thread, and the one
  adapter class is the compliance point for all of this: if a second type starts
  naming the control, or a dispatcher gets added to the library, the suite quietly
  stops covering the path the application actually runs.

### Move a scripted run into the library behind a surface interface

**When you want this.** An end-to-end script that drives the real application has
to live somewhere, and the page it starts from is the worst place for it: several
hundred lines of code-behind that no test project can reach and nobody reviews.
This is the companion to
[Drive a scripted end-to-end run of the whole application](BLUEPRINTS-Testing.md#drive-a-scripted-end-to-end-run-of-the-whole-application),
which is about what such a run checks and how it reports; this one is about where
the run lives and what it is allowed to ask the window for.

**The MVVM shape.** The run is an ordinary class in the Core library, built from
the options it was asked for and one interface carrying the handful of readings
only a window can give. Everything else it does through the view models' own
commands and properties. The page implements that interface explicitly over its
named controls and starts the run from a guarded wrapper, which is all the
code-behind keeps.

**Code.**

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/CodeBrixVideoTool.Core/Smoke/ISmokeSurface.cs
/// <summary>
/// The few things a scripted run can only learn by looking at the screen: what the player element
/// itself says, what the two panels are showing, and the opacity a file's row is really being drawn
/// at. The page implements this over its own controls; everything else a run does it does through
/// the view models' own commands and properties.
/// </summary>
public interface ISmokeSurface
{
    /// <summary>How many stops the quality drop-down is offering.</summary>
    int QualityChoiceCount { get; }

    // ... the chosen stop, whether the notes panel is shown and how many lines it holds, and what
    // ... the player element says about duration, position, chapters and caption tracks ...

    /// <summary>
    /// The player element's frame counters, read together so the three of them belong to one moment.
    /// </summary>
    SmokeFrameCounts FrameCounts { get; }

    /// <summary>
    /// Lays the file list out, so a row that was only just added has a container to read.
    /// </summary>
    void LayOutLibraryList();

    /// <summary>The opacity one file's row is really being drawn at.</summary>
    /// <param name="item">The file whose row to read.</param>
    /// <returns>The row's opacity, or null when the list has not built a row for that file.</returns>
    double? ShownRowOpacity(object item);
}
```

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/CodeBrixVideoTool.Core/Smoke/SmokeRun.cs
/// <remarks>
/// The run owns the sequence of checks and the reporting format. The few things it can only learn by
/// looking at the screen come from <see cref="ISmokeSurface" />, which the hosting page implements
/// over its own controls.
/// </remarks>
public sealed class SmokeRun
{
    private readonly SmokeOptions options;
    private readonly ISmokeSurface surface;
    private int failures;

    /// <summary>Creates a run against one page's controls.</summary>
    /// <param name="options">What the run was asked for.</param>
    /// <param name="surface">The page, behind the little it is asked for.</param>
    /// <exception cref="ArgumentNullException">Either argument is null.</exception>
    public SmokeRun(SmokeOptions options, ISmokeSurface surface)
    {
        this.options = options ?? throw new ArgumentNullException(nameof(options));
        this.surface = surface ?? throw new ArgumentNullException(nameof(surface));
    }
    // ...
}
```

The page side is the interface and nothing else: one starter, one member per
reading, and the visual-tree walk that answers the only question a control cannot
answer directly.

```csharp
// From CodeBrix.Samples/CodeBrixVideoTool/src/CodeBrixVideoTool.UI/Views/MainPage.xaml.cs
public sealed partial class MainPage : Page, ISmokeSurface
// ...
    private async void StartSmokeRun(SmokeOptions options)
    {
        try
        {
            await new SmokeRun(options, this).RunAsync(ViewModel);
        }
        catch (Exception exception)
        {
            //An event handler cannot hand a failure back to a caller, and the run reports its own,
            //so this is only here to be certain nothing escapes into the dispatcher unobserved.
            SmokeRun.ReportFailure(exception);
        }
    }

    int ISmokeSurface.QualityChoiceCount => QualityBox.Items.Count;
    // ...
    void ISmokeSurface.LayOutLibraryList() => LibraryList.UpdateLayout();

    double? ISmokeSurface.ShownRowOpacity(object item)
    {
        if (item is null || LibraryList.ContainerFromItem(item) is not DependencyObject container)
        {
            return null;
        }

        return FindLibraryRow(container)?.Opacity;
    }

    private static FrameworkElement FindLibraryRow(DependencyObject node)
    {
        var children = VisualTreeHelper.GetChildrenCount(node);
        for (var index = 0; index < children; index++)
        {
            var child = VisualTreeHelper.GetChild(node, index);
            if (child is FrameworkElement { Name: "LibraryRow" } row)
            {
                return row;
            }

            if (FindLibraryRow(child) is { } found)
            {
                return found;
            }
        }

        return null;
    }
```

**Where to look.**
`CodeBrixVideoTool/src/CodeBrixVideoTool.Core/Smoke/ISmokeSurface.cs` and
`src/CodeBrixVideoTool.Core/Smoke/SmokeRun.cs`
`CodeBrixVideoTool/src/CodeBrixVideoTool.UI/Views/MainPage.xaml.cs`

**Sharp edges.**
- Keep the interface to what only the screen can answer. Anything the view model
  already knows belongs in the run, or the interface grows into a second, worse
  copy of the view model.
- Implement the members explicitly, so the page's own surface does not widen and
  nothing else in the page starts calling them.
- Counters that have to agree with one another come back as one record read in one
  go; three separate properties are three separate moments, and a frame arriving
  between them turns a true check into a flaky one.
- The starter is an `async void` event handler, so wrap the whole call: the run
  reports its own failures, and the wrapper is there for the ones it cannot.
- A row's opacity is only readable once the list has built a container for it. Ask
  for the layout pass first, and treat a missing container as unreadable rather
  than as a failure.

### Prove a registration extension registers what it promises

**When you want this.** A library hands the application one `AddXxx` method and
the application calls it in one line at startup. That line is the whole contract
between them, and nothing else in a test suite touches it.

**The MVVM shape.** Not a view-model concern. The test fixture builds its
container by calling the library's own registration method, exactly as the
application's startup does, and the test class resolves through the fixture and
asserts both what came back and how long it lives. The fixture itself is
[Test a service the way the container builds it](BLUEPRINTS-Testing.md#test-a-service-the-way-the-container-builds-it);
what is added here is pointing it at
[Register library services with one AddXxx extension method](BLUEPRINTS-AppStructureAndStartup.md#register-library-services-with-one-addxxx-extension-method)
rather than at registrations written for the test.

**Code.**

```csharp
// From CodeBrix.Samples/WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/RenderArticleTestingFixture.cs
/// <summary>
/// Builds the container the application builds, by calling the pipeline library's own
/// AddRenderArticle() registration method, so a test can resolve IArticleRenderService the
/// same way the view model does instead of constructing the implementation itself.
/// </summary>
public class RenderArticleTestingFixture : SimpleTestFixture
{
    protected override void RegisterCustomServices(
        IServiceCollection services,
        IHostEnvironment environment,
        IConfiguration config,
        Func<IServiceProvider> serviceResolver)
    {
        //The application registers the pipeline exactly this way, inside the
        //  SimpleServiceResolver.CreateInstance() callback in its App constructor
        services.AddRenderArticle();
    }
}
```

```csharp
// From CodeBrix.Samples/WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/RegisterServicesTests.cs
public class RegisterServicesTests : IClassFixture<RenderArticleTestingFixture>
// ...
[Fact]
public void AddRenderArticle_registers_the_article_render_service()
{
    //Arrange - the fixture built its container by calling AddRenderArticle()

    //Act
    var service = _fixture.GetService<IArticleRenderService>();

    //Assert
    service.Should().NotBeNull();
    service.Should().BeOfType<ArticleRenderService>();
}

[Fact]
public void AddRenderArticle_registers_the_article_render_service_as_a_singleton()
{
    //Arrange - the registration is AddSingleton, so every caller gets one instance

    //Act
    var first = _fixture.GetService<IArticleRenderService>();
    var second = _fixture.GetService<IArticleRenderService>();

    //Assert
    second.Should().BeSameAs(first);
}
```

**Where to look.**
`WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/RenderArticleTestingFixture.cs`
`WikipediaPublisher/Tests/WikipediaPublisher.RenderArticle.Tests/RegisterServicesTests.cs`
`WikipediaPublisher/WikipediaPublisher.RenderArticle/RegisterServices.cs`

**Also shown by.**
`InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/RegisterServicesTests.cs`
(a real `ServiceCollection` and provider asserting that all three services
resolve, that they resolve to the concrete types the library ships, that each is
a singleton, and that calling the extension twice neither duplicates a
registration nor changes what comes back)

**Sharp edges.**
- Call the library's own method from the fixture. A fixture that registers the
  implementation itself proves the test's wiring and nothing about the
  application's.
- Assert the lifetime as well as the type: resolving twice and comparing identity
  is the only thing that pins a singleton registration, and a registration quietly
  changed to transient breaks every caller that assumed one instance.
- Assert the concrete type too, even though nothing else in the application names
  it. That is what catches a registration re-pointed at a different implementation.
- Two small tests per registration method is the whole cost, and the fixture they
  share is the one every other test class in the project already takes.

### Drive a running application from an environment variable and report to the log

**When you want this.** Something only goes wrong in the running application - a
layout that is only wrong on screen, a flow that no test host can reach - and you
want to drive it and see the answer without a mouse, without a second application
and without a new build for every new question. This differs from
[Drive a scripted end-to-end run of the whole application](BLUEPRINTS-Testing.md#drive-a-scripted-end-to-end-run-of-the-whole-application)
and
[Check audible-only behavior with an opt-in unattended walkthrough](BLUEPRINTS-Testing.md#check-audible-only-behavior-with-an-opt-in-unattended-walkthrough),
both of which run a fixed sequence: this hook evaluates whatever the variable
holds.

**The MVVM shape.** Not a view-model concern. The runtime that owns the guest
program reads the variables once it is up, posts the work onto the thread that
owns the interpreter, and reports through the same diagnostic sink every startup
failure already uses. Nothing about the application changes when the variables are
not set.

**Code.**

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs
private void RunHostedDiagnostics()
{
    // A diagnostic: when DRAKONBRIX_PROBE is set, open a diagram's first icon
    // and its edit-text dialog from Tcl (no mouse) and report the resulting
    // geometry chain, so live-only layout issues surface in the log.
    if (Environment.GetEnvironmentVariable("DRAKONBRIX_PROBE") == "1")
    {
        _bridge.Post(pollInterp =>
        {
            Result probe = null;
            pollInterp.EvaluateScript(
                "after 1500 {\n" +
                "  catch { mwc::change_text 4 } cerr\n" +
                "  __brixreport \"open=$cerr\"\n" +
                // ... then read the dialog's geometry chain back through __brixreport ...
                "}", ref probe);
        });
    }

    // A generic diagnostic: when DRAKONBRIX_EVAL is set, its content is
    // evaluated as a Tcl script once the editor is up, and the completion
    // ...
    string evalScript = Environment.GetEnvironmentVariable("DRAKONBRIX_EVAL");
    if (!String.IsNullOrEmpty(evalScript))
    {
        _bridge.Post(evalInterp =>
        {
            Result evalResult = null;
            ReturnCode evalCode = evalInterp.EvaluateScript(evalScript, ref evalResult);
            Report("eval(" + evalCode + "): " + evalResult);
        });
    }
}
```

Everything the hook has to say goes through one sink, which writes a prefixed line
to the console and raises an event for anything hosting the runtime:

```csharp
// From CodeBrix.Samples/DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs
/// <summary>Raised with diagnostic text (startup failures, bgerror).</summary>
public event Action<string> Diagnostic;
// ...
private void Report(string message)
{
    Console.WriteLine("DRAKONBRIX: " + message);
    Action<string> handler = Diagnostic;
    if (handler != null) { handler(message); }
}
```

The guest program reports through the same sink because the application adds a
one-command shim for it, which is
[Add your own commands to an embedded interpreter](BLUEPRINTS-PlatformServices.md#add-your-own-commands-to-an-embedded-interpreter).

**Where to look.**
`DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/DrakonRuntime.cs` (`RunHostedDiagnostics`
and `Report`, called from the hosted start once the boot sequence has returned)
`DRAKON.Brix/src/libs/DRAKON.Brix.TclBridge/Commands/DiagnosticReportCommand.cs`

**Sharp edges.**
- Post the work onto the thread that owns the object being driven. A hook that
  evaluates on the caller's thread is a crash in a component that was documented
  as single-threaded.
- Report the completion code as well as the result. A script that failed and a
  script that returned nothing print the same empty string otherwise.
- Report through a sink of your own rather than the guest's output. An embedded
  interpreter's own print command usually is not wired to the process console, so
  its output goes nowhere.
- A hook into a live application needs a delay before it acts, because the thing it
  drives is built by the startup sequence that is still finishing.
- Read the variables once, at one place in the startup, and do nothing at all when
  they are unset. That is what makes a hook like this safe to leave in the shipped
  application.

### Pin every fixture to fixed ids and a fixed timestamp so tests can assert exact sentences

**When you want this.** The code under test writes prose, names files or produces
a document, and you want the suite to assert the exact words rather than "the
text is not empty". That is only possible if every input the output is derived
from is a constant: the same cards, the same positions, the same day, every run
and every machine.

**The MVVM shape.** Not a view-model concern. One internal static class in the
test project owns every fixture and every assertion helper. Tests name a builder
(`FullReading()`, `PartialReading()`) rather than assembling their own data, and
the builders take the one or two values a test actually varies as optional
parameters, so the rest stays constant.

**Code.**

```csharp
// From CodeBrix.Samples/InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/TestData.cs
internal static class TestData
{
    /// <summary>A fixed timestamp, so file names and serialized documents are reproducible.</summary>
    public static readonly DateTime Created = new(2026, 9, 13, 10, 30, 0, DateTimeKind.Unspecified);

    /// <summary>The nine card ids used for the "full Octaquetra" fixture, station 0 first.</summary>
    public static readonly int[] FullOctaquetraCardIds = [1, 2, 7, 12, 25, 30, 33, 18, 40];

    /// <summary>The stations that are laid reversed in the "full Octaquetra" fixture.</summary>
    public static readonly int[] FullOctaquetraReversedStations = [2, 5, 8];

    /// <summary>Builds one placement from a station index, a card id and an orientation.</summary>
    public static PlacedCard Place(int positionIndex, int cardId, bool reversed = false)
    {
        var position = OctaquetraSpread.At(positionIndex)
            ?? throw new ArgumentOutOfRangeException(nameof(positionIndex));
        var card = DeckData.ById(cardId)
            ?? throw new ArgumentOutOfRangeException(nameof(cardId));
        return new PlacedCard(position, card, reversed);
    }

    /// <summary>An empty reading with a querent and a question but no cards.</summary>
    public static OctaquetraReading EmptyReading(string querent = "Jeremy", string question = "What should I attend to?") =>
        new() { Created = Created, Querent = querent, Question = question };

    /// <summary>All nine stations filled, three of them reversed. Always the same cards.</summary>
    public static OctaquetraReading FullReading(
        string querent = "Jeremy",
        string question = "What should I attend to this season?")
    {
        var reading = EmptyReading(querent, question);
        for (var i = 0; i < 9; i++)
        {
            reading.Placements.Add(Place(i, FullOctaquetraCardIds[i], FullOctaquetraReversedStations.Contains(i)));
        }
        return reading;
    }
    // ...
}
```

Because the day is a constant, the file name the report suggests is a value the
test can write down in full:

```csharp
// From CodeBrix.Samples/InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/PdfReportBuilderTests.cs
    [Fact]
    public void SuggestedFileName_names_the_querent_and_the_day()
    {
        //Arrange
        var interpretation = TestData.Interpret(TestData.FullReading("Jeremy", "What now?"));

        //Act
        var name = TestData.Builder().SuggestedFileName(interpretation);

        //Assert
        name.Should().Be("Octaquetra-Reading-Jeremy-2026-09-13.pdf");
    }
```

And because the cards are constants, so is every sentence written from them -
the closing line character for character, and the heading each station gets:

```csharp
// From CodeBrix.Samples/InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/ReadingInterpreterTests.cs
    [Fact]
    public void a_full_reading_ends_with_the_closing_blessing()
    {
        //Act
        var interpretation = TestData.Interpret(TestData.FullReading());

        //Assert - the exact line, character for character
        interpretation.Closing.Should().Be("~ Blessed is the Queen of Heaven ~ Inanna Zami ~");
        interpretation.Closing.Should().Be(ReadingInterpreter.ClosingBlessing);
    }
    // ...
    [Fact]
    public void a_petal_heading_carries_its_roman_numeral_and_the_heart_does_not()
    {
        //Act
        var interpretation = TestData.Interpret(TestData.FullReading());

        //Assert
        interpretation.Positions[0].Heading.Should().StartWith("The Heart");
        interpretation.Positions[1].Heading.Should().StartWith("I · Heaven");
        interpretation.Positions[8].Heading.Should().StartWith("VIII · The Gift");
    }
```

The same file also holds the assertion helpers the fixtures imply - `AllText()`,
which flattens a whole interpretation into one searchable string, and
`ContainsAscii()` / `CountAscii()`, which look for a run of bytes inside a
generated document - so no test file writes its own scanner and every test
compares the same way.

**Where to look.**
`InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/TestData.cs`
`InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/ReadingInterpreterTests.cs`,
`ReadingSerializerTests.cs` (whose `HandWritten` constant is the same idea for a
document arriving from outside: a literal JSON document with the same fixed ids,
positions and timestamp) and
`PdfReportBuilderTests.cs`

**Sharp edges.**
- The fixtures name cards by `Card.Id`, which is a dense 1-based index into the
  deck. Inserting a card in the middle of the deck data re-points every fixture,
  and every exact sentence and heading the suite asserts moves with it. That is
  the cost of the approach and it is worth writing down where the deck is
  defined.
- The timestamp has to be a constant, not `DateTime.Now`. A file name carrying
  the day is assertable only because the day never changes; seed it from a clock
  and the test silently degrades into "the name ends in .pdf".
- Determinism has to reach all the way down. The interpreter here derives its
  seed from the placements alone - station index, card id, orientation - so fixed
  ids are what make the prose reproducible. A single `Random` or `DateTime` read
  anywhere in the generator and no exact-sentence assertion can be written at all.
- Let the builders take the varying values as optional parameters
  (`FullReading("Enheduanna", "Should I finish the hymn?")`) rather than adding a
  builder per test. A test that cares about the title then changes the title and
  nothing else, and the nine cards behind it stay the same nine cards.

### Test a parser through a counting sink that produces no document

**When you want this.** You have written a parser whose only output is calls into
a graphics API - a path, a canvas, a document page - and you want the grammar
under test without constructing any of that. Every command form, every
number-scanning quirk and every malformed input should be a one-line assertion
that needs no output object at all.
[Make a byte pump testable by writing to a sink interface instead of a control](BLUEPRINTS-Testing.md#make-a-byte-pump-testable-by-writing-to-a-sink-interface-instead-of-a-control)
puts the same seam between a library and a control so tests can drive it with a
fake; this recipe is the smaller, inward-facing version of the idea: the sink is
private to the parser, the second implementation ships inside the production
type, and the one method that reaches it exists for no reason but testing.

**The MVVM shape.** Not a view-model concern. The parser drives a private `ISink`
rather than the graphics type directly. One implementation builds the real
geometry; a second counts what it is asked to draw and validates the numbers. A
single public method wraps the counting one and says in its own doc comment that
it is for the self-test.

**Code.**

```csharp
// From CodeBrix.Samples/InannaOctaquetra/src/libs/InannaOctaquetra.Reading/Services/Pdf/SvgPathToPdf.cs
    /// <summary>
    /// Parses <paramref name="pathData"/> and reports the number of drawing segments produced.
    /// Throws <see cref="FormatException"/> on malformed input; used by the self-test.
    /// </summary>
    public static int CountSegments(string pathData)
    {
        var counter = new SegmentCounter();
        Parse(pathData, counter);
        return counter.Segments;
    }

    /// <summary>Receives the flattened path, in source coordinates.</summary>
    private interface ISink
    {
        void MoveTo(double x, double y);
        void LineTo(double x, double y);
        void CurveTo(double c1X, double c1Y, double c2X, double c2Y, double x, double y);
        void Close();
    }
```

The counting sink is not a stub. It is the only implementation that checks the
coordinates, because the real one hands them to a graphics type that would accept
a `NaN` and produce a silently empty figure:

```csharp
// From CodeBrix.Samples/InannaOctaquetra/src/libs/InannaOctaquetra.Reading/Services/Pdf/SvgPathToPdf.cs
    private sealed class SegmentCounter : ISink
    {
        public int Segments { get; private set; }

        public void MoveTo(double x, double y) => Check(x, y);

        public void LineTo(double x, double y)
        {
            Check(x, y);
            Segments++;
        }

        public void CurveTo(double c1X, double c1Y, double c2X, double c2Y, double x, double y)
        {
            Check(c1X, c1Y);
            Check(c2X, c2Y);
            Check(x, y);
            Segments++;
        }

        public void Close() => Segments++;

        private static void Check(double x, double y)
        {
            if (double.IsNaN(x) || double.IsNaN(y) || double.IsInfinity(x) || double.IsInfinity(y))
            {
                throw new FormatException("Path produced a non-finite coordinate.");
            }
        }
    }
```

A segment count turns out to be a surprisingly sharp assertion. It says how a
command was interpreted, not merely that it was accepted - an arc becomes a known
number of curves, a degenerate arc becomes a line, an arc that goes nowhere
becomes nothing, and two spellings of the same figure have to agree:

```csharp
// From CodeBrix.Samples/InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/SvgPathToPdfTests.cs
    [Fact]
    public void an_implicit_line_to_follows_a_move_to()
    {
        //Arrange - the second and third coordinate pairs are implicit L commands
        var explicitForm = SvgPathToPdf.CountSegments("M10,10 L20,20 L30,30");

        //Act
        var implicitForm = SvgPathToPdf.CountSegments("M10,10 20,20 30,30");

        //Assert
        implicitForm.Should().Be(explicitForm);
    }
    // ...
    [Fact]
    public void a_half_circle_arc_is_emitted_as_two_quarter_turns()
    {
        //Act
        var segments = SvgPathToPdf.CountSegments("M20,50 A30,30 0 0 1 80,50");

        //Assert - pieces of at most ninety degrees
        segments.Should().Be(2);
    }
```

The refusals are a table, and each row names the fragment of the message the
parser has to produce, so a rewrite that starts accepting nonsense fails loudly:

```csharp
// From CodeBrix.Samples/InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/SvgPathToPdfTests.cs
    [Theory]
    [InlineData("!!!", "must begin with a command")]
    [InlineData("hello", "must begin with a move-to")]
    [InlineData("L10,10", "must begin with a move-to")]
    [InlineData("M10,10 Z 5", "Unexpected number after a close-path")]
    [InlineData("M10,10 L", "ended while a number was expected")]
    [InlineData("M10,10 L,,", "ended while a number was expected")]
    [InlineData("M10,10 Lx", "Expected a number")]
    [InlineData("M0,0 A5,5 0 2 0 10,10", "Arc flag must be 0 or 1")]
    [InlineData("M0,0 A5,5 0 1", "ended while an arc flag was expected")]
    public void malformed_path_data_is_rejected_with_a_format_exception(string pathData, string messageFragment)
    {
        //Act
        var thrown = Record.Exception(() => SvgPathToPdf.CountSegments(pathData));

        //Assert
        thrown.Should().BeOfType<FormatException>();
        thrown.Message.Should().Contain(messageFragment);
    }
```

The same counting method is what lets the suite sweep the application's whole
corpus of art in two tests: every layer of every emblem, and every layer of the
shared ornaments, parsed and required to produce at least one segment.

**Where to look.**
`InannaOctaquetra/src/libs/InannaOctaquetra.Reading/Services/Pdf/SvgPathToPdf.cs`
(`CountSegments`, `ISink`, `Builder` and `SegmentCounter`)
`InannaOctaquetra/tests/libs/InannaOctaquetra.Reading.Tests/SvgPathToPdfTests.cs`

**Sharp edges.**
- Count the segments the sink is asked for, not the objects the graphics type
  ends up holding. The real builder drops a zero-length line and re-opens a
  sub-path after a close; if the assertion went through the built object the test
  would be asserting the graphics library's behavior rather than the parser's.
- Decide what a close-path counts as and write it into a test. Here `Close()`
  increments, so a four-sided figure drawn with three line commands and a `Z`
  counts four, and the test that says so is the documentation for everyone who
  writes the next assertion.
- The counting sink must be the strict one. Validation that lives only in the
  test implementation is validation the shipped path never gets, so keep it to
  checks whose failure means the input was malformed - a non-finite coordinate -
  rather than checks about how the output is used.
- A public method that exists for the self-test is worth saying so in its doc
  comment. Otherwise it reads as API surface, and the next person adds an
  overload to it.

### Drive a game session through recording fakes for every seam it takes

**When you want this.** Most of an application's behavior - which screen follows
which, what is saved and when, what the music is told, what happens when a link
cannot open - lives in one object that the running application drives step by
step. You want to walk that object through whole flows in a unit test, press by
press, and assert on everything it asked of the outside world.

**The MVVM shape.** The session is a plain class in the game library that takes
every outside dependency through its constructor as an interface: stored
settings, sound output, the music director and a link opener. The host builds it
with the real implementations. The test project keeps one hand-written fake per
seam in a shared `Support` folder, each recording what it was asked as plain
data, and a driver class that builds a session around them and knows how to get
from one screen to the next with real menu input.

**Code.**

The session asks for four seams and nothing else:

```csharp
// From CodeBrix.Samples/BrixInvaders/src/libs/BrixInvaders.Game/Session/GameSession.cs
public GameSession(IGameSettings settings, ISoundOutput sound, IMusicDirector music, IExternalLinkOpener links, int seed)
{
    Settings = settings ?? throw new ArgumentNullException(nameof(settings));
    _sound = sound ?? throw new ArgumentNullException(nameof(sound));
    _music = music ?? throw new ArgumentNullException(nameof(music));
    _links = links ?? throw new ArgumentNullException(nameof(links));
    _seeds = new Random(seed);
    HighScores = settings.LoadHighScores();
    SettingsMenu = new SettingsMenu(settings);
    Screens = CreateMachine();
}
```

The driver builds the session around the fakes, lets a test adjust the stored
settings first, and moves between screens with the same presses a player makes:

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Support/SessionDriver.cs
public SessionDriver(Action<MemoryGameSettings> configure = null, int seed = 11)
{
    configure?.Invoke(Settings);
    Session = new GameSession(Settings, Sound, Music, Links, seed);
}
// ...
public MemoryGameSettings Settings { get; } = new MemoryGameSettings();

public RecordingSoundOutput Sound { get; } = new RecordingSoundOutput();

public RecordingMusicDirector Music { get; } = new RecordingMusicDirector();

public FakeLinkOpener Links { get; } = new FakeLinkOpener();

public GameSession Session { get; }

public void Press(MenuInput input) => Session.Update(Step, input, GameInput.None);
// ...
public void ToBriefing()
{
    ToTitle();
    Press(Confirm);
    Press(Confirm);
    Press(Confirm);
}

public void ToPlaying()
{
    ToBriefing();
    Wait(ScreenStateMachine.BriefingMinSeconds + Step);
    Press(Confirm);
}
```

A recording fake keeps every call as a short string, so an assertion reads like
the policy it checks:

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Support/RecordingMusicDirector.cs
/// <summary>Records every call the game makes to the music seam, as short strings ("OnSector(1)").</summary>
internal sealed class RecordingMusicDirector : IMusicDirector
{
    public List<string> Calls { get; } = new List<string>();
    // ...
    public void OnSector(int sector) => Calls.Add($"OnSector({sector})");

    public void OnBoss(int sector) => Calls.Add($"OnBoss({sector})");
    // ...
    public void SetVolumes(double master, double music, double effects) => Calls.Add($"SetVolumes({master}, {music}, {effects})");
    // ...
}
```

A test is then a walk through the menus and a look at what each seam recorded:

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Session/ScreenFlowTests.cs
[Fact]
public void volume_changes_reach_the_mixer_and_the_music_director()
{
    //Arrange
    var driver = new SessionDriver();
    driver.ToTitle();
    driver.Press(SessionDriver.Down);
    driver.Press(SessionDriver.Down);
    driver.Press(SessionDriver.Confirm);

    //Act
    driver.Press(SessionDriver.Left);

    //Assert
    driver.Session.CurrentScreen.Should().Be(GameScreen.Settings);
    driver.Settings.MasterVolume.Should().Be(0.7);
    driver.Sound.Levels.Last().Should().Be((0.7, 0.8));
    driver.Music.Calls.Last().Should().Be("SetVolumes(0.7, 0.6, 0.8)");
}
```

**Where to look.**
`BrixInvaders/src/libs/BrixInvaders.Game/Session/GameSession.cs`
`BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Support/` (`SessionDriver.cs`,
`MemoryGameSettings.cs`, `RecordingSoundOutput.cs`, `RecordingMusicDirector.cs`,
`FakeLinkOpener.cs`)
`BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Session/ScreenFlowTests.cs` and
`Session/AutoPilotTests.cs`
`BrixInvaders/tests/libs/BrixInvaders.Game.Tests/AssemblyInfo.cs`

**Sharp edges.**
- Let the test configure the fakes before the session exists. The session reads
  the high scores, the defaults and the unlocked sectors in its constructor, so
  a setting changed afterwards is not the one it started with.
- Move between screens with real presses, not by setting the current screen.
  The flow then goes through the same state machine the player uses, and the
  driver's helpers are the one place to change when a screen is added.
- Record calls as data a test can compare whole - short strings, tuples, the
  options object itself. A list of strings fails with a readable diff when the
  order of calls changes.
- Give each fake the one knob a failure path needs, such as the link opener's
  result, rather than a general mocking setup; the tests of the no-browser
  message only flip that flag.
- The music director's fake stands in for the whole music policy. The director
  itself is tested one seam lower, against a fake of the engine calls, so neither
  suite needs a model or an audio device - see
  [Put the music policy behind an interface and test it against fakes of the engine's music interfaces](BLUEPRINTS-GameEngine.md#put-the-music-policy-behind-an-interface-and-test-it-against-fakes-of-the-engines-music-interfaces).

### Read every asset key back by reflection and prove each one against the real zips

**When you want this.** The application addresses its art, sounds and fonts by
string keys and frame names kept as constants in one class, and a misspelled key
only shows up as a missing picture in play. You want a test that covers every
key the moment someone adds it, without a second list in the test to keep in
step. The Kenney recipe,
[Register downloaded Kenney zip files with RegisterKenneyAssets and load sprites, sounds and fonts from them](BLUEPRINTS-GameEngine.md#register-downloaded-kenney-zip-files-with-registerkenneyassets-and-load-sprites-sounds-and-fonts-from-them),
says to prove every key against the real zips; this is how.

**The MVVM shape.** Not a view-model concern. The asset library keeps its keys as
`const` strings in nested classes and follows one stated convention. A small
catalog class in the same library reads those constants back by reflection. The
test project copies the real zips beside the test binary, registers them with the
engine once, and asks the engine's provider about every key the catalog returns.

**Code.**

The convention is stated in the constants class and followed by every group: an
asset group holds only asset keys, and a frame group names its atlas in an
`Atlas` constant and holds frame names beside it:

```csharp
// From CodeBrix.Samples/BrixInvaders/src/libs/BrixInvaders.Assets/Keys/AssetKeys.cs
/// <summary>The player's ships (3 shapes x 4 colours), their damage overlays and the HUD life icons.</summary>
public static class Ships
{
    /// <summary>The atlas these frames are cut from.</summary>
    public const string Atlas = "kenney:space-shooter-remastered/Spritesheet/sheet";

    /// <summary>Player ship shape 1, blue.</summary>
    public const string PlayerShip1Blue = "playerShip1_blue";
    // ...
}
```

The catalog reads every constant back out and sorts it by that convention:

```csharp
// From CodeBrix.Samples/BrixInvaders/src/libs/BrixInvaders.Assets/Keys/AssetKeyCatalog.cs
private static IEnumerable<(Type Group, FieldInfo Field, string Value)> Constants() =>
    typeof(AssetKeys).GetNestedTypes(BindingFlags.Public)
        .SelectMany(group => group
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(field => field.IsLiteral && field.FieldType == typeof(string))
            .Select(field => (group, field, (string)field.GetRawConstantValue())));

private static IReadOnlyList<string> ReadAllKeys() =>
    Constants()
        .Where(constant => constant.Value.StartsWith(KeyPrefix, StringComparison.Ordinal))
        .Select(constant => constant.Value)
        .Distinct(StringComparer.Ordinal)
        .ToList();

private static IReadOnlyList<AtlasFrameGroup> ReadFrameGroups() =>
    Constants()
        .GroupBy(constant => constant.Group)
        .Where(group => group.Any(constant => constant.Field.Name == AtlasFieldName))
        .Select(group => new AtlasFrameGroup(
            group.Key.Name,
            group.Single(constant => constant.Field.Name == AtlasFieldName).Value,
            group.Where(constant => constant.Field.Name != AtlasFieldName)
                .Select(constant => constant.Value)
                .Distinct(StringComparer.Ordinal)
                .ToList()))
        .ToList();
```

The tests ask the provider about every key, with its exact spelling, and look
every frame up in its atlas:

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/libs/BrixInvaders.Assets.Tests/AssetKeysTests.cs
[Fact]
public void every_key_resolves_through_the_provider_with_its_exact_spelling()
{
    //Arrange
    List<string> problems = [];

    //Act
    foreach (string key in AssetKeyCatalog.AllKeys)
    {
        if (!_providers.TryDescribe(key, out GameAssetDescriptor descriptor) || descriptor is null)
        {
            problems.Add($"not found: {key}");
        }
        else if (!string.Equals(descriptor.Key, key, StringComparison.Ordinal))
        {
            problems.Add($"spelled '{key}', provider says '{descriptor.Key}'");
        }
        else if (descriptor.Properties[KenneyAssetProperties.Materializable] != "true")
        {
            problems.Add($"not materializable: {key}");
        }
    }

    //Assert
    problems.Should().BeEmpty();
    AssetKeyCatalog.AllKeys.Should().Contain(AssetKeys.Atlases.Main);
}
// ...
[Fact]
public void every_frame_the_game_relies_on_exists_in_its_atlas()
{
    //Arrange
    List<string> missing = [];

    //Act
    foreach (AtlasFrameGroup group in AssetKeyCatalog.FrameGroups)
    {
        Tilesheet atlas = BrixInvadersAssets.LoadImage(TestAssets.Engine, group.AtlasKey);
        missing.AddRange(group.FrameNames
            .Where(frame => atlas.GetRegion(frame) is null)
            .Select(frame => $"{group.GroupName}: {frame}"));
    }
    // ...
}
```

The zips reach the test binary the same way they reach the game:

```xml
<!-- From CodeBrix.Samples/BrixInvaders/tests/libs/BrixInvaders.Assets.Tests/BrixInvaders.Assets.Tests.csproj -->
<ItemGroup>
  <!-- The game's own Kenney bundles (CC0) and the promo image, copied beside the test executable in the same
       assets/kenney layout the game ships. See FIXTURES-LICENSE.txt. They are None items rather than Content:
       the CodeBrix.Platform build targets re-root every copy-to-output Content item of a non-head project under
       $(AssemblyName)/, which on Linux collides with the extensionless test executable of the same name. -->
  <None Include="..\..\..\assets\kenney\**\*" Link="assets\kenney\%(RecursiveDir)%(Filename)%(Extension)" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

**Where to look.**
`BrixInvaders/src/libs/BrixInvaders.Assets/Keys/AssetKeys.cs` (the class remarks
state the convention) and `Keys/AssetKeyCatalog.cs`
`BrixInvaders/src/libs/BrixInvaders.Game/Hosting/BrixInvadersGameHost.cs` (`LoadAssets`:
the same catalog checked by the Kenney provider's `CheckKeys` and summarized in the
start-up log)
`BrixInvaders/tests/libs/BrixInvaders.Assets.Tests/AssetKeysTests.cs`,
`TestAssets.cs`, `AssemblyInfo.cs` and `BrixInvaders.Assets.Tests.csproj`

**Sharp edges.**
- A list of keys written out in the test drifts from the constants. Reading the
  constants back means a key is under test from the moment it is declared.
- Reflection finds only what the convention describes, so write the convention
  down where the constants are. Here the remarks on the constants class say what
  an asset group and a frame group are, and the catalog's grouping follows them.
- Compare spellings ordinally. The engine's tilesheet registry is ordinal, so a
  key that differs only in case can be found by a lenient lookup and still miss
  at draw time; the test checks the provider's own spelling against the
  constant.
- Keys built by helper methods - a ship from a shape and a color - are not
  constants and the catalog cannot see them. Test every combination of each
  helper separately, as the same test class does.
- Registering the zips touches the engine's process-wide registries, so the
  asset test assembly runs its tests one at a time.

### Let an autopilot play through the player's input path and keep its saves apart

**When you want this.** You want an unattended run of the real application that
gets deep into it - through the menus, into play, to the boss, to game over and
the save of a high score - so the log can be read afterwards, and you do not want
those runs to touch the player's own settings or records. This differs from
[Drive a running application from an environment variable and report to the log](BLUEPRINTS-Testing.md#drive-a-running-application-from-an-environment-variable-and-report-to-the-log),
which evaluates whatever script the variable holds: here the variable switches on
one fixed behavior that supplies input exactly where a player would, and the same
variable moves the settings store somewhere disposable. It is closer to
[Check audible-only behavior with an opt-in unattended walkthrough](BLUEPRINTS-Testing.md#check-audible-only-behavior-with-an-opt-in-unattended-walkthrough),
which also lives in the shipped library and reports only to the log, but a
walkthrough calls the library's own methods in a fixed order, while the autopilot
plays through the same input path as the keyboard and gamepad.

**The MVVM shape.** Not a view-model concern. A small class in the game library
reads the session's state each step and answers with a menu press and a play
input, reusing the pilot the attract-mode demo already has. The host consults it
only when the player gave no input that step. The start-up code that opens the
settings store checks the same variable and opens a scratch store instead.

**Code.**

The autopilot is a decision per screen, with a pause on each before it confirms,
and the demo's pilot during play:

```csharp
// From CodeBrix.Samples/BrixInvaders/src/libs/BrixInvaders.Game/Session/AutoPilot.cs
public static bool IsRequested() => Environment.GetEnvironmentVariable(Variable) == "1";
// ...
public MenuInput Menu(GameSession session)
{
    ArgumentNullException.ThrowIfNull(session);
    var screens = session.Screens;
    var waited = screens.ScreenTime >= MenuDelaySeconds;
    return screens.CurrentScreen switch
    {
        GameScreen.Title when waited && screens.TitleCursor == TitleMenuItem.Play => new MenuInput(confirm: true),
        GameScreen.Title when waited => new MenuInput(up: true),
        GameScreen.ShipSelect or GameScreen.DifficultySelect or GameScreen.SectorBriefing or GameScreen.SectorClear
            or GameScreen.HighScoreEntry or GameScreen.HighScores when waited => new MenuInput(confirm: true),
        GameScreen.GameOver when screens.ScreenTime >= ScreenStateMachine.GameOverMinSeconds + 1 => new MenuInput(confirm: true),
        _ => MenuInput.None,
    };
}
// ...
public GameInput Play(GameSession session)
{
    ArgumentNullException.ThrowIfNull(session);
    return session.CurrentScreen == GameScreen.Playing && session.Game != null ? _pilot.Decide(session.Game) : GameInput.None;
}
```

The host fills in only what the player left empty, so the keyboard and a
gamepad still work alongside it:

```csharp
// From CodeBrix.Samples/BrixInvaders/src/libs/BrixInvaders.Game/Hosting/BrixInvadersGameHost.cs
var menu = GameControls.ReadMenu(_input, clicked);
var play = GameControls.ReadPlay(_input);
if (_autoPilot != null)
{
    menu = menu.HasAnyInput ? menu : _autoPilot.Menu(_session);
    play = play.HasAnyInput ? play : _autoPilot.Play(_session);
}

_session.Update(Playfield.FixedStep, menu, play);
```

The store opens once, and an autopilot run gets a scratch folder:

```csharp
// From CodeBrix.Samples/BrixInvaders/src/libs/BrixInvaders.Game/Hosting/GameStartup.cs
public static string OpenSettingsStore()
{
    if (!SettingsService.IsInitialized)
    {
        if (AutoPilot.IsRequested())
        {
            var folder = Path.Combine(Path.GetTempPath(), AutoPilotSettingsFolderName);
            Directory.CreateDirectory(folder);
            SettingsService.Initialize(folder);
        }
        else
        {
            SettingsService.Initialize();
        }
    }

    return SettingsService.DirectoryPath ?? string.Empty;
}
```

Because the autopilot only reads a session and returns inputs, a unit test can
let it play:

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Session/AutoPilotTests.cs
[Fact]
public void the_autopilot_reaches_play_and_plays()
{
    //Arrange
    var driver = new SessionDriver();
    var pilot = new AutoPilot();
    driver.ToTitle();

    //Act
    Drive(driver, pilot, 12);

    //Assert
    driver.Session.CurrentScreen.Should().Be(GameScreen.Playing);
    driver.Session.Game.StepCount.Should().BeGreaterThan(200);
    driver.Session.Events.Should().Contain(gameEvent => gameEvent.Kind == GameEventKind.PlayerFired);
}
```

**Where to look.**
`BrixInvaders/src/libs/BrixInvaders.Game/Session/AutoPilot.cs`
`BrixInvaders/src/libs/BrixInvaders.Game/Hosting/GameStartup.cs`
`BrixInvaders/src/libs/BrixInvaders.Game/Hosting/BrixInvadersGameHost.cs` (the
`_autoPilot` field, `OnEngineInitialized` and `Step`)
`BrixInvaders/src/BrixInvaders.UI/App.xaml.cs` (the first call to `OpenSettingsStore`)
`BrixInvaders/src/libs/BrixInvaders.GameLogic/Attract/AttractPilot.cs`
`BrixInvaders/tests/libs/BrixInvaders.Game.Tests/Session/AutoPilotTests.cs`

**Sharp edges.**
- Supply input only where the player supplied none. The run then goes through
  exactly the code a player's presses go through, and a person watching can
  take over at any moment.
- Wait on each screen before confirming. Some screens ignore a confirm until
  they have been up for a minimum time, the title's cursor has to be walked to
  Play first, and the log reads better with every screen actually shown.
- Choose the store's folder where the store is first opened. The store is
  process-global and opens once, from the `App` constructor, and the host's later
  call does nothing; a switch checked anywhere later would be too late to keep
  the run's high scores out of the player's table.
- Reuse the pilot the game already has for its attract demo. The autopilot adds
  only the menu walking, so it plays real games with the same rules and needs no
  tuning of its own.
- Write one log line saying the autopilot is on. A log from an unattended run
  that does not say so is easy to mistake for a player's session.

### Replace a service at the DI boundary before the view models are built

**When you want this.** A UI test drives the application's real screens through
the PlayTest head, but one service behind them must not do its real work in a
test: a command line the test host owns, a music model that would load, a
browser that would open. You want a fake in its place before the first view
model asks for it, without a test-only code path in the view model.

**The MVVM shape.** The `App` class keeps its parameterless constructor for the
heads and adds an overload that takes an `Action<IServiceCollection>`. That
action runs inside `SimpleServiceResolver.CreateInstance`, after the
application's own registrations, so whatever it registers is in the container
before any view model is constructed. `PlayTestApplication.LaunchAsync` takes a
factory for the application, so the fixture passes `new App(services => ...)`.
The view model asks the resolver as usual; when it takes the last registration,
or the service has no default registration at all, the fake is what it gets.

**Code.**

The application's side of the seam:

```csharp
// From CodeBrix.Samples/PdfSideBySide/src/PdfSideBySide.UI/App.xaml.cs
public App() : this(null) { }

// Alternate hosts may replace services (the startup command line, say) before any view models are constructed.
public App(Action<IServiceCollection> configureServices)
{
    // ...
    SimpleServiceResolver.CreateInstance(HostHelper.GetHost(), services =>
    {
        //Register the app's services here
        services.AddPdfRender();
        configureServices?.Invoke(services);
    });
    // ...
}
```

The fixture launches the application through that overload:

```csharp
// From CodeBrix.Samples/PdfSideBySide/tests/PdfSideBySide.PlayTests/AppFixture.cs
// The test host's own arguments are never documents: the startup command line comes from Startup.
protected override Application CreateApplication() => new App(
    services => services.AddSingleton<IStartupArguments>(Startup));
```

When the fixture is not built on `SampleFixture`, the factory goes straight to
`PlayTestApplication.LaunchAsync`; a subclass of `App` exposes the window so the
fixture can reach the page the application navigated to:

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/BrixInvaders.PlayTests/AppFixture.cs
PlayTestApp app = null;
Application = await PlayTestApplication.LaunchAsync(() => app = new PlayTestApp(services => services
    .AddSingleton<IMusicDirector>(Music)
    .AddSingleton<IExternalLinkOpener>(Links)), new()
{
    ConfigurationAssembly = typeof(AppFixture).Assembly,
});
// ...
// App keeps its window protected; the tests need the page it navigated to, not a second one.
private sealed class PlayTestApp : App
{
    public PlayTestApp(Action<IServiceCollection> configureServices) : base(configureServices) { }
    public Window Window => MainWindow;
}
```

The view model takes the last registration and falls back to the real one:

```csharp
// From CodeBrix.Samples/BrixInvaders/src/BrixInvaders.Core/ViewModels/MainViewModel.cs
//  An alternate host (the PlayTests) may register its own music director and link opener; the game's are the default.
var music = GetServices<IMusicDirector>().LastOrDefault()
    ?? new GeneratedMusicDirector(new EngineGeneratedMusicStarter(), MusicManager.Instance, Engine.Instance.EngineDispatcher);
var links = GetServices<IExternalLinkOpener>().LastOrDefault() ?? new LauncherLinkOpener();
```

**Where to look.**
`PdfSideBySide/src/PdfSideBySide.UI/App.xaml.cs`
`PdfSideBySide/tests/PdfSideBySide.PlayTests/AppFixture.cs`
`BrixInvaders/src/BrixInvaders.UI/App.xaml.cs`
`BrixInvaders/tests/BrixInvaders.PlayTests/AppFixture.cs`
`BrixInvaders/src/BrixInvaders.Core/ViewModels/MainViewModel.cs`

**Also shown by.**
`Teleprompter/src/Teleprompter.UI/App.xaml.cs` and
`Teleprompter/tests/Teleprompter.PlayTests/AppFixture.cs` (the other order: the callback runs
first and the application adds its defaults with `TryAddSingleton`, so the fixture's frame
ticker and recording display are the only registrations; the Android head uses the same
overload from `MainApplication.CreateApp()` to register its display service - see
[Step a hand driven frame ticker so a PlayTest checks timing to the frame](#step-a-hand-driven-frame-ticker-so-a-playtest-checks-timing-to-the-frame))

**Sharp edges.**
- The replacement belongs to the application's constructor overload, not to the
  test head: `PlayTestApplication.LaunchAsync` only takes a factory for the
  application and its options.
- Invoke the action after the application's own registrations. A singleton
  registered twice resolves to the later one, so the fake wins without the
  application removing anything.
- The parameterless constructor forwards `null`, so the heads are unchanged and
  never see the overload.
- Replace services, not view models. The fixture still gets the real view model
  through the page's `DataContext`, so the tests exercise the same bindings and
  commands a user does.

### Share one launch and reset per test with the SampleFixture base class

**When you want this.** Several applications each have a PlayTest suite, and
every one needs the same plumbing: launch the application once per test class,
give each test a fresh page, honour a test's orientation request, clear the
scripted file pickers, and dispose the page's view model and the application at
the end. You want that written once, with a few hooks for what differs.

**The MVVM shape.** Not a view-model concern. A shared props file imports the
PlayTest head and the test packages and links one source file into every suite.
That file holds two generic base classes: `SampleFixture<TPage>`, an xUnit
class fixture that launches the application and rebuilds `TPage` on reset, and
`SampleTest<TFixture, TPage>`, a `PageTest` that resets the fixture before each
test. A suite's fixture overrides `CreateApplication` and whichever hooks it
needs; its test classes derive from `SampleTest`.

**Code.**

The props file links the base classes into each suite that imports it:

```xml
<!-- From CodeBrix.Samples/PlayTestSupport/CodeBrix.Sample.PlayTests.props -->
<Compile Include="$(MSBuildThisFileDirectory)SampleFixture.cs" Link="Support/SampleFixture.cs" />
```

```xml
<!-- From CodeBrix.Samples/PdfSideBySide/tests/PdfSideBySide.PlayTests/PdfSideBySide.PlayTests.csproj -->
<!-- The CodeBrix.Platform version of this sample, for the PlayTest package the shared props reference; set before the import -->
<PropertyGroup>
  <!-- ... the CodeBrixPlayTestPackageVersion property ... -->
</PropertyGroup>
<Import Project="../../../PlayTestSupport/CodeBrix.Sample.PlayTests.props" />
```

The fixture launches once, and a reset builds a new page:

```csharp
// From CodeBrix.Samples/PlayTestSupport/SampleFixture.cs
public abstract class SampleFixture<TPage> : IAsyncLifetime where TPage : FrameworkElement, new()
{
    public PlayTestApplication Application { get; private set; }
    public TPage View { get; private set; }
    public string DataDirectory { get; } = Path.Combine(AppContext.BaseDirectory, "TestResults", "PlayTestData", Guid.NewGuid().ToString("N"));
    protected abstract Application CreateApplication();
    protected virtual void Prepare() { }
    // Adjusts the launch options (for example PlayTestOptions.OpenGL) before the application starts.
    protected virtual void Configure(PlayTestOptions options) { }
    protected virtual Task BeforeResetAsync() => Task.CompletedTask;
    protected virtual Task AfterResetAsync() => Task.CompletedTask;
    protected virtual void Cleanup() { }

    public async ValueTask InitializeAsync()
    {
        Directory.CreateDirectory(DataDirectory);
        Prepare();
        var options = new PlayTestOptions { ConfigurationAssembly = GetType().Assembly };
        Configure(options);
        Application = await PlayTestApplication.LaunchAsync(CreateApplication, options);
    }

    public async Task ResetAsync(ScreenOrientation? orientation = null)
    {
        await BeforeResetAsync();
        Application.FilePickers.Clear();
        await Application.Page.SetContentAsync(() => View = new TPage(), orientation);
        await AfterResetAsync();
    }
    // ...
}

public abstract class SampleTest<TFixture, TPage> : PageTest, IClassFixture<TFixture>, IAsyncLifetime
    where TFixture : SampleFixture<TPage>
    where TPage : FrameworkElement, new()
{
    protected TFixture Fixture { get; }
    protected SampleTest(TFixture fixture) : base(fixture.Application) => Fixture = fixture;

    public async ValueTask InitializeAsync()
    {
        var test = (Xunit.v3.IXunitTest)TestContext.Current.Test;
        test.Traits.TryGetValue(PlayTestOrientationAttribute.CaseTraitName, out var orientations);
        await Fixture.ResetAsync(PlayTestOrientationAttribute.Resolve(test.TestMethod.Method, orientations));
    }
    // ...
}
```

A suite supplies the application, its data, and what to clear after each reset:

```csharp
// From CodeBrix.Samples/PdfSideBySide/tests/PdfSideBySide.PlayTests/AppFixture.cs
public sealed class AppFixture : SampleFixture<MainPage>
{
    public StartupArgumentsFixture Startup { get; } = new();
    public MainViewModel Model => (MainViewModel)View.DataContext;
    // ...
    protected override void Prepare()
    {
        ThreePages = WritePdf("three.pdf", 3);
        FourPages = WritePdf("four.pdf", 4);
        FivePages = WritePdf("five.pdf", 5);
        NotAPdf = Path.Combine(DataDirectory, "notes.pdf");
        File.WriteAllText(NotAPdf, "Plain text with a .pdf name.");
    }

    // A new page reads the startup command line while it loads, so documents a test queued are cleared after it.
    protected override Task AfterResetAsync()
    {
        Startup.Documents = null;
        return Task.CompletedTask;
    }
    // ...
}
```

```csharp
// From CodeBrix.Samples/PdfSideBySide/tests/PdfSideBySide.PlayTests/ApplicationTests.cs
public sealed partial class ApplicationTests(AppFixture fixture) : SampleTest<AppFixture, MainPage>(fixture)
```

**Where to look.**
`PlayTestSupport/SampleFixture.cs`
`PlayTestSupport/CodeBrix.Sample.PlayTests.props`
`PdfSideBySide/tests/PdfSideBySide.PlayTests/AppFixture.cs`
`PdfSideBySide/tests/PdfSideBySide.PlayTests/ApplicationTests.cs`
`KenneyAssetBrowser/tests/KenneyAssetBrowser.PlayTests/AppFixture.cs` (the
`Configure` override that sets `PlayTestOptions.OpenGL`)

**Sharp edges.**
- The page type needs a public parameterless constructor: the reset builds it
  with `new TPage()` through `Application.Page.SetContentAsync`, so each test
  starts from the page's own constructor and `DataContext`.
- Use `Prepare` for data the whole class shares, written under `DataDirectory`
  before the launch, and `BeforeResetAsync` / `AfterResetAsync` for what one
  test may leave behind in a shared fake.
- The application's services are not rebuilt between tests; only the page is.
  A fake that records calls has to be cleared in a reset hook.
- The PlayTest head has to be the same release as the application's
  CodeBrix.Platform packages. Each project states it in
  `CodeBrixPlayTestPackageVersion`; one that does not gets the default in the
  shared props file, which is the version of the applications on the earlier
  line-up of heads.
- `SampleFixture.cs` also sets assembly-wide `Parallelization(Mode = ParallelMode.None)`,
  so every suite that links it runs its tests one at a time against one head.
- The view model is disposed from `DisposeAsync` when it implements
  `IDisposable`, on the UI thread, before the application shuts down.

### Launch once and reset the live page for a process-wide engine

**When you want this.** The application starts something process-wide - a game
engine, an audio device, a static workspace - once, from its page's first
layout or first `Loaded`. A new page for every test would never start it again,
or would start a second one. You want one page for the whole run and a reset
that puts that page's state back instead.

**The MVVM shape.** Not a view-model concern. The fixture launches the
application through a subclass of `App` that exposes its window, keeps the page
the application navigated to, waits until the process-wide object has started,
and records the launch state it will restore. Its `ResetAsync` puts that state
back on the UI thread, waits until the application is idle, and applies the
test's orientation to the same page. The test classes derive from `PageTest`
directly and call that reset before each test.

**Code.**

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/tests/GameEngineMusicDemo.PlayTests/AppFixture.cs
public async ValueTask InitializeAsync()
{
    // The maintainer walkthrough drives the same methods the tests do; it must never run here.
    Environment.SetEnvironmentVariable("GAMEENGINEMUSICDEMO_SELFTEST", null);
    PlayTestApp app = null;
    Application = await PlayTestApplication.LaunchAsync(() => app = new PlayTestApp(), new()
    {
        ConfigurationAssembly = typeof(AppFixture).Assembly,
    });
    View = await Application.EvaluateAsync(() => (MainPage)((Frame)app.Window.Content).Content);
    // The engine, the audio device and MusicManager are process-wide, and the demo starts them once,
    // from the canvas's first layout. Keep this page for the whole run and reset its state instead.
    FirstDemo = await Application.WaitForAsync(() => Demo, demo => demo?.SongStems != null, description: "the started demo");
    // ...
}

public async Task ResetAsync(ScreenOrientation? orientation)
{
    await Application.EvaluateAsync(() =>
    {
        if (Demo.IsPaused) Demo.TogglePause();
        Demo.ReleaseHeldDuck();
        MusicManager.Instance.Stop();
        MusicManager.Instance.ClearDucks();
        foreach (var (name, value) in SliderDefaults) Slider(name).Value = value;
        // ...
    });
    await Application.WaitForAsync(() => MusicManager.Instance.NowPlaying == null && !MusicManager.Instance.HasPendingTransition
        && MusicManager.Instance.ActiveFadeCount == 0 && AudioMixer.MusicDuckMultiplier == 1f, idle => idle,
        description: "silent, unducked music system");
    // Re-lays out the same page; the canvas raises FirstStarted only once, so the demo is not restarted.
    await Application.SetOrientationAsync(orientation);
}
```

```csharp
// From CodeBrix.Samples/GameEngineMusicDemo/tests/GameEngineMusicDemo.PlayTests/ApplicationTests.cs
public sealed partial class ApplicationTests : PageTest, IClassFixture<AppFixture>, IAsyncLifetime
{
    private readonly AppFixture _fixture;
    private static MusicManager Music => MusicManager.Instance;

    public ApplicationTests(AppFixture fixture) : base(fixture.Application) => _fixture = fixture;
    public async ValueTask InitializeAsync()
    {
        var test = (Xunit.v3.IXunitTest)TestContext.Current.Test;
        test.Traits.TryGetValue(PlayTestOrientationAttribute.CaseTraitName, out var caseOrientations);
        await _fixture.ResetAsync(PlayTestOrientationAttribute.Resolve(test.TestMethod.Method, caseOrientations));
    }
    // ...
}
```

When several test classes share the one launch, a collection fixture holds it:

```csharp
// From CodeBrix.Samples/Pinta.Brix/tests/Pinta.Brix.PlayTests/AppFixture.cs
[CollectionDefinition(Name)]
public sealed class AppCollection : ICollectionFixture<AppFixture>
{
    public const string Name = "Pinta.Brix application";
}
// ...
// PintaCore is process-wide and the page subscribes to it once, from its first Loaded. Keep the page the
// application navigated to for the whole run and reset the documents, tool and palette on it instead.
View = await Application.EvaluateAsync(() => (MainPage)((Frame)app.Window.Content).Content);
await Application.WaitForAsync(() => PintaCore.Workspace.HasOpenDocuments, open => open, description: "the launch document");
// ...
[Collection(AppCollection.Name)]
public abstract class PintaTest(AppFixture fixture) : PageTest(fixture.Application), IAsyncLifetime
```

**Where to look.**
`GameEngineMusicDemo/tests/GameEngineMusicDemo.PlayTests/AppFixture.cs`
`GameEngineMusicDemo/tests/GameEngineMusicDemo.PlayTests/ApplicationTests.cs`
`BrixInvaders/tests/BrixInvaders.PlayTests/AppFixture.cs` (brings the game back
to its title in `ResetAsync`)
`Pinta.Brix/tests/Pinta.Brix.PlayTests/AppFixture.cs` (closes every document,
answers any open dialog and opens a new image through File > New)

**Sharp edges.**
- Reach the page through the application's own window, not by building one.
  The `App` subclass in the fixture only exposes the protected `MainWindow`.
- Wait for the process-wide object before the first test. It starts from the
  page's first layout, which comes after the launch returns.
- Restore state through the same paths the application uses where it has them -
  Pinta's reset activates File > New - so the reset cannot drift from what a user
  sees at launch.
- Wait for the application to go idle after the reset, not just for the calls
  to return; fades, queued transitions and dialog handlers finish later.
- Stop the engine before the application is disposed when it reads anything
  the fixture closes afterwards: BrixInvaders calls `Engine.Instance.StopAndWait()`
  before shutting its settings store.

### Hold a mouse button until the game sees it

**When you want this.** The application is a game that reads its input by
sampling the button state once per engine cycle rather than by handling click
events. A PlayTest click goes down and up between two samples, so the game
never sees it. You want a click the game is sure to count.

**The MVVM shape.** Not a view-model concern. A fixture helper moves the pointer
to the canvas, presses the button with `Page.Mouse.DownAsync`, waits on a
condition read from the game, and releases the button in a `finally` once the
game has reacted.

**Code.**

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/BrixInvaders.PlayTests/AppFixture.cs
// The engine samples the mouse button once per engine cycle, so the button stays down until the game has seen it.
public async Task HoldClickAsync<T>(Func<T> probe, Func<T, bool> ready, string description)
{
    var box = await Canvas.BoundingBoxAsync();
    await Application.Page.Mouse.MoveAsync(box.X + (box.Width / 2), box.Y + (box.Height / 2));
    await Application.Page.Mouse.DownAsync();
    try { await WaitAsync(probe, ready, description); }
    finally { await Application.Page.Mouse.UpAsync(); }
}
```

```csharp
// From CodeBrix.Samples/BrixInvaders/tests/BrixInvaders.PlayTests/ApplicationTests.cs
[Fact]
public async Task Title_idle_enters_attract_and_a_click_leaves()
{
    await WaitAsync(() => Session.CurrentScreen, screen => screen == GameScreen.Attract, "attract mode after the idle time",
        (float)(ScreenStateMachine.AttractIdleSeconds + 10) * 1000);
    await WaitAsync(() => Session.Attract?.StepCount ?? 0, steps => steps > 0, "the demo game stepping");
    await _fixture.HoldClickAsync(() => Session.CurrentScreen, screen => screen == GameScreen.Title, "the title after a click");
    (await Page.EvaluateAsync(() => Session.Attract)).Should().BeNull();
}
```

**Where to look.**
`BrixInvaders/tests/BrixInvaders.PlayTests/AppFixture.cs`
`BrixInvaders/tests/BrixInvaders.PlayTests/ApplicationTests.cs`
`BrixInvaders/tests/BrixInvaders.PlayTests/README.md`

**Sharp edges.**
- Wait on what the game did, not on time. The condition - the screen changing,
  the idle clock resetting - is the proof the sample was taken, and
  `WaitForAsync` fails with its description if it never happens.
- Release the button in `finally`, so a failed wait does not leave it down for
  the next test.
- The same sampling defeats keyboard presses, which PlayTest also sends down and
  up within one turn of the UI thread. BrixInvaders therefore only proves that
  key events reach the focused canvas, and drives the game with the mouse.
- A left click on the game canvas leaves it without keyboard focus; the fixture's
  reset gives the canvas focus back with `Focus(FocusState.Programmatic)`.

### Step a hand driven frame ticker so a PlayTest checks timing to the frame

**When you want this.** A UI test has to check something that depends on time passing - a
countdown that shows each number for a second, a pause that holds still, a scroll that moves by
speed times time - and you want the assertion to be exact and the test to take no real time at
all, on any machine.

**The MVVM shape.** The view model takes its frames from a frame-ticker interface resolved from
the container, and `App` registers the real ticker only where nothing else is registered. The
PlayTest fixture constructs `App` with a callback that registers a ticker which stores the
callback on `Start` and invokes it when the test calls `Step`. The test steps frames from inside
`Page.EvaluateAsync`, so each frame runs on the UI thread exactly as a display frame would, and
then asserts on the view model, on the controls and on the screenshot. The view model, the page
and the bindings under test are the real ones.

**Code.**

```csharp
// From CodeBrix.Samples/Teleprompter/tests/Teleprompter.PlayTests/AppFixture.cs
public sealed class AppFixture : SampleFixture<MainPage>
{
    // Time moves only when a test steps it, so a countdown or a pause can be checked to the frame.
    public ManualFrameTicker Ticker { get; } = new();
    public RecordingPrompterDisplay Display { get; } = new();

    public MainViewModel Model => (MainViewModel)View.DataContext;
    // ...

    // The services are replaced at the application's DI boundary, before any view model exists.
    protected override Application CreateApplication() => new App(services =>
    {
        services.AddSingleton<IFrameTicker>(Ticker);
        services.AddSingleton<IPrompterDisplay>(Display);
    });

    protected override Task BeforeResetAsync()
    {
        Ticker.Stop();
        Display.Clear();
        return Task.CompletedTask;
    }
}

public sealed class ManualFrameTicker : IFrameTicker
{
    private Action<TimeSpan> _onFrame;

    public bool IsRunning => _onFrame != null;

    public void Start(Action<TimeSpan> onFrame) => _onFrame = onFrame;

    public void Stop() => _onFrame = null;

    // One frame of the given length, as CompositionTarget.Rendering would deliver it.
    public void Step(TimeSpan elapsed) => _onFrame?.Invoke(elapsed);
}
```

The tests step frames on the UI thread, never longer than the view model's cap unless that is
what they are testing:

```csharp
// From CodeBrix.Samples/Teleprompter/tests/Teleprompter.PlayTests/ApplicationTests.cs
// One frame of the given length (the view model caps a frame at MainViewModel.LongestFrame).
private Task FrameAsync(double seconds) => Page.EvaluateAsync(() =>
{
    Fixture.Ticker.Step(TimeSpan.FromSeconds(seconds));
    return true;
});

// Lets the given time pass in frames of at most a fifth of a second.
private async Task StepAsync(double seconds)
{
    do
    {
        var frame = Math.Min(seconds, 0.2);
        await FrameAsync(frame);
        seconds -= frame;
    }
    while (seconds > 1e-9);
}
```

And a countdown is checked on either side of the second it should last:

```csharp
// From CodeBrix.Samples/Teleprompter/tests/Teleprompter.PlayTests/ApplicationTests.cs
[Fact]
public async Task Countdown_hides_the_text_and_shows_each_number_for_a_second()
{
    await StartPrompterAsync("[Countdown:3]\nHello");

    await Expect(Countdown).ToHaveTextAsync("3");
    await Expect(Countdown).ToBeVisibleAsync();
    (await Page.EvaluateAsync(() => Fixture.TextCanvas.Visibility)).Should().Be(Visibility.Collapsed);
    // ...
    await StepAsync(0.99);
    await Expect(Countdown).ToHaveTextAsync("3");
    await StepAsync(0.02);
    await Expect(Countdown).ToHaveTextAsync("2");
    await StepAsync(1);
    await Expect(Countdown).ToHaveTextAsync("1");
    // ...
    await StepAsync(1);
    await Expect(Countdown).ToBeHiddenAsync();
    (await Page.EvaluateAsync(() => Fixture.TextCanvas.Visibility)).Should().Be(Visibility.Visible);
    (await Page.EvaluateAsync(() => Fixture.Model.Phase)).Should().Be(PrompterPhase.Scrolling);
}
```

**Where to look.**
`Teleprompter/tests/Teleprompter.PlayTests/AppFixture.cs`
`Teleprompter/tests/Teleprompter.PlayTests/ApplicationTests.cs`
`Teleprompter/src/Teleprompter.Core/Services/IFrameTicker.cs`
`Teleprompter/src/Teleprompter.UI/App.xaml.cs`

**Related.**
[Replace a service at the DI boundary before the view models are built](#replace-a-service-at-the-di-boundary-before-the-view-models-are-built)
is the seam this uses;
[Drive a per frame animation from the view model through a replaceable frame ticker](BLUEPRINTS-MVVM.md#drive-a-per-frame-animation-from-the-view-model-through-a-replaceable-frame-ticker)
is the application side of it.

**Sharp edges.**
- Step the frame inside `Page.EvaluateAsync`. The frame handler sets bound properties and
  raises the event the page moves the text from, which must happen on the UI thread, as a real
  display frame would.
- Keep each stepped frame within the view model's cap unless the cap is the thing under test;
  a single long step is cut short and the test's arithmetic no longer matches what happened.
  One test does step a long frame, to prove exactly that cut.
- Stop the ticker in the fixture's reset. The callback belongs to the previous test's view
  model; a ticker that kept it would let the next test drive a page that is gone.
- A loop that steps until a phase is reached needs an upper bound and a clear failure, so a
  phase that never arrives fails the test instead of hanging it.
- Record the other head-supplied service too. A recording display that counts enters and exits
  lets the same tests prove that the view model told the head when the screen appeared and left,
  which is the part an Android device would act on.
- Only the clock is fake. What the real ticker does with `CompositionTarget.Rendering` is not
  exercised by these tests, which is why it is kept small enough to read.
