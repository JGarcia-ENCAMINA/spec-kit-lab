namespace TextAdventure.Domain.Models;

/// <summary>
/// Represents a single dice component in an expression (e.g., "2d6").
/// Value object - immutable with validation on construction.
/// </summary>
public sealed class DiceGroup : IEquatable<DiceGroup>
{
    /// <summary>
    /// Maximum allowed number of dice in a single group.
    /// </summary>
    public const int MaxCount = 100;

    /// <summary>
    /// Maximum allowed number of sides per die.
    /// </summary>
    public const int MaxSides = 1000;

    /// <summary>
    /// Gets the number of dice to roll.
    /// </summary>
    public int Count { get; }

    /// <summary>
    /// Gets the number of sides per die.
    /// </summary>
    public int Sides { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceGroup"/> class.
    /// </summary>
    /// <param name="count">Number of dice to roll (0-100).</param>
    /// <param name="sides">Number of sides per die (1-1000).</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when count is negative or greater than 100,
    /// or when sides is less than 1 or greater than 1000.
    /// </exception>
    public DiceGroup(int count, int sides)
    {
        if (count < 0 || count > MaxCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                count,
                $"Count must be between 0 and {MaxCount}.");
        }

        if (sides < 1 || sides > MaxSides)
        {
            throw new ArgumentOutOfRangeException(
                nameof(sides),
                sides,
                $"Sides must be between 1 and {MaxSides}.");
        }

        Count = count;
        Sides = sides;
    }

    /// <summary>
    /// Returns the string representation of the dice group (e.g., "2d6").
    /// </summary>
    public override string ToString() => $"{Count}d{Sides}";

    public bool Equals(DiceGroup? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Count == other.Count && Sides == other.Sides;
    }

    public override bool Equals(object? obj) => Equals(obj as DiceGroup);

    public override int GetHashCode() => HashCode.Combine(Count, Sides);

    public static bool operator ==(DiceGroup? left, DiceGroup? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(DiceGroup? left, DiceGroup? right) =>
        !(left == right);
}
