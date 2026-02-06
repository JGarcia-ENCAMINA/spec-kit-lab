using System.Net;
using System.Text.Json;
using TextAdventure.Api.DTOs;
using TextAdventure.Domain.Exceptions;

namespace TextAdventure.Api.Middleware;

/// <summary>
/// Global exception handling middleware that converts exceptions to standardized error responses.
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            DiceExpressionParseException parseEx => (
                HttpStatusCode.BadRequest,
                ErrorResponse.ParseError(parseEx.Message, parseEx.Expression)
            ),

            DiceValidationException validationEx => (
                HttpStatusCode.BadRequest,
                ErrorResponse.ValidationError(validationEx.Message, validationEx.FieldName)
            ),

            ArgumentException argEx => (
                HttpStatusCode.BadRequest,
                ErrorResponse.ValidationError(argEx.Message, argEx.ParamName)
            ),

            _ => (
                HttpStatusCode.InternalServerError,
                ErrorResponse.InternalError()
            )
        };

        // Log the exception
        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "An unhandled exception occurred");
        }
        else
        {
            _logger.LogWarning(exception, "A handled exception occurred: {Message}", exception.Message);
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var json = JsonSerializer.Serialize(response, JsonOptions);
        await context.Response.WriteAsync(json);
    }
}

/// <summary>
/// Extension methods for registering the exception handling middleware.
/// </summary>
public static class ExceptionHandlingMiddlewareExtensions
{
    public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder app)
    {
        return app.UseMiddleware<ExceptionHandlingMiddleware>();
    }
}
