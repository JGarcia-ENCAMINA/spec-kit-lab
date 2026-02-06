namespace TextAdventure.Api.DTOs;

/// <summary>
/// Standard error response DTO.
/// </summary>
public sealed record ErrorResponse
{
    /// <summary>
    /// Error code identifying the type of error.
    /// </summary>
    /// <example>PARSE_ERROR</example>
    public required string Code { get; init; }

    /// <summary>
    /// Human-readable error message.
    /// </summary>
    /// <example>Invalid dice expression: unexpected character at position 5</example>
    public required string Message { get; init; }

    /// <summary>
    /// Additional details about the error.
    /// </summary>
    public IDictionary<string, object>? Details { get; init; }

    /// <summary>
    /// Creates a parse error response.
    /// </summary>
    public static ErrorResponse ParseError(string message, string? expression = null) =>
        new()
        {
            Code = "PARSE_ERROR",
            Message = message,
            Details = expression is not null
                ? new Dictionary<string, object> { ["expression"] = expression }
                : null
        };

    /// <summary>
    /// Creates a validation error response.
    /// </summary>
    public static ErrorResponse ValidationError(string message, string? fieldName = null) =>
        new()
        {
            Code = "VALIDATION_ERROR",
            Message = message,
            Details = fieldName is not null
                ? new Dictionary<string, object> { ["field"] = fieldName }
                : null
        };

    /// <summary>
    /// Creates an internal server error response.
    /// </summary>
    public static ErrorResponse InternalError(string? message = null) =>
        new()
        {
            Code = "INTERNAL_ERROR",
            Message = message ?? "An unexpected error occurred."
        };
}
