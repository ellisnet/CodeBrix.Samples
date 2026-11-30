using System.Linq;
using SilverAssertions;
using Teleprompter.Script.Parsing;
using Xunit;

namespace Teleprompter.Script.Tests;

public class ScriptParserTests
{
    private static ScriptError SingleError(string text)
    {
        var result = ScriptParser.Parse(text);
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(1);
        return result.Errors[0];
    }

    private static ScriptDirective SingleDirective(string text)
    {
        var result = ScriptParser.Parse(text);
        result.IsValid.Should().BeTrue();
        return result.Lines.Single(line => line.IsDirective).Directive;
    }

    [Fact]
    public void Parse_treats_null_as_one_blank_line()
    {
        //Act
        var result = ScriptParser.Parse(null);

        //Assert
        result.IsValid.Should().BeTrue();
        result.Lines.Should().HaveCount(1);
        result.Lines[0].IsBlank.Should().BeTrue();
    }

    [Fact]
    public void Parse_keeps_every_line_with_its_number()
    {
        //Act
        var result = ScriptParser.Parse("First\n\n[Pause:2]\nLast");

        //Assert
        result.IsValid.Should().BeTrue();
        result.Lines.Select(line => line.LineNumber).Should().Equal(1, 2, 3, 4);
        result.Lines[0].Text.Should().Be("First");
        result.Lines[1].IsBlank.Should().BeTrue();
        result.Lines[2].IsDirective.Should().BeTrue();
        result.Lines[3].Text.Should().Be("Last");
    }

    [Fact]
    public void Parse_accepts_windows_and_old_mac_line_endings()
    {
        //Act
        var result = ScriptParser.Parse("One\r\nTwo\rThree");

        //Assert
        result.Lines.Select(line => line.Text).Should().Equal("One", "Two", "Three");
    }

    [Fact]
    public void Parse_ignores_one_trailing_newline()
    {
        //Act
        var result = ScriptParser.Parse("One\nTwo\n");

        //Assert
        result.Lines.Should().HaveCount(2);
    }

    [Fact]
    public void Parse_trims_trailing_white_space_but_keeps_leading_indent()
    {
        //Act
        var result = ScriptParser.Parse("   Indented   ");

        //Assert
        result.Lines[0].Text.Should().Be("   Indented");
    }

    [Theory]
    [InlineData("[Fontsize:5]", DirectiveKind.Fontsize, 5)]
    [InlineData("[Speed:6]", DirectiveKind.Speed, 6)]
    [InlineData("[Pause:4]", DirectiveKind.Pause, 4)]
    [InlineData("[Countdown:20]", DirectiveKind.Countdown, 20)]
    public void Parse_reads_each_directive(string line, DirectiveKind kind, int value)
    {
        //Act
        var directive = SingleDirective(line);

        //Assert
        directive.Kind.Should().Be(kind);
        directive.Value.Should().Be(value);
    }

    [Theory]
    [InlineData("[fontsize:3]")]
    [InlineData("[FONTSIZE:3]")]
    [InlineData("[ Fontsize : 3 ]")]
    [InlineData("  [Font size:3]  ")]
    [InlineData("\t[fONTsIZE:\t3]")]
    public void Parse_ignores_case_and_white_space_in_a_directive(string line) =>
        SingleDirective(line).Should().Match<ScriptDirective>(d => d.Kind == DirectiveKind.Fontsize && d.Value == 3);

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    public void Parse_accepts_the_ends_of_the_level_range(int value) =>
        SingleDirective($"[Speed:{value}]").Value.Should().Be(value);

