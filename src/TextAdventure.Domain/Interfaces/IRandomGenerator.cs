namespace TextAdventure.Domain.Interfaces;

/// <summary>
/// Interface for generating random numbers.
/// Implementations should use cryptographically secure random number generation.
/// </summary>
public interface IRandomGenerator
{
    /// <summary>
    /// Generates a random integer in the specified range.
    /// </summary>
    /// <param name="minValue">The inclusive lower bound of the random number.</param>
    /// <param name="maxValue">The exclusive upper bound of the random number.</param>
    /// <returns>A random integer in the range [minValue, maxValue).</returns>
    int Next(int minValue, int maxValue);

    /// <summary>
    /// Rolls a single die with the specified number of sides.
    /// </summary>
    /// <param name="sides">The number of sides on the die (1 to 1000).</param>
    /// <returns>A random value in the range [1, sides].</returns>
    int RollDie(int sides);
}
