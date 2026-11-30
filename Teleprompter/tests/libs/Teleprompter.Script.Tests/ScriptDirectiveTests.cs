using SilverAssertions;
using Teleprompter.Script.Parsing;
using Xunit;

namespace Teleprompter.Script.Tests;

public class ScriptDirectiveTests
{
    [Fact]
    public void ToString_writes_the_directive_as_a_script_would() =>
        new ScriptDirective(DirectiveKind.Countdown, 8).ToString().Should().Be("[Countdown:8]");
}
