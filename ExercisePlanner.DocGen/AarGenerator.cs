using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the After-Action Report / Improvement Plan (AAR/IP) by filling FEMA's official template
/// from an exercise.
/// </summary>
/// <remarks>
/// <para>
/// The AAR/IP shares the exercise overview with the rest of the set (filled through
/// <see cref="ExerciseText"/>) and fills two repeating regions of its own through
/// <see cref="AarRegions"/>: the core-capability performance table and the Improvement Plan matrix.
/// The Improvement Plan is the point of the whole evaluation phase — the exercise's findings and
/// corrective actions, projected into the matrix the planner tracks to closure across exercises.
/// </para>
/// <para>
/// The narrative Analysis-of-Capabilities prose (per-capability strengths, observation statements,
/// root-cause analysis) keeps FEMA's guided template: it is the evaluator's own writing, not data the
/// model carries, so a generated AAR/IP legitimately still contains those prompts (D9).
/// </para>
/// </remarks>
public sealed class AarGenerator : IDocumentGenerator
{
    private readonly ITemplateSource _templateSource;
    private readonly ICapabilityNameLookup? _capabilityNames;

    public AarGenerator(ITemplateSource templateSource, ICapabilityNameLookup? capabilityNames = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        _templateSource = templateSource;
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.AfterActionReportImprovementPlan;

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
                ?? throw new InvalidOperationException("The AAR/IP template has no document body.");

            new AarRegions(exercise, NameOfCapability).FillAll(body);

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

        Add(values, AarPlaceholders.ExerciseName, exercise.Name);
        Add(values, AarPlaceholders.FormalExerciseName, exercise.Name);
        Add(values, AarPlaceholders.CoverDate, ExerciseText.DateRange(exercise));
        Add(values, AarPlaceholders.ExerciseDates, ExerciseText.DateRange(exercise));
        Add(values, AarPlaceholders.ExerciseType, exercise.Type.DoctrineName());
        Add(values, AarPlaceholders.ExerciseDuration, ExerciseText.Duration(exercise));
        Add(values, AarPlaceholders.ExerciseLocation, exercise.Location);
        Add(values, AarPlaceholders.ExerciseParameters, exercise.Scope);
        Add(values, AarPlaceholders.ThreatOrHazard, exercise.ThreatOrHazard);
        Add(values, AarPlaceholders.MissionAreas, ExerciseText.MissionAreas(exercise));
        Add(values, AarPlaceholders.CoreCapabilities, ExerciseText.Capabilities(exercise, NameOfCapability));
        Add(values, AarPlaceholders.Objectives, ExerciseText.Objectives(exercise));
        Add(values, AarPlaceholders.ScenarioOverview, exercise.Scenario.Background);
        Add(values, AarPlaceholders.SponsorOrganization, exercise.SponsorOrganization);
        Add(values, AarPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, AarPlaceholders.ProtectiveMarking, ExerciseText.HandlingMarking(exercise));
        Add(values, AarPlaceholders.ParticipantSummary, ExerciseText.ParticipantSummary(exercise));
        Add(values, AarPlaceholders.PointOfContact, ExerciseText.PointOfContact(exercise));
        Add(values, AarPlaceholders.OrganizationOrJurisdiction, exercise.SponsorOrganization);
        Add(values, AarPlaceholders.DateOfExercise, ExerciseText.DateRange(exercise));

        return values;
    }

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
