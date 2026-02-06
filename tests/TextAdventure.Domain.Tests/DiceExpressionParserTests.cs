using FluentAssertions;
using TextAdventure.Domain.Exceptions;
using TextAdventure.Domain.Interfaces;
using TextAdventure.Domain.Services;

namespace TextAdventure.Domain.Tests;

/// <summary>
/// Unit tests for DiceExpressionParser - User Story 1: Simple dice expressions
/// </summary>
public class DiceExpressionParserTests
{
    private readonly IDiceExpressionParser _parser;

    public DiceExpressionParserTests()
    {
        _parser = new DiceExpressionParser();
    }

    #region Simple Dice Expressions (US1)

    [Theory]
    [InlineData("2d6", 2, 6)]
    [InlineData("1d20", 1, 20)]
    [InlineData("3d8", 3, 8)]
    [InlineData("10d10", 10, 10)]
    [InlineData("1d4", 1, 4)]
    [InlineData("1d100", 1, 100)]
    public void Parse_SimpleDiceExpression_ReturnsParsedExpression(string expression, int expectedCount, int expectedSides)
    {
        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Should().NotBeNull();
        result.RawExpression.Should().Be(expression);
        result.DiceGroups.Should().HaveCount(1);
        result.DiceGroups[0].Count.Should().Be(expectedCount);
        result.DiceGroups[0].Sides.Should().Be(expectedSides);
        result.Modifier.Should().Be(0);
    }

    [Theory]
    [InlineData("d20", 1, 20)]
    [InlineData("d6", 1, 6)]
    [InlineData("d100", 1, 100)]
    public void Parse_ShorthandDiceExpression_DefaultsToOneDie(string expression, int expectedCount, int expectedSides)
    {
        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Should().NotBeNull();
        result.RawExpression.Should().Be(expression);
        result.DiceGroups.Should().HaveCount(1);
        result.DiceGroups[0].Count.Should().Be(expectedCount);
        result.DiceGroups[0].Sides.Should().Be(expectedSides);
    }

    [Fact]
    public void Parse_ZeroDice_ReturnsZeroCount()
    {
        // Arrange
        var expression = "0d6";

        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.DiceGroups.Should().HaveCount(1);
        result.DiceGroups[0].Count.Should().Be(0);
        result.DiceGroups[0].Sides.Should().Be(6);
    }

    #endregion

    #region Validation (US1)

