using SilverAssertions;
using Teleprompter.Script.Parsing;
using Xunit;

namespace Teleprompter.Script.Tests;

public class ScriptErrorTests
{
    [Fact]
    public void ToString_names_the_line_the_text_and_the_problem() =>
        new ScriptError(12, "[Speed:14]", "Speed must be a whole number from 1 to 10.").ToString()
            .Should().Be("Line 12: [Speed:14]: Speed must be a whole number from 1 to 10.");

    [Fact]
    public void null_text_and_message_become_empty()
    {
        //Act
        var error = new ScriptError(1, null, null);

        //Assert
        error.LineText.Should().BeEmpty();
        error.Message.Should().BeEmpty();
    }
}
