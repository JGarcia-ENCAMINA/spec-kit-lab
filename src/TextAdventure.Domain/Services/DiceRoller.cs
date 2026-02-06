using TextAdventure.Domain.Interfaces;
using TextAdventure.Domain.Models;

namespace TextAdventure.Domain.Services;

/// <summary>
/// Executes dice rolls using a cryptographically secure random number generator.
/// </summary>
public sealed class DiceRoller : IDiceRoller
{
    private readonly IRandomGenerator _randomGenerator;

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceRoller"/> class.
    /// </summary>
    /// <param name="randomGenerator">The random number generator to use for rolling dice.</param>
    public DiceRoller(IRandomGenerator randomGenerator)
    {
        ArgumentNullException.ThrowIfNull(randomGenerator);
        _randomGenerator = randomGenerator;
    }

    /// <inheritdoc />
    public RollResult Roll(DiceExpression expression, RollMode mode = RollMode.Normal)
    {
        ArgumentNullException.ThrowIfNull(expression);

        if (mode == RollMode.Normal)
        {
            return RollNormal(expression);
        }

        return RollWithAdvantageDisadvantage(expression, mode);
    }

    /// <inheritdoc />
    public DiceGroupResult RollGroup(DiceGroup group)
    {
        ArgumentNullException.ThrowIfNull(group);

        var rolls = new List<int>(group.Count);

        for (var i = 0; i < group.Count; i++)
        {
            rolls.Add(_randomGenerator.RollDie(group.Sides));
        }

        return new DiceGroupResult(group, rolls);
    }

    private RollResult RollNormal(DiceExpression expression)
    {
        var groupResults = expression.DiceGroups
            .Select(RollGroup)
            .ToList();

        return new RollResult(expression, groupResults);
    }

    private RollResult RollWithAdvantageDisadvantage(DiceExpression expression, RollMode mode)
    {
        // Roll twice
        var roll1Results = expression.DiceGroups.Select(RollGroup).ToList();
        var roll2Results = expression.DiceGroups.Select(RollGroup).ToList();

        var total1 = roll1Results.Sum(r => r.Subtotal) + expression.Modifier;
        var total2 = roll2Results.Sum(r => r.Subtotal) + expression.Modifier;

        // Apply minimum of 0
        total1 = Math.Max(0, total1);
        total2 = Math.Max(0, total2);

        // Select based on mode
        bool selectFirst = mode == RollMode.Advantage
            ? total1 >= total2
            : total1 <= total2;

        var selectedResults = selectFirst ? roll1Results : roll2Results;
        var selectedRoll = selectFirst ? 1 : 2;
        var alternateTotal = selectFirst ? total2 : total1;

        return new RollResult(
            expression,
            mode,
            selectedResults,
            selectedRoll,
            alternateTotal,
            selectFirst ? roll2Results : roll1Results);
    }
}
