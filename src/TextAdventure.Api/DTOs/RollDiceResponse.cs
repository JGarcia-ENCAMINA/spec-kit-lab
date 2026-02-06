using System.Text.Json.Serialization;

namespace TextAdventure.Api.DTOs;

/// <summary>
/// Response DTO for a dice roll result.
/// </summary>
public sealed record RollDiceResponse
{
    /// <summary>
    /// The original dice expression that was rolled.
    /// </summary>
    /// <example>2d6+5</example>
    public required string Expression { get; init; }

    /// <summary>
    /// The roll mode used.
    /// </summary>
    /// <example>normal</example>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public required RollModeDto Mode { get; init; }

    /// <summary>
    /// Results for each dice group in the expression.
    /// </summary>
    public required IReadOnlyList<DiceGroupResultDto> Groups { get; init; }

    /// <summary>
    /// The modifier applied to the roll.
    /// </summary>
    /// <example>5</example>
    public required int Modifier { get; init; }

    /// <summary>
    /// The final total after all calculations.
    /// </summary>
    /// <example>14</example>
    public required int Total { get; init; }

    /// <summary>
    /// Which roll was selected (1 or 2) for advantage/disadvantage.
    /// Null for normal rolls.
    /// </summary>
    /// <example>null</example>
    public int? SelectedRoll { get; init; }

    /// <summary>
    /// The alternate total for advantage/disadvantage rolls.
    /// Null for normal rolls.
    /// </summary>
    /// <example>null</example>
    public int? AlternateTotal { get; init; }
}

/// <summary>
/// Result of rolling a single dice group.
/// </summary>
public sealed record DiceGroupResultDto
{
    /// <summary>
    /// Number of dice in the group.
    /// </summary>
    /// <example>2</example>
    public required int Count { get; init; }

    /// <summary>
    /// Number of sides per die.
    /// </summary>
    /// <example>6</example>
    public required int Sides { get; init; }

    /// <summary>
    /// Each individual die result.
    /// </summary>
    /// <example>[3, 6]</example>
    public required IReadOnlyList<int> Rolls { get; init; }

    /// <summary>
    /// Sum of this group's rolls.
    /// </summary>
    /// <example>9</example>
    public required int Subtotal { get; init; }
}
