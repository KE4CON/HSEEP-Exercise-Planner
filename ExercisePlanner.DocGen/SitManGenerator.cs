using System.Globalization;
using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Situation Manual by filling FEMA's official SitMan template from an exercise.
/// </summary>
/// <remarks>
/// <para>
/// A field the planner has not filled in leaves FEMA's own prompt text in place rather than writing
/// an empty string. The prompt tells the planner what belongs there, so a half-finished SitMan
/// remains a usable working draft instead of a document with mysterious blanks.
/// </para>
/// <para>
/// Repeating regions — the objectives table, the per-module sections, the schedule, the participant
/// appendix, the acronym table — are not filled yet. They need row and section cloning rather than
/// substitution, and are tracked separately from this first end-to-end pass.
/// </para>
/// </remarks>
public sealed class SitManGenerator : IDocumentGenerator
{
    private readonly ITemplateSource _templateSource;
    private readonly ICapabilityNameLookup? _capabilityNames;

    public SitManGenerator(ITemplateSource templateSource, ICapabilityNameLookup? capabilityNames = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        _templateSource = templateSource;
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.SituationManual;

    public async Task GenerateAsync(
        Exercise exercise,
        Stream output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(output);

        // Work on a copy in memory: the template on disk is reference data and must never be
        // touched, and OpenXml edits its stream in place.
        using var working = new MemoryStream();

        await using (var template = _templateSource.OpenTemplate(DocumentType))
        {
            await template.CopyToAsync(working, cancellationToken).ConfigureAwait(false);
        }

        working.Position = 0;

        using (var document = WordprocessingDocument.Open(working, isEditable: true))
        {
            var body = document.MainDocumentPart?.Document.Body
                ?? throw new InvalidOperationException("The SitMan template has no document body.");

            // Grow the repeating sections to fit the exercise first, then fill the single-value
            // placeholders — so any that survive inside a cloned section still get filled.
            new SitManRegions(exercise, NameOfCapability).FillAll(body);

            DocxPlaceholderFiller.Fill(document, BuildValues(exercise));
            document.Save();
        }

        working.Position = 0;
        await working.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// The placeholder → value map for this exercise. Only placeholders we have a real value for
    /// appear; the rest keep FEMA's prompt text.
    /// </summary>
    public IReadOnlyDictionary<string, string> BuildValues(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        Add(values, SitManPlaceholders.ExerciseName, exercise.Name);
        Add(values, SitManPlaceholders.FormalExerciseName, exercise.Name);
        Add(values, SitManPlaceholders.CoverDate, FormatDateRange(exercise));
        Add(values, SitManPlaceholders.ExerciseDates, FormatDateRange(exercise));
        Add(values, SitManPlaceholders.ExerciseType, exercise.Type.DoctrineName());
        Add(values, SitManPlaceholders.ExerciseDuration, FormatDuration(exercise));
        Add(values, SitManPlaceholders.ExerciseLocation, exercise.Location);
        Add(values, SitManPlaceholders.ExerciseParameters, exercise.Scope);
        Add(values, SitManPlaceholders.ThreatOrHazard, exercise.ThreatOrHazard);
        Add(values, SitManPlaceholders.RelevantPlans, exercise.RelevantPlans);
        Add(values, SitManPlaceholders.ScenarioOverview, exercise.Scenario.Background);
        Add(values, SitManPlaceholders.SponsorOrganization, exercise.SponsorOrganization);
        Add(values, SitManPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, SitManPlaceholders.ProtectiveMarking, FormatHandlingMarking(exercise));
        Add(values, SitManPlaceholders.MissionAreas, FormatMissionAreas(exercise));
        Add(values, SitManPlaceholders.FocusArea, FormatFocusArea(exercise));
        Add(values, SitManPlaceholders.CoreCapabilities, FormatCapabilities(exercise));
        Add(values, SitManPlaceholders.Objectives, FormatObjectives(exercise));
        Add(values, SitManPlaceholders.ParticipantSummary, FormatParticipantSummary(exercise));
        Add(values, SitManPlaceholders.PointOfContact, FormatPointOfContact(exercise));
        Add(values, SitManPlaceholders.NumberOfModules, FormatModuleCount(exercise));
        Add(values, SitManPlaceholders.ScheduleDate, FormatScheduleDate(exercise));

        return values;
    }

    private string NameOfCapability(string coreCapabilityId)
        => _capabilityNames?.NameFor(coreCapabilityId) ?? coreCapabilityId;

    private static string? FormatScheduleDate(Exercise exercise)
    {
        var date = exercise.Schedule.Select(item => item.Date).FirstOrDefault(d => d is not null)
            ?? exercise.StartDate;

        return date is { } value ? FormatDate(value) : null;
    }

    private static void Add(Dictionary<string, string> values, string placeholder, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values[placeholder] = value;
        }
    }

    private static string? FormatDateRange(Exercise exercise)
    {
        if (exercise.StartDate is not { } start)
        {
            return null;
        }

        if (exercise.EndDate is not { } end || end == start)
        {
            return FormatDate(start);
        }

        return start.Year == end.Year && start.Month == end.Month
            ? $"{start.ToString("MMMM d", CultureInfo.InvariantCulture)}–{end.Day.ToString(CultureInfo.InvariantCulture)}, {start.Year.ToString(CultureInfo.InvariantCulture)}"
            : $"{FormatDate(start)} – {FormatDate(end)}";
    }

    private static string FormatDate(DateOnly date)
        => date.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture);

