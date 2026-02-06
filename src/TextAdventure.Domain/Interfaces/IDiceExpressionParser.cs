using TextAdventure.Domain.Models;

namespace TextAdventure.Domain.Interfaces;

/// <summary>
/// Interface for parsing dice expression strings into structured representations.
/// </summary>
public interface IDiceExpressionParser
{
    /// <summary>
    /// Parses a dice expression string into a structured representation.
    /// </summary>
    /// <param name="expression">The dice expression to parse (e.g., "2d6+1d4+3").</param>
    /// <returns>The parsed dice expression.</returns>
    /// <exception cref="Exceptions.DiceExpressionParseException">Thrown when the expression cannot be parsed.</exception>
    DiceExpression Parse(string expression);

    /// <summary>
    /// Validates whether a dice expression string is valid without fully parsing it.
    /// </summary>
    /// <param name="expression">The dice expression to validate.</param>
    /// <returns>true if the expression is valid; otherwise, false.</returns>
    bool IsValid(string expression);

    /// <summary>
    /// Validates a dice expression and returns detailed information.
    /// </summary>
    /// <param name="expression">The dice expression to validate.</param>
    /// <param name="errorMessage">The error message if validation fails; otherwise, null.</param>
    /// <returns>true if the expression is valid; otherwise, false.</returns>
    bool TryValidate(string expression, out string? errorMessage);
}
