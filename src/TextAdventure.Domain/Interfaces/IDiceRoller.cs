using TextAdventure.Domain.Models;

namespace TextAdventure.Domain.Interfaces;

/// <summary>
/// Interface for executing dice rolls.
/// </summary>
public interface IDiceRoller
{
    /// <summary>
    /// Rolls dice according to the specified expression and mode.
    /// </summary>
    /// <param name="expression">The parsed dice expression.</param>
    /// <param name="mode">The roll mode (Normal, Advantage, or Disadvantage).</param>
    /// <returns>The result of the roll.</returns>
    RollResult Roll(DiceExpression expression, RollMode mode = RollMode.Normal);

    /// <summary>
    /// Rolls a single dice group.
    /// </summary>
    /// <param name="group">The dice group to roll.</param>
    /// <returns>The result of rolling the dice group.</returns>
    DiceGroupResult RollGroup(DiceGroup group);
}
