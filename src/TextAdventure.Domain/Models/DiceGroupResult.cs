namespace TextAdventure.Domain.Models;

/// <summary>
/// The result of rolling a single dice group.
/// Value object - immutable with validation on construction.
/// </summary>
public sealed class DiceGroupResult : IEquatable<DiceGroupResult>
{
    /// <summary>
    /// Gets the dice group that was rolled.
    /// </summary>
    public DiceGroup Group { get; }

    /// <summary>
    /// Gets each die result.
    /// </summary>
    public IReadOnlyList<int> IndividualRolls { get; }

    /// <summary>
    /// Gets the sum of individual rolls.
    /// </summary>
    public int Subtotal { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DiceGroupResult"/> class.
    /// </summary>
    /// <param name="group">The dice group that was rolled.</param>
    /// <param name="individualRolls">Each die result.</param>
    /// <exception cref="ArgumentNullException">Thrown when group or individualRolls is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when roll count doesn't match group count, or when roll values are out of range.
    /// </exception>
    public DiceGroupResult(DiceGroup group, IEnumerable<int> individualRolls)
    {
        ArgumentNullException.ThrowIfNull(group);
        ArgumentNullException.ThrowIfNull(individualRolls);

        var rolls = individualRolls.ToList();

        if (rolls.Count != group.Count)
        {
            throw new ArgumentException(
                $"Roll count ({rolls.Count}) must match group count ({group.Count}).",
                nameof(individualRolls));
        }

        foreach (var roll in rolls)
        {
            if (roll < 1 || roll > group.Sides)
            {
                throw new ArgumentException(
                    $"Roll value {roll} is out of range [1, {group.Sides}].",
                    nameof(individualRolls));
            }
        }

        Group = group;
        IndividualRolls = rolls.AsReadOnly();
        Subtotal = rolls.Sum();
    }

    /// <summary>
    /// Returns the string representation (e.g., "2d6[3, 5] = 8").
    /// </summary>
    public override string ToString()
    {
        var rolls = string.Join(", ", IndividualRolls);
        return $"{Group}[{rolls}] = {Subtotal}";
    }

    public bool Equals(DiceGroupResult? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Group.Equals(other.Group) && IndividualRolls.SequenceEqual(other.IndividualRolls);
    }

    public override bool Equals(object? obj) => Equals(obj as DiceGroupResult);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Group);
        foreach (var roll in IndividualRolls)
        {
            hash.Add(roll);
        }
        return hash.ToHashCode();
    }

    public static bool operator ==(DiceGroupResult? left, DiceGroupResult? right) =>
        left is null ? right is null : left.Equals(right);

    public static bool operator !=(DiceGroupResult? left, DiceGroupResult? right) =>
        !(left == right);
}
