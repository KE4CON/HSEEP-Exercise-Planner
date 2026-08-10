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
/// One module of a discussion-based exercise: a slice of scenario followed by facilitated
/// discussion questions.
/// </summary>
public sealed record ScenarioModule
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Title { get; init; }

    public string? Narrative { get; init; }

    /// <summary>Questions put to the group. Typically derived from the module's critical tasks.</summary>
    public EquatableList<string> DiscussionQuestions { get; init; } = [];

    /// <summary>The objectives this module exercises, by <see cref="ExerciseObjective.Id"/>.</summary>
    public EquatableList<Guid> ObjectiveIds { get; init; } = [];
}