    private static string? FormatDuration(Exercise exercise)
    {
        if (exercise.StartDate is not { } start || exercise.EndDate is not { } end || end < start)
        {
            return null;
        }

        var days = end.DayNumber - start.DayNumber + 1;
        return days == 1 ? "one day" : $"{NumberWord(days)} days";
    }

    private static string? FormatHandlingMarking(Exercise exercise) => exercise.Handling switch
    {
        HandlingMarking.ForOfficialUseOnly => "FOR OFFICIAL USE ONLY",
        HandlingMarking.ControlledUnclassifiedInformation => "CONTROLLED UNCLASSIFIED INFORMATION",
        HandlingMarking.Custom => exercise.CustomHandlingText,

        // Leave FEMA's own prompt in place rather than silently stripping the marking line —
        // an unmarked document should be a deliberate choice the planner can see.
        _ => null
    };

    private static string? FormatMissionAreas(Exercise exercise)
        => exercise.MissionAreas.Count == 0
            ? null
            : JoinWithAnd([.. exercise.MissionAreas.Select(a => a.ToString())]);

    private static string? FormatFocusArea(Exercise exercise)
        => exercise.MissionAreas.Count == 0
            ? null
            : JoinWithAnd([.. exercise.MissionAreas.Select(a => a.ToString())]);

    private string? FormatCapabilities(Exercise exercise)
    {
        if (exercise.Capabilities.Count == 0)
        {
            return null;
        }

        var names = exercise.Capabilities
            .Select(c => _capabilityNames?.NameFor(c.CoreCapabilityId) ?? c.CoreCapabilityId)
            .ToList();

        return string.Join("\n", names);
    }

    private static string? FormatObjectives(Exercise exercise)
        => exercise.Objectives.Count == 0
            ? null
            : string.Join("\n", exercise.Objectives.Select(o => o.Statement));

    private static string? FormatParticipantSummary(Exercise exercise)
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

    private static string? FormatPointOfContact(Exercise exercise)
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

    private static string? FormatModuleCount(Exercise exercise)
        => exercise.Scenario.Modules.Count == 0 ? null : NumberWord(exercise.Scenario.Modules.Count);

    private static string NumberWord(int value) => value switch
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

    private static string JoinWithAnd(IReadOnlyList<string> items) => items.Count switch
    {
        0 => string.Empty,
        1 => items[0],
        2 => $"{items[0]} and {items[1]}",
        _ => $"{string.Join(", ", items.Take(items.Count - 1))}, and {items[^1]}"
    };
}
