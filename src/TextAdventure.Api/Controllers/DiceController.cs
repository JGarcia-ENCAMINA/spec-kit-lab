using Microsoft.AspNetCore.Mvc;
using TextAdventure.Api.DTOs;
using TextAdventure.Application.Services;
using TextAdventure.Domain.Models;

namespace TextAdventure.Api.Controllers;

/// <summary>
/// API controller for dice rolling operations.
/// </summary>
[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class DiceController : ControllerBase
{
    private readonly IDiceService _diceService;
    private readonly ILogger<DiceController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceController"/> class.
    /// </summary>
    public DiceController(IDiceService diceService, ILogger<DiceController> logger)
    {
        _diceService = diceService;
        _logger = logger;
    }

    /// <summary>
    /// Rolls dice according to the specified expression and mode.
    /// </summary>
    /// <param name="request">The roll request containing the dice expression and optional mode.</param>
    /// <returns>The result of the dice roll.</returns>
    /// <response code="200">Returns the dice roll result.</response>
    /// <response code="400">If the expression is invalid.</response>
    [HttpPost("roll")]
    [ProducesResponseType(typeof(RollDiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public ActionResult<RollDiceResponse> Roll([FromBody] RollDiceRequest request)
    {
        _logger.LogInformation("Rolling dice: {Expression} with mode {Mode}",
            request.Expression, request.Mode);

        var mode = MapRollMode(request.Mode);
        var result = _diceService.RollDice(request.Expression, mode);

        var response = MapToResponse(result, request.Mode);

        _logger.LogInformation("Roll result: {Total}", response.Total);

        return Ok(response);
    }

    /// <summary>
    /// Validates a dice expression without rolling.
    /// </summary>
    /// <param name="request">The validation request containing the dice expression.</param>
    /// <returns>The validation result.</returns>
    /// <response code="200">Returns the validation result.</response>
    [HttpPost("validate")]
    [ProducesResponseType(typeof(ValidateExpressionResponse), StatusCodes.Status200OK)]
    public ActionResult<ValidateExpressionResponse> Validate([FromBody] ValidateExpressionRequest request)
    {
        _logger.LogInformation("Validating expression: {Expression}", request.Expression);

        var result = _diceService.ValidateExpression(request.Expression);

        // Calculate min/max possible values
        int? minPossible = null;
        int? maxPossible = null;

        if (result.Expression is not null)
        {
            var expr = result.Expression;
            // Min: all dice roll 1, max: all dice roll their max value
            var minRoll = expr.DiceGroups.Sum(g => g.Count * 1); // Count * 1 per die
            var maxRoll = expr.DiceGroups.Sum(g => g.Count * g.Sides); // Count * Sides per die

            minPossible = Math.Max(0, minRoll + expr.Modifier);
            maxPossible = Math.Max(0, maxRoll + expr.Modifier);
        }

        var response = new ValidateExpressionResponse
        {
            Expression = request.Expression,
            IsValid = result.IsValid,
            ErrorMessage = result.ErrorMessage,
            DiceGroups = result.Expression?.DiceGroups.Select(g => new DiceGroupDto
            {
                Count = g.Count,
                Sides = g.Sides
            }).ToList(),
            Modifier = result.Expression?.Modifier,
            TotalDice = result.Expression?.TotalDiceCount,
            MinPossible = minPossible,
            MaxPossible = maxPossible
        };

        return Ok(response);
    }

    private static RollMode MapRollMode(RollModeDto mode) => mode switch
    {
        RollModeDto.Normal => RollMode.Normal,
        RollModeDto.Advantage => RollMode.Advantage,
        RollModeDto.Disadvantage => RollMode.Disadvantage,
        _ => RollMode.Normal
    };

    private static RollDiceResponse MapToResponse(RollResult result, RollModeDto requestedMode) => new()
    {
        Expression = result.Expression.RawExpression,
        Mode = requestedMode,
        Groups = result.GroupResults.Select(gr => new DiceGroupResultDto
        {
            Count = gr.Group.Count,
            Sides = gr.Group.Sides,
            Rolls = gr.IndividualRolls.ToList(),
            Subtotal = gr.Subtotal
        }).ToList(),
        Modifier = result.Modifier,
        Total = result.Total,
        SelectedRoll = result.SelectedRoll,
        AlternateTotal = result.AlternateTotal
    };
}
