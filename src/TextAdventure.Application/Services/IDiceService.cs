using TextAdventure.Domain.Models;

namespace TextAdventure.Application.Services;

/// <summary>
/// Application service interface for dice operations.
/// Orchestrates parsing, validation, and rolling operations.
/// </summary>
public interface IDiceService
{
    /// <summary>
    /// Parses a dice expression, validates it, and rolls the dice.
    /// </summary>
    /// <param name="expression">The dice expression to roll (e.g., "2d6+1d4+3").</param>
    /// <param name="mode">The roll mode (Normal, Advantage, or Disadvantage).</param>
    /// <returns>The result of the roll.</returns>
    /// <exception cref="Domain.Exceptions.DiceExpressionParseException">Thrown when the expression cannot be parsed.</exception>
    RollResult RollDice(string expression, RollMode mode = RollMode.Normal);

    /// <summary>
    /// Validates a dice expression without rolling.
    /// </summary>
    /// <param name="expression">The dice expression to validate.</param>
    /// <returns>A validation result containing success status and details.</returns>
    ValidationResult ValidateExpression(string expression);
}

/// <summary>
/// Result of validating a dice expression.
/// </summary>
public record ValidationResult
{
    /// <summary>
    /// Gets whether the expression is valid.
    /// </summary>
    public bool IsValid { get; init; }

    /// <summary>
    /// Gets the error message if validation failed.
    /// </summary>
    public string? ErrorMessage { get; init; }

    /// <summary>
    /// Gets the parsed expression if validation succeeded.
    /// </summary>
    public DiceExpression? Expression { get; init; }

    /// <summary>
    /// Creates a successful validation result.
    /// </summary>
    public static ValidationResult Success(DiceExpression expression) =>
        new() { IsValid = true, Expression = expression };

    /// <summary>
    /// Creates a failed validation result.
    /// </summary>
    public static ValidationResult Failure(string errorMessage) =>
        new() { IsValid = false, ErrorMessage = errorMessage };
}
