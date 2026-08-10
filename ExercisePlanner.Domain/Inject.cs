namespace ExercisePlanner.Domain;

/// <summary>
/// One MSEL entry — a scripted event delivered during play. The MSEL document is simply these,
/// ordered by <see cref="ScenarioTime"/>.
/// </summary>
public sealed record Inject
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Time elapsed from the start of exercise play (StartEx). Stored as an offset rather than a
    /// clock time so the whole MSEL survives a change of exercise date.
    /// </summary>
    public TimeSpan ScenarioTime { get; init; }

    public required string Synopsis { get; init; }

    /// <summary>What the controller does to deliver the inject.</summary>
    public string? ControllerInstructions { get; init; }

    /// <summary>The controller who delivers it — references a <see cref="Participant"/>.</summary>
    public Guid? ResponsibleControllerId { get; init; }

    /// <summary>The player or position the inject is aimed at.</summary>
    public string? IntendedRecipient { get; init; }

    /// <summary>What the planners expect the players to do in response.</summary>
    public string? ExpectedResponse { get; init; }

    /// <summary>The objective this inject exercises — references an <see cref="ExerciseObjective"/>.</summary>
    public Guid? ObjectiveId { get; init; }

    /// <summary>
    /// The critical task this inject exercises — references a <see cref="CriticalTask"/>. The
    /// capability and target are reached through the task rather than stored again.
    /// </summary>
    public Guid? CriticalTaskId { get; init; }

    /// <summary>Free-text notes (planned vs. actual).</summary>
    public string? Notes { get; init; }
}
