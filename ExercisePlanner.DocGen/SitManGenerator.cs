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
        Add(values, SitManPlaceholders.CoverDate, ExerciseText.DateRange(exercise));
        Add(values, SitManPlaceholders.ExerciseDates, ExerciseText.DateRange(exercise));
        Add(values, SitManPlaceholders.ExerciseType, exercise.Type.DoctrineName());
        Add(values, SitManPlaceholders.ExerciseDuration, ExerciseText.Duration(exercise));
        Add(values, SitManPlaceholders.ExerciseLocation, exercise.Location);
        Add(values, SitManPlaceholders.ExerciseParameters, exercise.Scope);
        Add(values, SitManPlaceholders.ThreatOrHazard, exercise.ThreatOrHazard);
        Add(values, SitManPlaceholders.RelevantPlans, exercise.RelevantPlans);
        Add(values, SitManPlaceholders.ScenarioOverview, exercise.Scenario.Background);
        Add(values, SitManPlaceholders.SponsorOrganization, exercise.SponsorOrganization);
        Add(values, SitManPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, SitManPlaceholders.ProtectiveMarking, ExerciseText.HandlingMarking(exercise));
        Add(values, SitManPlaceholders.MissionAreas, ExerciseText.MissionAreas(exercise));
        Add(values, SitManPlaceholders.FocusArea, ExerciseText.MissionAreas(exercise));
        Add(values, SitManPlaceholders.CoreCapabilities, ExerciseText.Capabilities(exercise, NameOfCapability));
        Add(values, SitManPlaceholders.Objectives, ExerciseText.Objectives(exercise));
        Add(values, SitManPlaceholders.ParticipantSummary, ExerciseText.ParticipantSummary(exercise));
        Add(values, SitManPlaceholders.PointOfContact, ExerciseText.PointOfContact(exercise));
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

        return date is { } value ? ExerciseText.Date(value) : null;
    }

    private static void Add(Dictionary<string, string> values, string placeholder, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values[placeholder] = value;
        }
    }

    private static string? FormatModuleCount(Exercise exercise)
        => exercise.Scenario.Modules.Count == 0 ? null : ExerciseText.NumberWord(exercise.Scenario.Modules.Count);
}
