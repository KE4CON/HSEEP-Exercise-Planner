namespace ExercisePlanner.Domain;

/// <summary>
/// The level of government (or sector) an organization belongs to. HSEEP documents group the
/// participant list this way.
/// </summary>
public enum OrganizationLevel
{
    /// <summary>Not stated — grouped last, under the exercise's own heading.</summary>
    Unspecified,

    Federal,
    State,
    Tribal,
    Territorial,

    /// <summary>County, city, village, township — grouped by <see cref="ParticipatingOrganization.Jurisdiction"/>.</summary>
    Local,

    NonGovernmental,
    PrivateSector
}

/// <summary>An organization taking part in the exercise, and how far it plays.</summary>
public sealed record ParticipatingOrganization
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Name { get; init; }

    public string? Acronym { get; init; }

    /// <summary>
    /// Which level of government or sector this organization sits at, for grouping the participant
    /// appendix.
    /// </summary>
    public OrganizationLevel Level { get; init; } = OrganizationLevel.Unspecified;

    /// <summary>
    /// The named jurisdiction for a <see cref="OrganizationLevel.Local"/> organization — e.g.
    /// "McHenry County". This is what fills FEMA's "[Jurisdiction A]" / "[Jurisdiction B]" headings.
    /// </summary>
    public string? Jurisdiction { get; init; }

    /// <summary>
    /// What this organization will and will not do during the exercise — the substance of the
    /// Extent of Play Agreement.
    /// </summary>
    public string? ExtentOfPlay { get; init; }

    public string? PointOfContact { get; init; }

    public string? ContactEmail { get; init; }

    public string? ContactPhone { get; init; }
}
