using FluentAssertions;
using Moq;
using TextAdventure.Domain.Interfaces;
using TextAdventure.Domain.Models;
using TextAdventure.Domain.Services;

namespace TextAdventure.Domain.Tests;

/// <summary>
/// Unit tests for DiceRoller - User Story 1: Simple dice rolling
/// </summary>
public class DiceRollerTests
{
    private readonly Mock<IRandomGenerator> _mockRng;
    private readonly IDiceRoller _roller;

    public DiceRollerTests()
    {
        _mockRng = new Mock<IRandomGenerator>();
        _roller = new DiceRoller(_mockRng.Object);
    }

    #region RollGroup Tests (US1)

    [Fact]
    public void RollGroup_SingleDie_ReturnsCorrectResult()
    {
        // Arrange
        var group = new DiceGroup(1, 6);
        _mockRng.Setup(r => r.RollDie(6)).Returns(4);

        // Act
        var result = _roller.RollGroup(group);

        // Assert
        result.Should().NotBeNull();
        result.Group.Should().Be(group);
        result.IndividualRolls.Should().HaveCount(1);
        result.IndividualRolls[0].Should().Be(4);
        result.Subtotal.Should().Be(4);
    }

    [Fact]
    public void RollGroup_MultipleDice_ReturnsAllRolls()
    {
        // Arrange
        var group = new DiceGroup(3, 6);
        var sequence = new Queue<int>([3, 5, 2]);
        _mockRng.Setup(r => r.RollDie(6)).Returns(() => sequence.Dequeue());

        // Act
        var result = _roller.RollGroup(group);

        // Assert
        result.IndividualRolls.Should().HaveCount(3);
        result.IndividualRolls.Should().ContainInOrder(3, 5, 2);
        result.Subtotal.Should().Be(10); // 3 + 5 + 2
    }

    [Fact]
    public void RollGroup_ZeroDice_ReturnsEmptyResult()
    {
        // Arrange
        var group = new DiceGroup(0, 6);

        // Act
        var result = _roller.RollGroup(group);

        // Assert
        result.IndividualRolls.Should().BeEmpty();
        result.Subtotal.Should().Be(0);
    }

    [Fact]
    public void RollGroup_D20_ReturnsResultInRange()
    {
        // Arrange
        var group = new DiceGroup(1, 20);
        _mockRng.Setup(r => r.RollDie(20)).Returns(17);

        // Act
        var result = _roller.RollGroup(group);

        // Assert
        result.IndividualRolls[0].Should().Be(17);
        result.Subtotal.Should().Be(17);
    }

    #endregion

    #region Roll Expression Tests (US1)

    [Fact]
    public void Roll_SimpleExpression_ReturnsCorrectResult()
    {
        // Arrange
        var expression = new DiceExpression("2d6", [new DiceGroup(2, 6)]);
        var sequence = new Queue<int>([4, 5]);
        _mockRng.Setup(r => r.RollDie(6)).Returns(() => sequence.Dequeue());

        // Act
        var result = _roller.Roll(expression);

        // Assert
        result.Should().NotBeNull();
        result.Expression.Should().Be(expression);
        result.Mode.Should().Be(RollMode.Normal);
        result.GroupResults.Should().HaveCount(1);
        result.GroupResults[0].IndividualRolls.Should().ContainInOrder(4, 5);
        result.GroupResults[0].Subtotal.Should().Be(9);
        result.Total.Should().Be(9);
        result.Modifier.Should().Be(0);
        result.SelectedRoll.Should().BeNull();
        result.AlternateTotal.Should().BeNull();
    }

    [Fact]
    public void Roll_WithRollModeNormal_AppliesNormalMode()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(15);

        // Act
        var result = _roller.Roll(expression, RollMode.Normal);