    [Fact]
    public void IsValid_ValidSimpleExpression_ReturnsTrue()
    {
        // Act & Assert
        _parser.IsValid("2d6").Should().BeTrue();
        _parser.IsValid("d20").Should().BeTrue();
        _parser.IsValid("1d100").Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    [InlineData("2dd6")]
    [InlineData("2d")]
    [InlineData("d")]
    public void IsValid_InvalidExpression_ReturnsFalse(string expression)
    {
        // Act & Assert
        _parser.IsValid(expression).Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("abc")]
    public void Parse_InvalidExpression_ThrowsDiceExpressionParseException(string expression)
    {
        // Act
        var act = () => _parser.Parse(expression);

        // Assert
        act.Should().Throw<DiceExpressionParseException>();
    }

    [Fact]
    public void Parse_ExpressionExceedsMaxLength_ThrowsException()
    {
        // Arrange
        var longExpression = new string('d', 201);

        // Act
        var act = () => _parser.Parse(longExpression);

        // Assert
        act.Should().Throw<DiceExpressionParseException>();
    }

    [Fact]
    public void Parse_Null_ThrowsArgumentNullException()
    {
        // Act
        var act = () => _parser.Parse(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    #endregion

    #region Constraint Validation (US1)

    [Fact]
    public void Parse_DiceCountExceedsMax_ThrowsException()
    {
        // Arrange - more than 100 dice
        var expression = "101d6";

        // Act
        var act = () => _parser.Parse(expression);

        // Assert
        act.Should().Throw<DiceExpressionParseException>();
    }

    [Fact]
    public void Parse_DiceSidesExceedsMax_ThrowsException()
    {
        // Arrange - more than 1000 sides
        var expression = "1d1001";

        // Act
        var act = () => _parser.Parse(expression);

        // Assert
        act.Should().Throw<DiceExpressionParseException>();
    }

    [Fact]
    public void Parse_ZeroSides_ThrowsException()
    {
        // Arrange - 0 sides is invalid
        var expression = "1d0";

        // Act
        var act = () => _parser.Parse(expression);

        // Assert
        act.Should().Throw<DiceExpressionParseException>();
    }

    #endregion

    #region Case Insensitivity (US1)

    [Theory]
    [InlineData("2D6")]
    [InlineData("2d6")]
    [InlineData("D20")]
    public void Parse_CaseInsensitive_ParsesCorrectly(string expression)
    {
        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Should().NotBeNull();
        result.DiceGroups.Should().HaveCount(1);
    }

    #endregion

    #region Whitespace Handling (US1)

    [Theory]
    [InlineData(" 2d6")]
    [InlineData("2d6 ")]
    [InlineData(" 2d6 ")]
    public void Parse_WithWhitespace_ParsesCorrectly(string expression)
    {
        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Should().NotBeNull();
        result.DiceGroups.Should().HaveCount(1);
        result.DiceGroups[0].Count.Should().Be(2);
        result.DiceGroups[0].Sides.Should().Be(6);
    }

    #endregion

    #region Positive Modifiers (US2)

    [Theory]
    [InlineData("1d20+5", 1, 20, 5)]
    [InlineData("2d6+3", 2, 6, 3)]
    [InlineData("d8+10", 1, 8, 10)]
    [InlineData("3d4+1", 3, 4, 1)]
    public void Parse_PositiveModifier_ReturnsCorrectModifier(string expression, int expectedCount, int expectedSides, int expectedModifier)
    {
        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Should().NotBeNull();
        result.DiceGroups.Should().HaveCount(1);
        result.DiceGroups[0].Count.Should().Be(expectedCount);
        result.DiceGroups[0].Sides.Should().Be(expectedSides);
        result.Modifier.Should().Be(expectedModifier);
    }

    [Fact]
    public void Parse_LargePositiveModifier_ParsesCorrectly()
    {
        // Arrange
        var expression = "1d20+100";

        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Modifier.Should().Be(100);
    }

    #endregion

    #region Negative Modifiers (US2)

    [Theory]
    [InlineData("1d20-5", 1, 20, -5)]
    [InlineData("2d6-2", 2, 6, -2)]
    [InlineData("d8-1", 1, 8, -1)]
    [InlineData("3d4-10", 3, 4, -10)]
    public void Parse_NegativeModifier_ReturnsCorrectModifier(string expression, int expectedCount, int expectedSides, int expectedModifier)
    {
        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Should().NotBeNull();
        result.DiceGroups.Should().HaveCount(1);
        result.DiceGroups[0].Count.Should().Be(expectedCount);
        result.DiceGroups[0].Sides.Should().Be(expectedSides);
        result.Modifier.Should().Be(expectedModifier);
    }

    [Fact]
    public void Parse_LargeNegativeModifier_ParsesCorrectly()
    {
        // Arrange
        var expression = "1d20-50";

        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Modifier.Should().Be(-50);
    }

    [Fact]
    public void IsValid_ExpressionWithModifier_ReturnsTrue()
    {
        // Act & Assert
        _parser.IsValid("1d20+5").Should().BeTrue();
        _parser.IsValid("2d6-2").Should().BeTrue();
    }

    #endregion

    #region Complex Expressions (US3)

    [Fact]
    public void Parse_MultipleDiceGroups_ReturnsAllGroups()
    {
        // Arrange
        var expression = "2d6+1d4";

        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.Should().NotBeNull();
        result.DiceGroups.Should().HaveCount(2);
        result.DiceGroups[0].Count.Should().Be(2);
        result.DiceGroups[0].Sides.Should().Be(6);
        result.DiceGroups[1].Count.Should().Be(1);
        result.DiceGroups[1].Sides.Should().Be(4);
    }

    [Fact]
    public void Parse_MultipleDiceGroupsWithModifier_ReturnsCorrectly()
    {
        // Arrange
        var expression = "2d6+1d4+3";

        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.DiceGroups.Should().HaveCount(2);
        result.Modifier.Should().Be(3);
    }

    [Fact]
    public void Parse_ThreeDiceGroups_ReturnsAllGroups()
    {
        // Arrange
        var expression = "1d8+1d6+1d4";

        // Act
        var result = _parser.Parse(expression);

        // Assert
        result.DiceGroups.Should().HaveCount(3);
        result.DiceGroups[0].Should().BeEquivalentTo(new { Count = 1, Sides = 8 });
        result.DiceGroups[1].Should().BeEquivalentTo(new { Count = 1, Sides = 6 });
        result.DiceGroups[2].Should().BeEquivalentTo(new { Count = 1, Sides = 4 });
    }

    #endregion
}
