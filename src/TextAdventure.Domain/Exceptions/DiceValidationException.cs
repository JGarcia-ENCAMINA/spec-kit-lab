namespace TextAdventure.Domain.Exceptions;

/// <summary>
/// Exception thrown when dice validation fails.
/// </summary>
public class DiceValidationException : Exception
{
    /// <summary>
    /// Gets the field or parameter that failed validation.
    /// </summary>
    public string? FieldName { get; }

    /// <summary>
    /// Gets the value that failed validation.
    /// </summary>
    public object? Value { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceValidationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    public DiceValidationException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceValidationException"/> class.
    /// </summary>
    /// <param name="fieldName">The field or parameter that failed validation.</param>
    /// <param name="message">The error message.</param>
    public DiceValidationException(string fieldName, string message)
        : base(message)
    {
        FieldName = fieldName;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceValidationException"/> class.
    /// </summary>
    /// <param name="fieldName">The field or parameter that failed validation.</param>
    /// <param name="value">The value that failed validation.</param>
    /// <param name="message">The error message.</param>
    public DiceValidationException(string fieldName, object? value, string message)
        : base(message)
    {
        FieldName = fieldName;
        Value = value;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceValidationException"/> class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    public DiceValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
