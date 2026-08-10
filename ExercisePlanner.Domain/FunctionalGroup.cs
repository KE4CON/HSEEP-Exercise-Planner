namespace ExercisePlanner.Domain;

/// <summary>
/// A discussion grouping the players are split into — "Law Enforcement", "Fire/EMS", "Public
/// Health", "Emergency Management".
/// </summary>
/// <remarks>
/// Entered once and reused everywhere: the SitMan lists the groups, then heads each module's
/// question block with them, so a single group name lands in a dozen places in one document.
/// </remarks>
public sealed record FunctionalGroup
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Name { get; init; }

    /// <summary>Optional note on who sits in this group.</summary>
    public string? Description { get; init; }
}
