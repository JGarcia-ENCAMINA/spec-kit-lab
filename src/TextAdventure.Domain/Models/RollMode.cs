namespace TextAdventure.Domain.Models;

/// <summary>
/// Represents the rolling mode for advantage/disadvantage mechanics.
/// </summary>
public enum RollMode
{
    /// <summary>
    /// Standard roll, single execution.
    /// </summary>
    Normal = 0,

    /// <summary>
    /// Roll twice, use higher result.
    /// </summary>
    Advantage = 1,

    /// <summary>
    /// Roll twice, use lower result.
    /// </summary>
    Disadvantage = 2
}
