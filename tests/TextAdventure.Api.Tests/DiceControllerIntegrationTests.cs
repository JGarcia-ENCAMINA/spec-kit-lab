using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using TextAdventure.Api.DTOs;

namespace TextAdventure.Api.Tests;

/// <summary>
/// Integration tests for DiceController endpoints.
/// </summary>
public class DiceControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public DiceControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    #region POST /api/v1/dice/roll Tests

    [Fact]
    public async Task Roll_SimpleExpression_ReturnsOkWithResult()
    {
        // Arrange
        var request = new RollDiceRequest { Expression = "2d6" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/roll", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<RollDiceResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.Expression.Should().Be("2d6");
        result.Groups.Should().HaveCount(1);
        result.Groups[0].Count.Should().Be(2);
        result.Groups[0].Sides.Should().Be(6);
        result.Groups[0].Rolls.Should().HaveCount(2);
        result.Groups[0].Rolls.Should().OnlyContain(r => r >= 1 && r <= 6);
        result.Total.Should().BeInRange(2, 12);
        result.Modifier.Should().Be(0);
        result.SelectedRoll.Should().BeNull();
    }

    [Fact]
    public async Task Roll_WithModifier_ReturnsCorrectTotal()
    {
        // Arrange
        var request = new RollDiceRequest { Expression = "1d20+5" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/roll", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<RollDiceResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.Modifier.Should().Be(5);
        result.Total.Should().BeInRange(6, 25); // 1-20 + 5
    }

    [Fact]
    public async Task Roll_WithAdvantage_ReturnsSelectedRoll()
    {
        // Arrange
        var request = new RollDiceRequest { Expression = "1d20", Mode = RollModeDto.Advantage };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/roll", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<RollDiceResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.Mode.Should().Be(RollModeDto.Advantage);
        result.SelectedRoll.Should().BeOneOf(1, 2);
        result.AlternateTotal.Should().NotBeNull();
    }

    [Fact]
    public async Task Roll_WithDisadvantage_ReturnsSelectedRoll()
    {
        // Arrange
        var request = new RollDiceRequest { Expression = "1d20", Mode = RollModeDto.Disadvantage };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/roll", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<RollDiceResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.Mode.Should().Be(RollModeDto.Disadvantage);
        result.SelectedRoll.Should().BeOneOf(1, 2);
        result.AlternateTotal.Should().NotBeNull();
    }

    [Fact]
    public async Task Roll_ComplexExpression_ReturnsMultipleGroups()
    {
        // Arrange
        var request = new RollDiceRequest { Expression = "2d6+1d4+3" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/roll", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<RollDiceResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.Groups.Should().HaveCount(2);
        result.Groups[0].Count.Should().Be(2);
        result.Groups[0].Sides.Should().Be(6);
        result.Groups[1].Count.Should().Be(1);
        result.Groups[1].Sides.Should().Be(4);
        result.Modifier.Should().Be(3);
        result.Total.Should().BeInRange(6, 19); // (2-12) + (1-4) + 3
    }

    [Fact]
    public async Task Roll_InvalidExpression_ReturnsBadRequest()
    {
        // Arrange
        var request = new RollDiceRequest { Expression = "invalid" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/roll", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("code");
    }

    [Fact]
    public async Task Roll_ShorthandExpression_DefaultsToOneDie()
    {
        // Arrange
        var request = new RollDiceRequest { Expression = "d20" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/roll", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<RollDiceResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.Groups[0].Count.Should().Be(1);
        result.Groups[0].Sides.Should().Be(20);
    }

    #endregion

    #region POST /api/v1/dice/validate Tests

    [Fact]
    public async Task Validate_ValidExpression_ReturnsSuccessWithDetails()
    {
        // Arrange
        var request = new ValidateExpressionRequest { Expression = "2d6+5" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/validate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ValidateExpressionResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.Expression.Should().Be("2d6+5");
        result.IsValid.Should().BeTrue();
        result.ErrorMessage.Should().BeNull();
        result.DiceGroups.Should().HaveCount(1);
        result.DiceGroups![0].Count.Should().Be(2);
        result.DiceGroups[0].Sides.Should().Be(6);
        result.Modifier.Should().Be(5);
        result.TotalDice.Should().Be(2);
        result.MinPossible.Should().Be(7); // 2 + 5
        result.MaxPossible.Should().Be(17); // 12 + 5
    }

    [Fact]
    public async Task Validate_InvalidExpression_ReturnsFailureWithError()
    {
        // Arrange
        var request = new ValidateExpressionRequest { Expression = "abc" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/validate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ValidateExpressionResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.IsValid.Should().BeFalse();
        result.ErrorMessage.Should().NotBeNullOrEmpty();
        result.DiceGroups.Should().BeNull();
    }

    [Fact]
    public async Task Validate_ComplexExpression_ReturnsAllGroups()
    {
        // Arrange
        var request = new ValidateExpressionRequest { Expression = "2d6+1d4+3" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/validate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ValidateExpressionResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.IsValid.Should().BeTrue();
        result.DiceGroups.Should().HaveCount(2);
        result.TotalDice.Should().Be(3);
        result.Modifier.Should().Be(3);
        result.MinPossible.Should().Be(6); // 2 + 1 + 3
        result.MaxPossible.Should().Be(19); // 12 + 4 + 3
    }

    [Fact]
    public async Task Validate_NegativeModifier_CorrectMinMaxCalculation()
    {
        // Arrange
        var request = new ValidateExpressionRequest { Expression = "1d6-10" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/dice/validate", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ValidateExpressionResponse>(_jsonOptions);
        result.Should().NotBeNull();
        result!.IsValid.Should().BeTrue();
        result.Modifier.Should().Be(-10);
        result.MinPossible.Should().Be(0); // Max(0, 1 - 10) = 0
        result.MaxPossible.Should().Be(0); // Max(0, 6 - 10) = 0
    }

    #endregion
}
