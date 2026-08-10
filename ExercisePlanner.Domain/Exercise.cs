namespace ExercisePlanner.Domain;

/// <summary>
/// The single source of truth for one exercise. Every HSEEP document the app generates is a
/// projection of this graph — no field is stored twice, and one edit here repopulates every
/// document.
/// </summary>
/// <remarks>
/// Only <see cref="Name"/> and <see cref="Type"/> are required. Everything else is optional so a
/// planner can start with what they know and fill in the rest — the guided route must never block
/// progress on a field the user has not thought about yet (F10). Completeness is reported by
/// validation, not enforced by the constructor.
/// <para>
/// Per F13 the exercise <see cref="Type"/> can change at any time. Type-specific collections
/// (<see cref="Injects"/>, <see cref="Scenario"/> modules) are always present in the model and are
/// simply not generated for a type that does not use them, so switching type away and back loses
/// nothing.
/// </para>
/// </remarks>
public sealed record Exercise
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Name { get; init; }

    public required ExerciseType Type { get; init; }

    /// <summary>
    /// Marks an exercise complex enough to need the conditional documents (C/E Handbook, MSEL,
    /// EEGs for a discussion-based exercise). See <see cref="HseepDocumentSet"/>.
    /// </summary>
    public bool IsComplex { get; init; }

    /// <summary>
    /// One plain-language sentence answering "what is this exercise about?" (F19). Optional; it
    /// frames the objectives and seeds intro/summary text in generated documents.
    /// </summary>
    public string? Purpose { get; init; }

    /// <summary>The formal scope statement: who plays, what is covered, what is not.</summary>
    public string? Scope { get; init; }

    /// <summary>
    /// The threat or hazard the exercise is built around — e.g. "Severe winter storm" or
    /// "Ransomware attack on county systems". The SitMan asks for this directly.
    /// </summary>
    public string? ThreatOrHazard { get; init; }

    /// <summary>
    /// Excerpts from the plans, policies, or procedures the exercise tests. Becomes the SitMan's
    /// "Relevant Plans" appendix.
    /// </summary>
    public string? RelevantPlans { get; init; }

    public DateOnly? StartDate { get; init; }

    public DateOnly? EndDate { get; init; }

    public string? Location { get; init; }

    /// <summary>The organization hosting/sponsoring the exercise.</summary>
    public string? SponsorOrganization { get; init; }

    public HandlingMarking Handling { get; init; } = HandlingMarking.None;

    /// <summary>
    /// Banner wording used when <see cref="Handling"/> is <see cref="HandlingMarking.Custom"/>.
    /// </summary>
    public string? CustomHandlingText { get; init; }

    /// <summary>Mission areas the exercise addresses.</summary>
    public EquatableList<MissionArea> MissionAreas { get; init; } = [];

    /// <summary>Program priorities from the IPPW/IPP that this exercise serves.</summary>
    public EquatableList<string> ProgramPriorities { get; init; } = [];

    public EquatableList<ExerciseObjective> Objectives { get; init; } = [];

    /// <summary>
    /// The capabilities exercised, with the targets and critical tasks authored for each.
    /// Objectives reference these by capability id.
    /// </summary>
    public EquatableList<ExerciseCapability> Capabilities { get; init; } = [];

    public EquatableList<ParticipatingOrganization> Organizations { get; init; } = [];

    public EquatableList<Participant> Participants { get; init; } = [];

    /// <summary>
    /// How the room is split for discussion — entered once, then used to head every module's
    /// question block.
    /// </summary>
    public EquatableList<FunctionalGroup> FunctionalGroups { get; init; } = [];

    /// <summary>The agenda, in order.</summary>
    public EquatableList<ScheduleItem> Schedule { get; init; } = [];

    /// <summary>
    /// Acronyms the planner has defined. Generated documents combine these with entries derived
    /// from the exercise itself — see <see cref="ExerciseAcronyms"/>.
    /// </summary>
    public EquatableList<AcronymEntry> Acronyms { get; init; } = [];

    public Scenario Scenario { get; init; } = new();

    /// <summary>The MSEL.</summary>
    public EquatableList<Inject> Injects { get; init; } = [];

    public EquatableList<EvaluationGuide> EvaluationGuides { get; init; } = [];

    public EquatableList<Finding> Findings { get; init; } = [];

    public EquatableList<CorrectiveAction> CorrectiveActions { get; init; } = [];

    /// <summary>Discussion-based or operations-based — derived from <see cref="Type"/>.</summary>
    public ExerciseDeliveryFamily DeliveryFamily => Type.Family();

    /// <summary>The documents this exercise must produce.</summary>
    public IReadOnlyList<HseepDocumentType> RequiredDocuments()
        => HseepDocumentSet.RequiredFor(Type, IsComplex);

    /// <summary>Every document this exercise could produce, required or optional.</summary>
    public IReadOnlyList<HseepDocumentType> ApplicableDocuments()
        => HseepDocumentSet.ApplicableTo(Type);

    /// <summary>
    /// Walks the mapping chain to find a critical task by id, wherever it sits under
    /// <see cref="Capabilities"/>.
    /// </summary>
    public CriticalTask? FindCriticalTask(Guid criticalTaskId)
        => Capabilities
            .SelectMany(c => c.Targets)
            .SelectMany(t => t.CriticalTasks)
            .FirstOrDefault(task => task.Id == criticalTaskId);
}
