using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Exercise Plan (ExPlan) by filling FEMA's official ExPlan template from an exercise.
/// </summary>
/// <remarks>
/// <para>
/// The ExPlan is the operations-facing companion to the SitMan: it shares the exercise overview,
/// objectives, schedule, participant appendix and acronyms, and adds the exercise directory and the
/// detailed scenario narrative. The single-value overview is formatted through
/// <see cref="ExerciseText"/> so it reads identically to the SitMan; the repeating regions are filled
/// through <see cref="ExPlanRegions"/> (which in turn reuses <see cref="CommonRegions"/>).
/// </para>
/// <para>
/// A field the planner has not filled in keeps FEMA's own prompt text (D9). Much of the ExPlan is
/// FEMA's standing boilerplate — the exercise assumptions, SimCell colour codes, venue/weather/map
/// prompts of the scenario appendix — which we deliberately leave for the planner to keep or edit, so
/// unlike the SitMan a fully authored ExPlan still legitimately contains bracketed guidance.
/// </para>
/// </remarks>
public sealed class ExPlanGenerator : IDocumentGenerator
{
    private readonly ITemplateSource _templateSource;
    private readonly ICapabilityNameLookup? _capabilityNames;

    public ExPlanGenerator(ITemplateSource templateSource, ICapabilityNameLookup? capabilityNames = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        _templateSource = templateSource;
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.ExercisePlan;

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
                ?? throw new InvalidOperationException("The ExPlan template has no document body.");

            // Grow the repeating sections first, then fill single-value placeholders so any that
            // survive inside a cloned row still get filled.
            new ExPlanRegions(exercise, CapabilityNamesFor).FillAll(body);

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

        Add(values, ExPlanPlaceholders.ExerciseName, exercise.Name);
        Add(values, ExPlanPlaceholders.FormalExerciseName, exercise.Name);
        Add(values, ExPlanPlaceholders.CoverDate, ExerciseText.DateRange(exercise));
        Add(values, ExPlanPlaceholders.ExerciseDates, ExerciseText.DateRange(exercise));
        Add(values, ExPlanPlaceholders.ExerciseType, exercise.Type.DoctrineName());
        Add(values, ExPlanPlaceholders.ExerciseDuration, ExerciseText.Duration(exercise));
        Add(values, ExPlanPlaceholders.ExerciseLocation, exercise.Location);
        Add(values, ExPlanPlaceholders.ExerciseParameters, exercise.Scope);
        Add(values, ExPlanPlaceholders.ThreatOrHazard, exercise.ThreatOrHazard);
        Add(values, ExPlanPlaceholders.MissionAreas, ExerciseText.MissionAreas(exercise));
        Add(values, ExPlanPlaceholders.CoreCapabilities, ExerciseText.Capabilities(exercise, NameOfCapability));
        Add(values, ExPlanPlaceholders.Objectives, ExerciseText.Objectives(exercise));
        Add(values, ExPlanPlaceholders.SponsorOrganization, exercise.SponsorOrganization);
        Add(values, ExPlanPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, ExPlanPlaceholders.ProtectiveMarking, ExerciseText.HandlingMarking(exercise));
        Add(values, ExPlanPlaceholders.ParticipantSummary, ExerciseText.ParticipantSummary(exercise));
        Add(values, ExPlanPlaceholders.PointOfContact, ExerciseText.PointOfContact(exercise));
        Add(values, ExPlanPlaceholders.DetailedScenario, exercise.Scenario.DetailedNarrative);

        return values;
    }

    private string NameOfCapability(string coreCapabilityId)
        => _capabilityNames?.NameFor(coreCapabilityId) ?? coreCapabilityId;

    private string CapabilityNamesFor(ExerciseObjective objective)
        => objective.CoreCapabilityIds.Count == 0
            ? string.Empty
            : string.Join(", ", objective.CoreCapabilityIds.Select(NameOfCapability));

    private static void Add(Dictionary<string, string> values, string placeholder, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values[placeholder] = value;
        }
    }
}
