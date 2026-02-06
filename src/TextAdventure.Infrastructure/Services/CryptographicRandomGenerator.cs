using System.Security.Cryptography;
using TextAdventure.Domain.Interfaces;

namespace TextAdventure.Infrastructure.Services;

/// <summary>
/// Cryptographically secure random number generator using System.Security.Cryptography.
/// </summary>
public sealed class CryptographicRandomGenerator : IRandomGenerator
{
    /// <summary>
    /// Generates a random integer in the specified range using cryptographically secure RNG.
    /// </summary>
    /// <param name="minValue">The inclusive lower bound of the random number.</param>
    /// <param name="maxValue">The exclusive upper bound of the random number.</param>
    /// <returns>A random integer in the range [minValue, maxValue).</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when minValue is greater than or equal to maxValue.
    /// </exception>
    public int Next(int minValue, int maxValue)
    {
        if (minValue >= maxValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(minValue),
                $"minValue ({minValue}) must be less than maxValue ({maxValue}).");
        }

        return RandomNumberGenerator.GetInt32(minValue, maxValue);
    }

    /// <summary>
    /// Rolls a single die with the specified number of sides.
    /// Uses cryptographically secure random number generation.
    /// </summary>
    /// <param name="sides">The number of sides on the die (1 to 1000).</param>
    /// <returns>A random value in the range [1, sides].</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when sides is less than 1.
    /// </exception>
    public int RollDie(int sides)
    {
        if (sides < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sides),
                sides,
                "Sides must be at least 1.");
        }

        // RandomNumberGenerator.GetInt32 uses exclusive upper bound,
        // so we add 1 to include the maximum value
        return RandomNumberGenerator.GetInt32(1, sides + 1);
    }
}
