using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace TextAdventure.Api.DTOs;

/// <summary>
/// Request DTO for rolling dice.
/// </summary>
public sealed record RollDiceRequest
{
    /// <summary>
    /// The dice expression to roll (e.g., "2d6+1d4+3").
    /// </summary>
    /// <example>2d6+5</example>
    [Required(ErrorMessage = "Expression is required.")]
    [StringLength(200, ErrorMessage = "Expression must not exceed 200 characters.")]
    public required string Expression { get; init; }

    /// <summary>
    /// The roll mode: normal, advantage, or disadvantage.
    /// </summary>
    /// <example>normal</example>
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public RollModeDto Mode { get; init; } = RollModeDto.Normal;
}

/// <summary>
/// Roll mode options for the API.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum RollModeDto
{
    /// <summary>Standard roll, single execution.</summary>
    Normal = 0,

    /// <summary>Roll twice, use higher result.</summary>
    Advantage = 1,

    /// <summary>Roll twice, use lower result.</summary>
    Disadvantage = 2
}
