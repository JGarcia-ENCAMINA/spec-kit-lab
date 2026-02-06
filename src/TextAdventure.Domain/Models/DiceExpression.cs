namespace TextAdventure.Domain.Models;

/// <summary>
/// A parsed representation of a complete dice roll request.
/// </summary>
public sealed class DiceExpression
{
    /// <summary>
    /// Maximum allowed length for an expression.
    /// </summary>
    public const int MaxExpressionLength = 200;

    /// <summary>
    /// Maximum total dice allowed across all groups.
    /// </summary>
    public const int MaxTotalDice = 100;

    /// <summary>
    /// Gets the original input string.
    /// </summary>
    public string RawExpression { get; }

    /// <summary>
    /// Gets the parsed dice components.
    /// </summary>
    public IReadOnlyList<DiceGroup> DiceGroups { get; }

    /// <summary>
    /// Gets the sum of all modifiers (+/-).
    /// </summary>
    public int Modifier { get; }

    /// <summary>
    /// Gets the total number of dice across all groups.
    /// </summary>
    public int TotalDiceCount => DiceGroups.Sum(g => g.Count);

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceExpression"/> class.
    /// </summary>
    /// <param name="rawExpression">The original input string.</param>
    /// <param name="diceGroups">The parsed dice components.</param>
    /// <param name="modifier">The sum of all modifiers.</param>
    /// <exception cref="ArgumentNullException">Thrown when rawExpression is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when expression exceeds maximum length, or when there are no dice groups and no modifier.
    /// </exception>
    public DiceExpression(string rawExpression, IEnumerable<DiceGroup> diceGroups, int modifier = 0)
    {
        ArgumentNullException.ThrowIfNull(rawExpression);

        if (rawExpression.Length > MaxExpressionLength)
        {
            throw new ArgumentException(
                $"Expression must not exceed {MaxExpressionLength} characters.",
                nameof(rawExpression));
        }

        var groups = diceGroups?.ToList() ?? [];

        if (groups.Count == 0 && modifier == 0)
        {
            throw new ArgumentException(
                "At least one dice group or a modifier must be present.",
                nameof(diceGroups));
        }

        var totalDice = groups.Sum(g => g.Count);
        if (totalDice > MaxTotalDice)
        {
            throw new ArgumentException(
                $"Total dice across all groups must not exceed {MaxTotalDice}.",
                nameof(diceGroups));
        }

        RawExpression = rawExpression;
        DiceGroups = groups.AsReadOnly();
        Modifier = modifier;
    }

    /// <summary>
    /// Returns the raw expression string.
    /// </summary>
    public override string ToString() => RawExpression;
}
