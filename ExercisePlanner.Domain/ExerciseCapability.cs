namespace ExercisePlanner.Domain;

/// <summary>
/// A core capability as exercised by <em>this</em> exercise: the capability id plus the targets and
/// critical tasks authored for it. Nothing from the capability catalog is copied here.
/// </summary>
public sealed record ExerciseCapability
{
    /// <summary>Which catalog capability this is. See <see cref="CoreCapabilityIds"/>.</summary>
    public required string CoreCapabilityId { get; init; }

    public EquatableList<CapabilityTarget> Targets { get; init; } = [];
}

/// <summary>
/// A capability target — the performance standard the exercise holds the capability to.
/// </summary>
public sealed record CapabilityTarget
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Description { get; init; }

    public EquatableList<CriticalTask> CriticalTasks { get; init; } = [];
}

/// <summary>
/// A critical task — the discrete action an evaluator observes. Critical tasks drive the EEGs and
/// the MSEL, so they are the leaf everything downstream points at.
/// </summary>
public sealed record CriticalTask
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Description { get; init; }
}
