namespace ExercisePlanner.Domain;

/// <summary>The HSEEP participant roles. Only controllers direct players.</summary>
public enum ParticipantRole
{
    Player,
    Controller,
    Evaluator,
    Facilitator,
    Observer,
    Actor,

    /// <summary>Role-plays non-participating organizations from the SimCell.</summary>
    Simulator,

    ExerciseDirector,

    /// <summary>Planning team member — a trusted agent, never a player.</summary>
    PlanningTeam,

    /// <summary>Senior leader (the 2020 doctrine's replacement for "elected and appointed official").</summary>
    SeniorLeader,

    Vip
}

/// <summary>
/// A person on the exercise roster. The same roster feeds sign-in sheets, controller/evaluator
/// assignments, and participant feedback.
/// </summary>
public sealed record Participant
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Name { get; init; }

    public required ParticipantRole Role { get; init; }

    /// <summary>Job title or exercise position (e.g. "Safety Controller").</summary>
    public string? Title { get; init; }

    /// <summary>References a <see cref="ParticipatingOrganization"/> — the org name is not copied.</summary>
    public Guid? OrganizationId { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }
}
