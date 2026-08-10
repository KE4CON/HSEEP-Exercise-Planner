namespace ExercisePlanner.Domain;

/// <summary>An organization taking part in the exercise, and how far it plays.</summary>
public sealed record ParticipatingOrganization
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Name { get; init; }

    public string? Acronym { get; init; }

    /// <summary>
    /// What this organization will and will not do during the exercise — the substance of the
    /// Extent of Play Agreement.
    /// </summary>
    public string? ExtentOfPlay { get; init; }

    public string? PointOfContact { get; init; }

    public string? ContactEmail { get; init; }

    public string? ContactPhone { get; init; }
}
