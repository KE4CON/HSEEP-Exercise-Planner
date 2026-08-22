using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Facilitator Guide by filling FEMA's official template from an exercise.
/// </summary>
/// <remarks>
/// The Facilitator Guide scripts a discussion-based exercise's slide deck. We fill the shared exercise
/// overview and the objectives table; the slide-by-slide content (themes, scenario events, per-slide
/// discussion questions, slide-number markers) is left as FEMA's prompts for the facilitator to adapt
/// alongside the deck (D9), so a generated guide legitimately still contains those.
/// </remarks>
public sealed class FacilitatorGuideGenerator : IDocumentGenerator
{
    private readonly ITemplateSource _templateSource;
    private readonly ICapabilityNameLookup? _capabilityNames;

    public FacilitatorGuideGenerator(ITemplateSource templateSource, ICapabilityNameLookup? capabilityNames = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        _templateSource = templateSource;
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.FacilitatorGuide;

    public async Task GenerateAsync(
        Exercise exercise,
        Stream output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(output);

        using var working = new MemoryStream();

        await using (var template = _templateSource.OpenTemplate(DocumentType))
        {
            await template.CopyToAsync(working, cancellationToken).ConfigureAwait(false);
        }

        working.Position = 0;

        using (var document = WordprocessingDocument.Open(working, isEditable: true))
        {
            var body = document.MainDocumentPart?.Document.Body
                ?? throw new InvalidOperationException("The Facilitator Guide template has no document body.");

            CommonRegions.FillObjectivesTable(
                body, exercise.Objectives, FacilitatorGuidePlaceholders.InsertObjective, CapabilityNamesFor);

            DocxPlaceholderFiller.Fill(document, BuildValues(exercise));
            document.Save();
        }

        working.Position = 0;
        await working.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The overview values; the slide-deck content keeps FEMA's prompts.</summary>
    public IReadOnlyDictionary<string, string> BuildValues(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        Add(values, FacilitatorGuidePlaceholders.ExerciseTitle, exercise.Name);
        Add(values, FacilitatorGuidePlaceholders.InsertExerciseTitle, exercise.Name);
        Add(values, FacilitatorGuidePlaceholders.FormalExerciseName, exercise.Name);
        Add(values, FacilitatorGuidePlaceholders.JurisdictionOrOrganization, exercise.SponsorOrganization);
        Add(values, FacilitatorGuidePlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, FacilitatorGuidePlaceholders.ExerciseDates, ExerciseText.DateRange(exercise));
        Add(values, FacilitatorGuidePlaceholders.ExerciseType, exercise.Type.DoctrineName());
        Add(values, FacilitatorGuidePlaceholders.ExerciseDuration, ExerciseText.Duration(exercise));
        Add(values, FacilitatorGuidePlaceholders.ExerciseLocation, exercise.Location);
        Add(values, FacilitatorGuidePlaceholders.ExerciseParameters, exercise.Scope);
        Add(values, FacilitatorGuidePlaceholders.MissionAreas, ExerciseText.MissionAreas(exercise));
        Add(values, FacilitatorGuidePlaceholders.CoreCapabilities, ExerciseText.Capabilities(exercise, NameOfCapability));
        Add(values, FacilitatorGuidePlaceholders.Objectives, ExerciseText.Objectives(exercise));
        Add(values, FacilitatorGuidePlaceholders.ThreatOrHazard, exercise.ThreatOrHazard);
        Add(values, FacilitatorGuidePlaceholders.ScenarioOverview, exercise.Scenario.Background);
        Add(values, FacilitatorGuidePlaceholders.SponsorOrganization, exercise.SponsorOrganization);
        Add(values, FacilitatorGuidePlaceholders.ParticipantSummary, ExerciseText.ParticipantSummary(exercise));
        Add(values, FacilitatorGuidePlaceholders.PointOfContact, ExerciseText.PointOfContact(exercise));
        Add(values, FacilitatorGuidePlaceholders.InsertDate, ExerciseText.DateRange(exercise));
        Add(values, FacilitatorGuidePlaceholders.InsertLocation, exercise.Location);

        return values;
    }

    private string CapabilityNamesFor(ExerciseObjective objective)
        => objective.CoreCapabilityIds.Count == 0
            ? string.Empty
            : string.Join(", ", objective.CoreCapabilityIds.Select(NameOfCapability));

    private string NameOfCapability(string coreCapabilityId)
        => _capabilityNames?.NameFor(coreCapabilityId) ?? coreCapabilityId;

    private static void Add(Dictionary<string, string> values, string placeholder, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values[placeholder] = value;
        }
    }
}
