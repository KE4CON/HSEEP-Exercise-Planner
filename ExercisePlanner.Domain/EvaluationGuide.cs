namespace ExercisePlanner.Domain;

/// <summary>
/// An Exercise Evaluation Guide — one chain per objective:
/// objective → core capability → capability target(s) → critical tasks, with space to observe and
/// rate. EEGs are what evaluators carry, and their contents feed the AAR.
/// </summary>
public sealed record EvaluationGuide
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>References an <see cref="ExerciseObjective"/>.</summary>
    public required Guid ObjectiveId { get; init; }

    /// <summary>Which capability this guide evaluates. See <see cref="CoreCapabilityIds"/>.</summary>
    public required string CoreCapabilityId { get; init; }

    /// <summary>The evaluator assigned — references a <see cref="Participant"/>.</summary>
    public Guid? EvaluatorId { get; init; }

    public EquatableList<EvaluationObservation> Observations { get; init; } = [];
}

/// <summary>How a critical task was performed. These are the HSEEP EEG rating options.</summary>
public enum TaskPerformanceRating
{
    NotRated,
    PerformedWithoutChallenges,
    PerformedWithSomeChallenges,
    PerformedWithMajorChallenges,
    UnableToBePerformed
}

/// <summary>An evaluator's record for one critical task.</summary>
public sealed record EvaluationObservation
{
    /// <summary>References a <see cref="CriticalTask"/>.</summary>
    public required Guid CriticalTaskId { get; init; }

    public TaskPerformanceRating Rating { get; init; } = TaskPerformanceRating.NotRated;

    /// <summary>What the evaluator saw.</summary>
    public string? Observation { get; init; }
}
