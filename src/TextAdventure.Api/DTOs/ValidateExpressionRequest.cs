using System.ComponentModel.DataAnnotations;

namespace TextAdventure.Api.DTOs;

/// <summary>
/// Request DTO for validating a dice expression.
/// </summary>
public sealed record ValidateExpressionRequest
{
    /// <summary>
    /// The dice expression to validate (e.g., "2d6+1d4+3").
    /// </summary>
    /// <example>2d6+5</example>
    [Required(ErrorMessage = "Expression is required.")]
    [StringLength(200, ErrorMessage = "Expression must not exceed 200 characters.")]
    public required string Expression { get; init; }
}
