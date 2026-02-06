namespace TextAdventure.Api.DTOs;

/// <summary>
/// Response DTO for expression validation.
/// </summary>
public sealed record ValidateExpressionResponse
{
    /// <summary>
    /// The original expression that was validated.
    /// </summary>
    /// <example>2d6+5</example>
    public required string Expression { get; init; }

    /// <summary>
    /// Whether the expression is valid.
    /// </summary>
    /// <example>true</example>
    public required bool IsValid { get; init; }

    /// <summary>
    /// Error message if validation failed.
    /// </summary>
    /// <example>null</example>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Parsed dice groups if validation succeeded.
    /// </summary>
    public IReadOnlyList<DiceGroupDto>? DiceGroups { get; init; }

    /// <summary>
    /// Parsed modifier if validation succeeded.
    /// </summary>
    /// <example>5</example>
    public int? Modifier { get; init; }

    /// <summary>
    /// Total number of dice across all groups.
    /// </summary>
    /// <example>2</example>
    public int? TotalDice { get; init; }

    /// <summary>
    /// Minimum possible roll result (all 1s + modifier, minimum 0).
    /// </summary>
    /// <example>7</example>
    public int? MinPossible { get; init; }

    /// <summary>
    /// Maximum possible roll result (all max values + modifier).
    /// </summary>
    /// <example>17</example>
    public int? MaxPossible { get; init; }
}

/// <summary>
/// DTO representing a parsed dice group.
/// </summary>
public sealed record DiceGroupDto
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
}
