# Teleprompter.PlayTests

Serialized xUnit v3 UI tests run the shared application XAML and real view models through CodeBrix.Platform.PlayTest. Assertions use SilverAssertions and PlayTest's retrying `Expect(...)`. Nullable and implicit usings are disabled explicitly in the project.

From `Teleprompter/`:

```bash
dotnet test --project tests/Teleprompter.PlayTests/Teleprompter.PlayTests.csproj -c Release
```

Visible landscape preview (the default orientation, with 250 ms between actions):

```bash
CODEBRIX_PLAYTEST_HEADED=1 \
  dotnet test --project tests/Teleprompter.PlayTests/Teleprompter.PlayTests.csproj -c Release
```

Visible portrait/dark preview:

```bash
CODEBRIX_PLAYTEST_HEADED=1 CODEBRIX_PLAYTEST_ORIENTATION=portrait \
CODEBRIX_PLAYTEST_THEME=dark \
  dotnet test --project tests/Teleprompter.PlayTests/Teleprompter.PlayTests.csproj -c Release
```

Set `CODEBRIX_PLAYTEST_SLOWMO` to override the delay, including `0` for full speed. Headless runs default to zero.

Coverage: The empty editor and Start enablement for blank text, every directive problem listed with its line number and the prompter refusing to start, a fixed script clearing the list, the black prompter with the text just below the bottom edge (screen pixels), scrolling as frames pass, a long frame capped to the longest step, a countdown hiding the text and showing each number for one whole second (screen pixels), a pause holding the text once its line reaches the middle, Fontsize levels scaled from the screen height, white text, every line centered with the short line's ink symmetric across the screen (screen pixels), long lines wrapping to the width, directive lines hidden and blank lines keeping their space, the back arrow (during a countdown) and Escape returning to the editor with the text kept, a second Start playing from the beginning, the screen staying black after the last line with the frame ticker stopped (screen pixels), and portrait text size and wrapping.

The fixture replaces the frame ticker with a ManualFrameTicker and the display service with a RecordingPrompterDisplay, both registered through the App constructor's services callback before the view model exists. Time moves only when a test steps a frame, so countdowns, pauses and scrolling are asserted to the frame with no real time passing; the recording display counts how often the prompter was entered and left. Android's full-screen and keep-awake behavior and the real display clock are not covered.

Screenshots go under the test output's `TestResults/PlayTest/`. Failed locator actions include a screenshot and UI-tree description. Screenshots remain for inspection.

See [shared setup and API examples](../../../PlayTestSupport/README.md) for running options, project-level orientation/theme defaults, per-test overrides, and scripted file/folder pickers.
