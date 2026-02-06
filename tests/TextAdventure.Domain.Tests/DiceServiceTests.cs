using FluentAssertions;
using Moq;
using TextAdventure.Application.Services;
using TextAdventure.Domain.Exceptions;
using TextAdventure.Domain.Interfaces;
using TextAdventure.Domain.Models;
using TextAdventure.Domain.Services;

namespace TextAdventure.Domain.Tests;

/// <summary>
/// Unit tests for DiceService - User Story 1: Simple roll flow
/// </summary>
public class DiceServiceTests
{
    private readonly Mock<IDiceExpressionParser> _mockParser;
    private readonly Mock<IDiceRoller> _mockRoller;
    private readonly IDiceService _service;

    public DiceServiceTests()
    {
        _mockParser = new Mock<IDiceExpressionParser>();
        _mockRoller = new Mock<IDiceRoller>();
        _service = new DiceService(_mockParser.Object, _mockRoller.Object);
    }

    #region RollDice Tests (US1)

    [Fact]
    public void RollDice_SimpleExpression_ParsesAndRolls()
    {
        // Arrange
        var expressionStr = "2d6";
        var diceGroup = new DiceGroup(2, 6);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [3, 5]);
        var rollResult = new RollResult(parsedExpression, [groupResult]);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Normal)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr);

        // Assert
        result.Should().NotBeNull();
        result.Expression.Should().Be(parsedExpression);
        result.Total.Should().Be(8); // 3 + 5
        _mockParser.Verify(p => p.Parse(expressionStr), Times.Once);
        _mockRoller.Verify(r => r.Roll(parsedExpression, RollMode.Normal), Times.Once);
    }

    [Fact]
    public void RollDice_WithMode_PassesModeToRoller()
    {
        // Arrange
        var expressionStr = "1d20";
        var diceGroup = new DiceGroup(1, 20);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [15]);
        var rollResult = new RollResult(
            parsedExpression,
            RollMode.Advantage,
            [groupResult],
            selectedRoll: 1,
            alternateTotal: 10,
            alternateGroupResults: null);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Advantage)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr, RollMode.Advantage);

        // Assert
        result.Mode.Should().Be(RollMode.Advantage);
        _mockRoller.Verify(r => r.Roll(parsedExpression, RollMode.Advantage), Times.Once);
    }

    [Fact]
    public void RollDice_ParserThrows_PropagatesException()
    {
        // Arrange
        var expressionStr = "invalid";
        _mockParser.Setup(p => p.Parse(expressionStr))
            .Throws(new DiceExpressionParseException(expressionStr, "Invalid expression"));

        // Act
        var act = () => _service.RollDice(expressionStr);

        // Assert
        act.Should().Throw<DiceExpressionParseException>();
    }

    [Fact]
    public void RollDice_NullExpression_ThrowsArgumentNullException()
    {
        // Act
        var act = () => _service.RollDice(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    #endregion

    #region ValidateExpression Tests (US1)

    [Fact]
    public void ValidateExpression_ValidExpression_ReturnsSuccess()
    {
        // Arrange
        var expressionStr = "2d6";
        var diceGroup = new DiceGroup(2, 6);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockParser.Setup(p => p.TryValidate(expressionStr, out It.Ref<string?>.IsAny))
            .Callback(new TryValidateCallback((string expr, out string? error) => error = null))
            .Returns(true);

        // Act
        var result = _service.ValidateExpression(expressionStr);

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.Expression.Should().Be(parsedExpression);
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public void ValidateExpression_InvalidExpression_ReturnsFailure()
    {
        // Arrange
        var expressionStr = "invalid";
        var errorMessage = "Invalid dice expression";

        _mockParser.Setup(p => p.TryValidate(expressionStr, out It.Ref<string?>.IsAny))
            .Callback(new TryValidateCallback((string expr, out string? error) => error = errorMessage))
            .Returns(false);

        // Act
        var result = _service.ValidateExpression(expressionStr);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Expression.Should().BeNull();
        result.ErrorMessage.Should().Be(errorMessage);
    }

    [Fact]
    public void ValidateExpression_NullExpression_ReturnsFailure()
    {
        // Act
        var result = _service.ValidateExpression(null!);

        // Assert
        result.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().NotBeNullOrEmpty();
    }

    private delegate void TryValidateCallback(string expression, out string? errorMessage);

    #endregion

    #region Orchestration Tests (US1)

    [Fact]
    public void RollDice_CallsParserBeforeRoller()
    {
        // Arrange
        var callOrder = new List<string>();

        var expressionStr = "1d6";
        var diceGroup = new DiceGroup(1, 6);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [4]);
        var rollResult = new RollResult(parsedExpression, [groupResult]);

        _mockParser.Setup(p => p.Parse(expressionStr))
            .Callback(() => callOrder.Add("parse"))
            .Returns(parsedExpression);

        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Normal))
            .Callback(() => callOrder.Add("roll"))
            .Returns(rollResult);

        // Act
        _service.RollDice(expressionStr);

        // Assert
        callOrder.Should().ContainInOrder("parse", "roll");
    }

    #endregion

    #region Advantage Mode Tests (US4)

    [Fact]
    public void RollDice_WithAdvantage_PassesModeToRoller()
    {
        // Arrange
        var expressionStr = "1d20";
        var diceGroup = new DiceGroup(1, 20);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [15]);
        var rollResult = new RollResult(
            parsedExpression,
            RollMode.Advantage,
            [groupResult],
            selectedRoll: 1,
            alternateTotal: 10,
            alternateGroupResults: null);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Advantage)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr, RollMode.Advantage);

        // Assert
        result.Mode.Should().Be(RollMode.Advantage);
        _mockRoller.Verify(r => r.Roll(parsedExpression, RollMode.Advantage), Times.Once);
    }

    [Fact]
    public void RollDice_WithAdvantage_ReturnsHigherRollSelected()
    {
        // Arrange
        var expressionStr = "1d20";
        var diceGroup = new DiceGroup(1, 20);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [18]); // Higher roll selected
        var rollResult = new RollResult(
            parsedExpression,
            RollMode.Advantage,
            [groupResult],
            selectedRoll: 1,
            alternateTotal: 7, // The lower roll
            alternateGroupResults: null);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Advantage)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr, RollMode.Advantage);

        // Assert
        result.SelectedRoll.Should().Be(1);
        result.Total.Should().Be(18);
        result.AlternateTotal.Should().Be(7);
    }

    #endregion

    #region Disadvantage Mode Tests (US4)

    [Fact]
    public void RollDice_WithDisadvantage_PassesModeToRoller()
    {
        // Arrange
        var expressionStr = "1d20";
        var diceGroup = new DiceGroup(1, 20);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [5]);
        var rollResult = new RollResult(
            parsedExpression,
            RollMode.Disadvantage,
            [groupResult],
            selectedRoll: 2,
            alternateTotal: 15,
            alternateGroupResults: null);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Disadvantage)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr, RollMode.Disadvantage);

        // Assert
        result.Mode.Should().Be(RollMode.Disadvantage);
        _mockRoller.Verify(r => r.Roll(parsedExpression, RollMode.Disadvantage), Times.Once);
    }

    [Fact]
    public void RollDice_WithDisadvantage_ReturnsLowerRollSelected()
    {
        // Arrange
        var expressionStr = "1d20";
        var diceGroup = new DiceGroup(1, 20);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [3]); // Lower roll selected
        var rollResult = new RollResult(
            parsedExpression,
            RollMode.Disadvantage,
            [groupResult],
            selectedRoll: 2,
            alternateTotal: 17, // The higher roll
            alternateGroupResults: null);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Disadvantage)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr, RollMode.Disadvantage);

        // Assert
        result.SelectedRoll.Should().Be(2);
        result.Total.Should().Be(3);
        result.AlternateTotal.Should().Be(17);
    }

    #endregion

    #region SelectedRoll Indicator Tests (US4)

    [Fact]
    public void RollDice_WithAdvantageDisadvantage_ReturnsSelectedRollIndicator()
    {
        // Arrange
        var expressionStr = "1d20+5";
        var diceGroup = new DiceGroup(1, 20);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup], 5);
        var groupResult = new DiceGroupResult(diceGroup, [15]);
        var rollResult = new RollResult(
            parsedExpression,
            RollMode.Advantage,
            [groupResult],
            selectedRoll: 1,
            alternateTotal: 12, // 7 + 5
            alternateGroupResults: null);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Advantage)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr, RollMode.Advantage);

        // Assert
        result.SelectedRoll.Should().NotBeNull();
        result.SelectedRoll.Should().BeOneOf(1, 2);
        result.AlternateTotal.Should().NotBeNull();
    }

    [Fact]
    public void RollDice_NormalMode_DoesNotIncludeSelectedRoll()
    {
        // Arrange
        var expressionStr = "1d20";
        var diceGroup = new DiceGroup(1, 20);
        var parsedExpression = new DiceExpression(expressionStr, [diceGroup]);
        var groupResult = new DiceGroupResult(diceGroup, [15]);
        var rollResult = new RollResult(parsedExpression, [groupResult]);

        _mockParser.Setup(p => p.Parse(expressionStr)).Returns(parsedExpression);
        _mockRoller.Setup(r => r.Roll(parsedExpression, RollMode.Normal)).Returns(rollResult);

        // Act
        var result = _service.RollDice(expressionStr, RollMode.Normal);

        // Assert
        result.SelectedRoll.Should().BeNull();
        result.AlternateTotal.Should().BeNull();
    }

    #endregion
}
