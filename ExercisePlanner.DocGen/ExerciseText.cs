using System.Globalization;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Formats exercise data into the sentences and phrases HSEEP documents expect.
/// </summary>
/// <remarks>
/// The overview table, the cover page, the point-of-contact block and the participant summary are the
/// same across the SitMan, the ExPlan and the C/E Handbook — FEMA reuses its own wording. So the
/// formatting lives here once rather than being copied into each generator, and every document reads a
/// date range or a handling marking the same way.
/// <para>
/// Every method returns <c>null</c> — never an empty string — when the exercise has nothing to say, so
/// a caller can leave FEMA's own prompt text in place (D9) rather than writing a blank into the
/// document.
/// </para>
/// </remarks>
internal static class ExerciseText
{
    public static string? DateRange(Exercise exercise)
    {
        if (exercise.StartDate is not { } start)
        {
            return null;
        }

        if (exercise.EndDate is not { } end || end == start)
        {
            return Date(start);
        }

        return start.Year == end.Year && start.Month == end.Month
            ? $"{start.ToString("MMMM d", CultureInfo.InvariantCulture)}–{end.Day.ToString(CultureInfo.InvariantCulture)}, {start.Year.ToString(CultureInfo.InvariantCulture)}"
            : $"{Date(start)} – {Date(end)}";
    }

    public static string Date(DateOnly date)
        => date.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);

    public static string Time(TimeOnly time)
        => time.ToString("h:mm tt", CultureInfo.InvariantCulture);

    public static string? Duration(Exercise exercise)
    {
        if (exercise.StartDate is not { } start || exercise.EndDate is not { } end || end < start)
        {
            return null;
        }

        var days = end.DayNumber - start.DayNumber + 1;
        return days == 1 ? "one day" : $"{NumberWord(days)} days";
    }

    public static string? HandlingMarking(Exercise exercise) => exercise.Handling switch
    {
        Domain.HandlingMarking.ForOfficialUseOnly => "FOR OFFICIAL USE ONLY",
        Domain.HandlingMarking.ControlledUnclassifiedInformation => "CONTROLLED UNCLASSIFIED INFORMATION",
        Domain.HandlingMarking.Custom => exercise.CustomHandlingText,

        // Leave FEMA's own prompt in place rather than silently stripping the marking line —
        // an unmarked document should be a deliberate choice the planner can see.
        _ => null
    };

    public static string? MissionAreas(Exercise exercise)
        => exercise.MissionAreas.Count == 0
            ? null
            : JoinWithAnd([.. exercise.MissionAreas.Select(a => a.ToString())]);

    public static string? Capabilities(Exercise exercise, Func<string, string> capabilityName)
    {
        if (exercise.Capabilities.Count == 0)
        {
            return null;
        }

        return string.Join("\n", exercise.Capabilities.Select(c => capabilityName(c.CoreCapabilityId)));
    }

    public static string? Objectives(Exercise exercise)
        => exercise.Objectives.Count == 0
            ? null
            : string.Join("\n", exercise.Objectives.Select(o => o.Statement));

    public static string? ParticipantSummary(Exercise exercise)
    {
        if (exercise.Participants.Count == 0 && exercise.Organizations.Count == 0)
        {
            return null;
        }

        var parts = new List<string>();

        if (exercise.Participants.Count > 0)
        {
            parts.Add(exercise.Participants.Count == 1
                ? "1 participant"
                : $"{exercise.Participants.Count} participants");
        }

        if (exercise.Organizations.Count > 0)
        {
            var organizations = string.Join(", ", exercise.Organizations.Select(o => o.Name));
            parts.Add(exercise.Organizations.Count == 1
                ? $"from {organizations}"
                : $"from {exercise.Organizations.Count} organizations: {organizations}");
        }

        return string.Join(" ", parts) + ".";
    }

    public static string? PointOfContact(Exercise exercise)
    {
        var contact = exercise.Participants.FirstOrDefault(p => p.Role == ParticipantRole.ExerciseDirector)
            ?? exercise.Participants.FirstOrDefault(p => p.Role == ParticipantRole.PlanningTeam);

        if (contact is null)
        {
            return null;
        }

        var parts = new List<string> { contact.Name };

        if (!string.IsNullOrWhiteSpace(contact.Title))
        {
            parts.Add(contact.Title);
        }

        if (contact.OrganizationId is { } organizationId &&
            exercise.Organizations.FirstOrDefault(o => o.Id == organizationId) is { } organization)
        {
            parts.Add(organization.Name);
        }

        if (!string.IsNullOrWhiteSpace(contact.Phone))
        {
            parts.Add(contact.Phone);
        }

        if (!string.IsNullOrWhiteSpace(contact.Email))
        {
            parts.Add(contact.Email);
        }

        return string.Join(", ", parts);
    }

    public static string NumberWord(int value) => value switch
    {
        1 => "one",
        2 => "two",
        3 => "three",
        4 => "four",
        5 => "five",
        6 => "six",
        7 => "seven",
        8 => "eight",
        9 => "nine",
        10 => "ten",
        _ => value.ToString(CultureInfo.InvariantCulture)
    };

    /// <summary>The doctrine display name of a participant role.</summary>
    public static string RoleName(ParticipantRole role) => role switch
    {
        ParticipantRole.Player => "Player",
        ParticipantRole.Controller => "Controller",
        ParticipantRole.Evaluator => "Evaluator",
        ParticipantRole.Facilitator => "Facilitator",
        ParticipantRole.Observer => "Observer",
        ParticipantRole.Actor => "Actor",
        ParticipantRole.Simulator => "Simulator",
        ParticipantRole.ExerciseDirector => "Exercise Director",
        ParticipantRole.PlanningTeam => "Planning Team",
        ParticipantRole.SeniorLeader => "Senior Leader",
        ParticipantRole.Vip => "VIP",
        _ => role.ToString()
    };

    public static string JoinWithAnd(IReadOnlyList<string> items) => items.Count switch
    {
        0 => string.Empty,
        1 => items[0],
        2 => $"{items[0]} and {items[1]}",
        _ => $"{string.Join(", ", items.Take(items.Count - 1))}, and {items[^1]}"
    };
}