    [Theory]
    [InlineData("[Fontsize:0]", "Fontsize must be a whole number from 1 to 10.")]
    [InlineData("[Fontsize:11]", "Fontsize must be a whole number from 1 to 10.")]
    [InlineData("[Speed:14]", "Speed must be a whole number from 1 to 10.")]
    [InlineData("[Speed:5.5]", "Speed must be a whole number from 1 to 10.")]
    [InlineData("[Speed:-3]", "Speed must be a whole number from 1 to 10.")]
    [InlineData("[Speed:+3]", "Speed must be a whole number from 1 to 10.")]
    [InlineData("[Speed:fast]", "Speed must be a whole number from 1 to 10.")]
    [InlineData("[Speed:5:3]", "Speed must be a whole number from 1 to 10.")]
    [InlineData("[Pause:0]", "Pause must be a whole number of seconds, 1 or more.")]
    [InlineData("[Pause:99999999999]", "Pause must be a whole number of seconds, 1 or more.")]
    [InlineData("[Countdown:0]", "Countdown must be a whole number of seconds, 1 or more.")]
    [InlineData("[Countdown:2.5]", "Countdown must be a whole number of seconds, 1 or more.")]
    public void Parse_reports_a_value_out_of_range(string line, string message) =>
        SingleError(line).Message.Should().Be(message);

    [Theory]
    [InlineData("[Speed:]", "Speed needs a value, for example [Speed:5].")]
    [InlineData("[speed]", "Speed needs a value, for example [Speed:5].")]
    [InlineData("[Pause]", "Pause needs a value, for example [Pause:4].")]
    [InlineData("[Countdown: ]", "Countdown needs a value, for example [Countdown:10].")]
    [InlineData("[Fontsize]", "Fontsize needs a value, for example [Fontsize:5].")]
    public void Parse_reports_a_missing_value(string line, string message) =>
        SingleError(line).Message.Should().Be(message);

    [Fact]
    public void Parse_reports_a_misspelt_directive_name() =>
        SingleError("[Speeed:5]").Message.Should().Be(
            "\"Speeed\" is not a directive; the directives are Fontsize, Speed, Pause and Countdown.");

    [Theory]
    [InlineData("[Applause]")]
    [InlineData("[Scene 2: The Kitchen]")]
    [InlineData("[]")]
    [InlineData("[:5]")]
    [InlineData("Now wait [Pause:3] for it")]
    [InlineData("[Pause:3] and then")]
    [InlineData("before [Pause:3]")]
    [InlineData("[Pause:3")]
    public void Parse_shows_other_bracketed_text_as_text(string line)
    {
        //Act
        var result = ScriptParser.Parse(line);

        //Assert
        result.IsValid.Should().BeTrue();
        result.Lines.Should().HaveCount(1);
        result.Lines[0].IsDirective.Should().BeFalse();
        result.Lines[0].Text.Should().Be(line);
    }

    [Fact]
    public void Parse_reports_every_problem_with_its_line()
    {
        //Act
        var result = ScriptParser.Parse("Hello\n[Speed:14]\nWorld\n  [Pause:0]  \n[Countdown:3]");

        //Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Select(e => e.ToString()).Should().Equal(
            "Line 2: [Speed:14]: Speed must be a whole number from 1 to 10.",
            "Line 4: [Pause:0]: Pause must be a whole number of seconds, 1 or more.");
    }

    [Fact]
    public void Parse_gives_each_text_line_the_font_level_above_it()
    {
        //Act
        var result = ScriptParser.Parse("A\n[Fontsize:2]\nB\nC\n[fontsize:9]\nD");

        //Assert
        var text = result.Lines.Where(line => !line.IsDirective).ToList();
        text.Select(line => line.FontLevel).Should().Equal(ScriptParser.DefaultFontLevel, 2, 2, 9);
        result.Lines.Where(line => line.IsDirective).Select(line => line.FontLevel).Should().Equal(2, 9);
    }

    [Fact]
    public void Parse_does_not_change_font_level_for_other_directives()
    {
        //Act
        var result = ScriptParser.Parse("[Speed:9]\n[Pause:2]\nA");

        //Assert
        result.Lines.Select(line => line.FontLevel).Should().Equal(5, 5, 5);
    }
}
