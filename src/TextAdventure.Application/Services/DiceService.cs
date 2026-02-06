using TextAdventure.Domain.Interfaces;
using TextAdventure.Domain.Models;

namespace TextAdventure.Application.Services;

/// <summary>
/// Application service that orchestrates dice parsing, validation, and rolling operations.
/// </summary>
public sealed class DiceService : IDiceService
{
    private readonly IDiceExpressionParser _parser;
    private readonly IDiceRoller _roller;

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceService"/> class.
    /// </summary>
    /// <param name="parser">The dice expression parser.</param>
    /// <param name="roller">The dice roller.</param>
    public DiceService(IDiceExpressionParser parser, IDiceRoller roller)
    {
        ArgumentNullException.ThrowIfNull(parser);
        ArgumentNullException.ThrowIfNull(roller);

        _parser = parser;
        _roller = roller;
    }

    /// <inheritdoc />
    public RollResult RollDice(string expression, RollMode mode = RollMode.Normal)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var parsedExpression = _parser.Parse(expression);
        return _roller.Roll(parsedExpression, mode);
    }

    /// <inheritdoc />
    public ValidationResult ValidateExpression(string expression)
    {
        if (expression is null)
        {
            return ValidationResult.Failure("Expression cannot be null.");
        }

        if (_parser.TryValidate(expression, out var errorMessage))
        {
            var parsed = _parser.Parse(expression);
            return ValidationResult.Success(parsed);
        }

        return ValidationResult.Failure(errorMessage ?? "Invalid expression.");
    }
}