        // Assert
        result.Mode.Should().Be(RollMode.Normal);
        result.Total.Should().Be(15);
    }

    [Fact]
    public void Roll_NullExpression_ThrowsArgumentNullException()
    {
        // Act
        var act = () => _roller.Roll(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    #endregion

    #region Value Ranges (US1)

    [Fact]
    public void RollGroup_2d6_SumIsInRange()
    {
        // Arrange
        var group = new DiceGroup(2, 6);
        _mockRng.Setup(r => r.RollDie(6)).Returns(1); // Minimum

        // Act
        var result = _roller.RollGroup(group);

        // Assert - Minimum possible is 2 (1+1)
        result.Subtotal.Should().Be(2);
    }

    [Fact]
    public void RollGroup_2d6_MaxSum()
    {
        // Arrange
        var group = new DiceGroup(2, 6);
        _mockRng.Setup(r => r.RollDie(6)).Returns(6); // Maximum

        // Act
        var result = _roller.RollGroup(group);

        // Assert - Maximum possible is 12 (6+6)
        result.Subtotal.Should().Be(12);
    }

    #endregion

    #region RNG Calls (US1)

    [Fact]
    public void RollGroup_CallsRngCorrectNumberOfTimes()
    {
        // Arrange
        var group = new DiceGroup(5, 10);
        _mockRng.Setup(r => r.RollDie(10)).Returns(5);

        // Act
        _roller.RollGroup(group);

        // Assert
        _mockRng.Verify(r => r.RollDie(10), Times.Exactly(5));
    }

    [Fact]
    public void RollGroup_ZeroDice_DoesNotCallRng()
    {
        // Arrange
        var group = new DiceGroup(0, 6);

        // Act
        _roller.RollGroup(group);

        // Assert
        _mockRng.Verify(r => r.RollDie(It.IsAny<int>()), Times.Never);
    }

    #endregion

    #region Modifiers (US2)

    [Fact]
    public void Roll_WithPositiveModifier_AddsModifierToTotal()
    {
        // Arrange
        var expression = new DiceExpression("1d20+5", [new DiceGroup(1, 20)], 5);
        _mockRng.Setup(r => r.RollDie(20)).Returns(10);

        // Act
        var result = _roller.Roll(expression);

        // Assert
        result.Total.Should().Be(15); // 10 + 5
        result.Modifier.Should().Be(5);
    }

    [Fact]
    public void Roll_WithNegativeModifier_SubtractsFromTotal()
    {
        // Arrange
        var expression = new DiceExpression("2d6-2", [new DiceGroup(2, 6)], -2);
        _mockRng.Setup(r => r.RollDie(6)).Returns(3);

        // Act
        var result = _roller.Roll(expression);

        // Assert
        result.Total.Should().Be(4); // (3 + 3) - 2 = 4
        result.Modifier.Should().Be(-2);
    }

    [Fact]
    public void Roll_NegativeModifierCausingNegativeTotal_ReturnsZero()
    {
        // Arrange - Roll 1 with modifier -10 should floor at 0
        var expression = new DiceExpression("1d6-10", [new DiceGroup(1, 6)], -10);
        _mockRng.Setup(r => r.RollDie(6)).Returns(1);

        // Act
        var result = _roller.Roll(expression);

        // Assert - Total should be 0, not negative
        result.Total.Should().Be(0); // Max(0, 1 - 10) = 0
    }

    [Fact]
    public void Roll_NegativeModifierResultingInExactlyZero_ReturnsZero()
    {
        // Arrange
        var expression = new DiceExpression("1d6-3", [new DiceGroup(1, 6)], -3);
        _mockRng.Setup(r => r.RollDie(6)).Returns(3);

        // Act
        var result = _roller.Roll(expression);

        // Assert
        result.Total.Should().Be(0); // 3 - 3 = 0
    }

    [Fact]
    public void Roll_LargePositiveModifier_AddsCorrectly()
    {
        // Arrange
        var expression = new DiceExpression("1d20+100", [new DiceGroup(1, 20)], 100);
        _mockRng.Setup(r => r.RollDie(20)).Returns(20);

        // Act
        var result = _roller.Roll(expression);

        // Assert
        result.Total.Should().Be(120); // 20 + 100
    }

    #endregion

    #region Multiple Dice Groups (US3)

    [Fact]
    public void Roll_MultipleDiceGroups_AggregatesResults()
    {
        // Arrange
        var groups = new List<DiceGroup> { new(2, 6), new(1, 4) };
        var expression = new DiceExpression("2d6+1d4", groups);
        
        var sequence = new Queue<int>([3, 5, 2]); // 2d6 = 3,5 ; 1d4 = 2
        _mockRng.Setup(r => r.RollDie(It.IsAny<int>())).Returns(() => sequence.Dequeue());

        // Act
        var result = _roller.Roll(expression);

        // Assert
        result.GroupResults.Should().HaveCount(2);
        result.GroupResults[0].Subtotal.Should().Be(8); // 3 + 5
        result.GroupResults[1].Subtotal.Should().Be(2);
        result.Total.Should().Be(10); // 8 + 2
    }

    [Fact]
    public void Roll_MultipleDiceGroupsWithModifier_AggregatesCorrectly()
    {
        // Arrange
        var groups = new List<DiceGroup> { new(2, 6), new(1, 4) };
        var expression = new DiceExpression("2d6+1d4+3", groups, 3);
        
        var sequence = new Queue<int>([3, 5, 2]);
        _mockRng.Setup(r => r.RollDie(It.IsAny<int>())).Returns(() => sequence.Dequeue());

        // Act
        var result = _roller.Roll(expression);

        // Assert
        result.Total.Should().Be(13); // (3+5) + 2 + 3
        result.Modifier.Should().Be(3);
    }

    #endregion

    #region Advantage Mode (US4)

    [Fact]
    public void Roll_WithAdvantage_RollsTwice()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        // Set up two different rolls - first higher than second
        var rolls = new Queue<int>([18, 7]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Advantage);

        // Assert - RNG should be called twice (once for each roll)
        _mockRng.Verify(r => r.RollDie(20), Times.Exactly(2));
    }

    [Fact]
    public void Roll_WithAdvantage_SelectsHigherRoll()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        // First roll is 18, second is 7 - should select 18
        var rolls = new Queue<int>([18, 7]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Advantage);

        // Assert
        result.Mode.Should().Be(RollMode.Advantage);
        result.Total.Should().Be(18); // Higher roll selected
        result.SelectedRoll.Should().Be(1); // First roll was selected
        result.AlternateTotal.Should().Be(7); // Second roll was alternate
    }

    [Fact]
    public void Roll_WithAdvantage_SelectsSecondIfHigher()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        // First roll is 5, second is 17 - should select 17 (second)
        var rolls = new Queue<int>([5, 17]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Advantage);

        // Assert
        result.Total.Should().Be(17);
        result.SelectedRoll.Should().Be(2); // Second roll was selected
        result.AlternateTotal.Should().Be(5);
    }

    [Fact]
    public void Roll_WithAdvantageAndModifier_AppliesModifierToSelectedRoll()
    {
        // Arrange
        var expression = new DiceExpression("1d20+5", [new DiceGroup(1, 20)], 5);
        
        var rolls = new Queue<int>([15, 8]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Advantage);

        // Assert
        result.Total.Should().Be(20); // 15 + 5 (higher roll + modifier)
        result.AlternateTotal.Should().Be(13); // 8 + 5 (lower roll + modifier)
    }

    #endregion

    #region Disadvantage Mode (US4)

    [Fact]
    public void Roll_WithDisadvantage_RollsTwice()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        var rolls = new Queue<int>([18, 7]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Disadvantage);

        // Assert
        _mockRng.Verify(r => r.RollDie(20), Times.Exactly(2));
    }

    [Fact]
    public void Roll_WithDisadvantage_SelectsLowerRoll()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        // First roll is 18, second is 7 - should select 7
        var rolls = new Queue<int>([18, 7]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Disadvantage);

        // Assert
        result.Mode.Should().Be(RollMode.Disadvantage);
        result.Total.Should().Be(7); // Lower roll selected
        result.SelectedRoll.Should().Be(2); // Second roll was selected (lower)
        result.AlternateTotal.Should().Be(18); // First roll was alternate
    }

    [Fact]
    public void Roll_WithDisadvantage_SelectsFirstIfLower()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        // First roll is 3, second is 17 - should select 3 (first)
        var rolls = new Queue<int>([3, 17]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Disadvantage);

        // Assert
        result.Total.Should().Be(3);
        result.SelectedRoll.Should().Be(1); // First roll was selected
        result.AlternateTotal.Should().Be(17);
    }

    [Fact]
    public void Roll_WithDisadvantageAndModifier_AppliesModifierToSelectedRoll()
    {
        // Arrange
        var expression = new DiceExpression("1d20-2", [new DiceGroup(1, 20)], -2);
        
        var rolls = new Queue<int>([15, 4]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Disadvantage);

        // Assert
        result.Total.Should().Be(2); // 4 - 2 (lower roll + modifier)
        result.AlternateTotal.Should().Be(13); // 15 - 2 (higher roll + modifier)
    }

    #endregion

    #region Equal Rolls (US4)

    [Fact]
    public void Roll_WithAdvantage_EqualRolls_SelectsFirst()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        // Both rolls are the same
        var rolls = new Queue<int>([12, 12]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Advantage);

        // Assert
        result.Total.Should().Be(12);
        result.SelectedRoll.Should().Be(1); // First roll selected on tie
        result.AlternateTotal.Should().Be(12);
    }

    [Fact]
    public void Roll_WithDisadvantage_EqualRolls_SelectsFirst()
    {
        // Arrange
        var expression = new DiceExpression("1d20", [new DiceGroup(1, 20)]);
        
        // Both rolls are the same
        var rolls = new Queue<int>([8, 8]);
        _mockRng.Setup(r => r.RollDie(20)).Returns(() => rolls.Dequeue());

        // Act
        var result = _roller.Roll(expression, RollMode.Disadvantage);

        // Assert
        result.Total.Should().Be(8);
        result.SelectedRoll.Should().Be(1); // First roll selected on tie
        result.AlternateTotal.Should().Be(8);
    }

    #endregion
}
