namespace TextAdventure.Domain.Models;

/// <summary>
/// The complete outcome of a dice roll request.
/// </summary>
public sealed class RollResult
{
    /// <summary>
    /// Gets the parsed expression that was rolled.
    /// </summary>
    public DiceExpression Expression { get; }

    /// <summary>
    /// Gets the roll mode (Normal, Advantage, or Disadvantage).
    /// </summary>
    public RollMode Mode { get; }

    /// <summary>
    /// Gets the results for each dice group.
    /// </summary>
    public IReadOnlyList<DiceGroupResult> GroupResults { get; }

    /// <summary>
    /// Gets the applied modifier value.
    /// </summary>
    public int Modifier => Expression.Modifier;

    /// <summary>
    /// Gets the final calculated total (minimum 0).
    /// </summary>
    public int Total { get; }

    /// <summary>
    /// Gets which roll was selected (1 or 2) for advantage/disadvantage.
    /// Null for normal rolls.
    /// </summary>
    public int? SelectedRoll { get; }

    /// <summary>
    /// Gets the other roll's total for advantage/disadvantage.
    /// Null for normal rolls.
    /// </summary>
    public int? AlternateTotal { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="RollResult"/> class for a normal roll.
    /// </summary>
    /// <param name="expression">The parsed expression that was rolled.</param>
    /// <param name="groupResults">Results for each dice group.</param>
    public RollResult(DiceExpression expression, IEnumerable<DiceGroupResult> groupResults)
        : this(expression, RollMode.Normal, groupResults, null, null, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RollResult"/> class for advantage/disadvantage rolls.
    /// </summary>
    /// <param name="expression">The parsed expression that was rolled.</param>
    /// <param name="mode">The roll mode.</param>
    /// <param name="groupResults">Results for the selected roll.</param>
    /// <param name="selectedRoll">Which roll was selected (1 or 2).</param>
    /// <param name="alternateTotal">The other roll's total.</param>
    /// <param name="alternateGroupResults">Results for the alternate roll (for internal calculation).</param>
    public RollResult(
        DiceExpression expression,
        RollMode mode,
        IEnumerable<DiceGroupResult> groupResults,
        int? selectedRoll,
        int? alternateTotal,
        IEnumerable<DiceGroupResult>? alternateGroupResults)
    {
        ArgumentNullException.ThrowIfNull(expression);
        ArgumentNullException.ThrowIfNull(groupResults);

        var results = groupResults.ToList();

        Expression = expression;
        Mode = mode;
        GroupResults = results.AsReadOnly();

        // Calculate total: Sum of group subtotals + modifier, minimum 0
        var rawTotal = results.Sum(r => r.Subtotal) + expression.Modifier;
        Total = Math.Max(0, rawTotal);

        // Validate advantage/disadvantage fields
        if (mode != RollMode.Normal)
        {
            if (selectedRoll is null)
            {
                throw new ArgumentNullException(nameof(selectedRoll),
                    "SelectedRoll is required for advantage/disadvantage mode.");
            }
            if (selectedRoll is not (1 or 2))
            {
                throw new ArgumentOutOfRangeException(nameof(selectedRoll),
                    "SelectedRoll must be 1 or 2.");
            }
            if (alternateTotal is null)
            {
                throw new ArgumentNullException(nameof(alternateTotal),
                    "AlternateTotal is required for advantage/disadvantage mode.");
            }

            SelectedRoll = selectedRoll;
            AlternateTotal = Math.Max(0, alternateTotal.Value);
        }
        else
        {
            SelectedRoll = null;
            AlternateTotal = null;
        }
    }

    /// <summary>
    /// Returns a summary string of the roll result.
    /// </summary>
    public override string ToString()
    {
        var groupSummary = string.Join(" + ", GroupResults.Select(r => r.ToString()));
        var modifierStr = Modifier switch
        {
            > 0 => $" + {Modifier}",
            < 0 => $" - {Math.Abs(Modifier)}",
            _ => ""
        };

        return Mode == RollMode.Normal
            ? $"{Expression}: {groupSummary}{modifierStr} = {Total}"
            : $"{Expression} ({Mode}): {groupSummary}{modifierStr} = {Total} (alternate: {AlternateTotal})";
    }
}
