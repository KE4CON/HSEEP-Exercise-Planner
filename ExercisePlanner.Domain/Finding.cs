namespace ExercisePlanner.Domain;

/// <summary>Whether a finding records something that went well or something to fix.</summary>
public enum FindingKind
{
    Strength,
    AreaForImprovement
}

/// <summary>
/// An AAR finding: analysed performance against one objective/capability. Each area for improvement
/// becomes one or more <see cref="CorrectiveAction"/>s.
/// </summary>
public sealed record Finding
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required FindingKind Kind { get; init; }

    public required string Description { get; init; }

    /// <summary>The analysis behind the finding — root cause, contributing factors.</summary>
    public string? Analysis { get; init; }

    /// <summary>References an <see cref="ExerciseObjective"/>.</summary>
    public Guid? ObjectiveId { get; init; }

    /// <summary>The capability this finding is about. See <see cref="CoreCapabilityIds"/>.</summary>
    public string? CoreCapabilityId { get; init; }

    /// <summary>Supporting reference — a plan, procedure, or authority.</summary>
    public string? Reference { get; init; }
}

/// <summary>Where a corrective action stands. Actions are tracked to closure across exercises.</summary>
public enum CorrectiveActionStatus
{
    NotStarted,
    InProgress,
    Completed,
    Cancelled
}

/// <summary>
/// An Improvement Plan corrective action — the lifecycle piece that outlives the exercise it came
/// from.
/// </summary>
public sealed record CorrectiveAction
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>The finding this action answers — references a <see cref="Finding"/>.</summary>
    public required Guid FindingId { get; init; }

    public required string Description { get; init; }

    /// <summary>The owning organization — references a <see cref="ParticipatingOrganization"/>.</summary>
    public Guid? ResponsibleOrganizationId { get; init; }

    /// <summary>The named person accountable for the action.</summary>
    public string? PointOfContact { get; init; }

    public DateOnly? DueDate { get; init; }

    public CorrectiveActionStatus Status { get; init; } = CorrectiveActionStatus.NotStarted;

    public DateOnly? CompletedOn { get; init; }

    public string? Notes { get; init; }
}
