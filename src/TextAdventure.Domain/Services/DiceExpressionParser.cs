using System.Text.RegularExpressions;
using TextAdventure.Domain.Exceptions;
using TextAdventure.Domain.Interfaces;
using TextAdventure.Domain.Models;

namespace TextAdventure.Domain.Services;

/// <summary>
/// Parses dice expression strings into structured representations.
/// Supports standard dice notation: NdS, dS (shorthand for 1dS), and modifiers (+/-M).
/// </summary>
public sealed partial class DiceExpressionParser : IDiceExpressionParser
{
    // Regex pattern for dice expressions:
    // - [+]? - Optional leading plus sign (to handle 2d6+1d4)
    // - (?<count>\d*) - Optional count (defaults to 1)
    // - d(?<sides>\d+) - Required 'd' followed by sides
    // - |(?<modifier>[+-]\d+)(?!d) - OR a modifier (+/- followed by digits, NOT followed by 'd')
    [GeneratedRegex(@"[+]?(?<count>\d*)d(?<sides>\d+)|(?<modifier>[+-]\d+)(?!d)", RegexOptions.IgnoreCase)]
    private static partial Regex DicePatternRegex();

    /// <inheritdoc />
    public DiceExpression Parse(string expression)
    {
        ArgumentNullException.ThrowIfNull(expression);

        var trimmed = expression.Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new DiceExpressionParseException(expression, "Expression cannot be empty.");
        }

        if (trimmed.Length > DiceExpression.MaxExpressionLength)
        {
            throw new DiceExpressionParseException(
                expression,
                $"Expression exceeds maximum length of {DiceExpression.MaxExpressionLength} characters.");
        }

        var matches = DicePatternRegex().Matches(trimmed);

        if (matches.Count == 0)
        {
            throw new DiceExpressionParseException(expression, "No valid dice patterns found in expression.");
        }

        var diceGroups = new List<DiceGroup>();
        var totalModifier = 0;
        var matchedLength = 0;

        foreach (Match match in matches)
        {
            matchedLength += match.Length;

            if (match.Groups["modifier"].Success)
            {
                // This is a modifier (+N or -N)
                totalModifier += int.Parse(match.Groups["modifier"].Value);
            }
            else if (match.Groups["sides"].Success)
            {
                // This is a dice group (NdS or dS)
                var countStr = match.Groups["count"].Value;
                var sidesStr = match.Groups["sides"].Value;

                var count = string.IsNullOrEmpty(countStr) ? 1 : int.Parse(countStr);
                var sides = int.Parse(sidesStr);

                // Validate constraints
                if (count > DiceGroup.MaxCount)
                {
                    throw new DiceExpressionParseException(
                        expression,
                        $"Dice count {count} exceeds maximum of {DiceGroup.MaxCount}.");
                }

                if (sides < 1)
                {
                    throw new DiceExpressionParseException(
                        expression,
                        "Dice must have at least 1 side.");
                }

                if (sides > DiceGroup.MaxSides)
                {
                    throw new DiceExpressionParseException(
                        expression,
                        $"Dice sides {sides} exceeds maximum of {DiceGroup.MaxSides}.");
                }

                diceGroups.Add(new DiceGroup(count, sides));
            }
        }

        // Validate that we matched the entire expression (ignoring whitespace and plus signs between groups)
        var nonMatchContent = DicePatternRegex().Replace(trimmed, "").Replace("+", "").Replace(" ", "");
        if (nonMatchContent.Length > 0)
        {
            throw new DiceExpressionParseException(
                expression,
                $"Unexpected characters in expression: '{nonMatchContent}'");
        }

        // Validate total dice count
        var totalDice = diceGroups.Sum(g => g.Count);
        if (totalDice > DiceExpression.MaxTotalDice)
        {
            throw new DiceExpressionParseException(
                expression,
                $"Total dice count {totalDice} exceeds maximum of {DiceExpression.MaxTotalDice}.");
        }

        // Must have at least one dice group or a modifier
        if (diceGroups.Count == 0 && totalModifier == 0)
        {
            throw new DiceExpressionParseException(
                expression,
                "Expression must contain at least one dice group or modifier.");
        }

        return new DiceExpression(expression, diceGroups, totalModifier);
    }

    /// <inheritdoc />
    public bool IsValid(string expression)
    {
        return TryValidate(expression, out _);
    }

    /// <inheritdoc />
    public bool TryValidate(string expression, out string? errorMessage)
    {
        try
        {
            Parse(expression);
            errorMessage = null;
            return true;
        }
        catch (ArgumentNullException)
        {
            errorMessage = "Expression cannot be null.";
            return false;
        }
        catch (DiceExpressionParseException ex)
        {
            errorMessage = ex.Message;
            return false;
        }
    }
}
