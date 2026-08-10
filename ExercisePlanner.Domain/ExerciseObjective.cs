namespace ExercisePlanner.Domain;

/// <summary>
/// A SMART exercise objective — one link in the mapping chain
/// Program Priorities → Objectives → Core Capabilities → Capability Targets → Critical Tasks.
/// </summary>
public sealed record ExerciseObjective
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// The objective as a single SMART sentence. The guided route builds this from a
    /// fill-in-the-blank template (F17); the express route accepts it typed directly. Either way
    /// the model stores one statement — the builder's parts are a UI concern.
    /// </summary>
    public required string Statement { get; init; }

    /// <summary>Optional planner notes; never generated into a participant-facing document.</summary>
    public string? Notes { get; init; }

    /// <summary>
    /// The core capabilities this objective exercises, by
    /// <see cref="CoreCapabilityIds">capability id</see>. Usually one (F18 suggests it and the
    /// planner confirms).
    /// </summary>
    public EquatableList<string> CoreCapabilityIds { get; init; } = [];
}
