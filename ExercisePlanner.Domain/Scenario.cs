namespace ExercisePlanner.Domain;

/// <summary>
/// The exercise scenario. Split deliberately: the ExPlan goes to players and must not contain the
/// detail the C/E Handbook carries, so the two live in separate fields rather than one blob that
/// every document would have to redact.
/// </summary>
public sealed record Scenario
{
    /// <summary>General background — safe for participant-facing documents (SitMan, ExPlan).</summary>
    public string? Background { get; init; }

    /// <summary>Full scenario detail — control and evaluation staff only (C/E Handbook).</summary>
    public string? DetailedNarrative { get; init; }

    /// <summary>Assumptions and artificialities the participants should know about.</summary>
    public string? AssumptionsAndArtificialities { get; init; }

    /// <summary>Modules, used by discussion-based exercises to break play into discussion blocks.</summary>
    public EquatableList<ScenarioModule> Modules { get; init; } = [];
}

/// <summary>
/// One module of a discussion-based exercise: a slice of scenario, the issues it raises, and the
/// facilitated discussion that follows.
/// </summary>
public sealed record ScenarioModule
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Title { get; init; }

    /// <summary>Optional prose introduction to the module.</summary>
    public string? Narrative { get; init; }

    /// <summary>
    /// The timed events that make up this module's scenario, in the order they are presented.
    /// </summary>
    public EquatableList<ScenarioEvent> Events { get; init; } = [];

    /// <summary>
    /// The key issues the module is meant to surface — the short bullets that summarise what just
    /// happened and what the players must grapple with.
    /// </summary>
    public EquatableList<string> KeyIssues { get; init; } = [];

    /// <summary>The facilitated discussion, grouped the way the room is grouped.</summary>
    public EquatableList<ModuleDiscussion> Discussions { get; init; } = [];

    /// <summary>The objectives this module exercises, by <see cref="ExerciseObjective.Id"/>.</summary>
    public EquatableList<Guid> ObjectiveIds { get; init; } = [];
}

/// <summary>A single timed event within a module's scenario.</summary>
public sealed record ScenarioEvent
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Scenario date. Falls back to the exercise start date when not set.</summary>
    public DateOnly? Date { get; init; }

    public TimeOnly? Time { get; init; }

    /// <summary>What happens, including relevant locations and the people or groups involved.</summary>
    public required string Narrative { get; init; }
}

/// <summary>
/// The discussion questions put to one functional group during a module.
/// </summary>
public sealed record ModuleDiscussion
{
    /// <summary>
    /// Which group is being asked — references a <see cref="FunctionalGroup"/>. <c>null</c> means
    /// the questions go to everyone, for an exercise that does not split the room into groups.
    /// </summary>
    public Guid? FunctionalGroupId { get; init; }

    public EquatableList<string> Questions { get; init; } = [];
}
