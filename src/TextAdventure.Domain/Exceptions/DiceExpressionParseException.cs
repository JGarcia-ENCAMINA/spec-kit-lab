namespace TextAdventure.Domain.Exceptions;

/// <summary>
/// Exception thrown when a dice expression cannot be parsed.
/// </summary>
public class DiceExpressionParseException : Exception
{
    /// <summary>
    /// Gets the expression that failed to parse.
    /// </summary>
    public string Expression { get; }

    /// <summary>
    /// Gets the position in the expression where parsing failed, if known.
    /// </summary>
    public int? Position { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceExpressionParseException"/> class.
    /// </summary>
    /// <param name="expression">The expression that failed to parse.</param>
    /// <param name="message">The error message.</param>
    public DiceExpressionParseException(string expression, string message)
        : base(message)
    {
        Expression = expression;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceExpressionParseException"/> class.
    /// </summary>
    /// <param name="expression">The expression that failed to parse.</param>
    /// <param name="message">The error message.</param>
    /// <param name="position">The position in the expression where parsing failed.</param>
    public DiceExpressionParseException(string expression, string message, int position)
        : base(message)
    {
        Expression = expression;
        Position = position;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceExpressionParseException"/> class.
    /// </summary>
    /// <param name="expression">The expression that failed to parse.</param>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public DiceExpressionParseException(string expression, string message, Exception innerException)
        : base(message, innerException)
    {
        Expression = expression;
    }
}
