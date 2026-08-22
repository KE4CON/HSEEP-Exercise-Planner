using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Controller/Evaluator (C/E) Handbook by filling FEMA's official template from an
/// exercise.
/// </summary>
/// <remarks>
/// <para>
/// The C/E Handbook shares the exercise overview, objectives, participant appendix, scenario and
/// acronyms with the SitMan and ExPlan — all filled the same way through <see cref="ExerciseText"/>,
/// <see cref="CommonRegions"/> and <see cref="CehbRegions"/>. Beyond that it carries the control and
/// evaluation apparatus: the controller/SimCell/evaluator directories are filled from the roster; the
/// large body of control-staff procedure (SimCell, safety, MSEL handling, the sample multi-day agenda,
/// the position assignment matrix) keeps FEMA's own guidance for the control staff to adapt (D9).
/// </para>
/// <para>
/// So, unlike the SitMan, a fully authored C/E Handbook still legitimately contains bracketed guidance
/// — the parts of the handbook the model does not yet feed.
/// </para>
/// </remarks>
public sealed class CehbGenerator : IDocumentGenerator
{
    private readonly ITemplateSource _templateSource;
    private readonly ICapabilityNameLookup? _capabilityNames;

    public CehbGenerator(ITemplateSource templateSource, ICapabilityNameLookup? capabilityNames = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        _templateSource = templateSource;
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.ControllerEvaluatorHandbook;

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
                ?? throw new InvalidOperationException("The C/E Handbook template has no document body.");

            new CehbRegions(exercise, CapabilityNamesFor).FillAll(body);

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

        Add(values, CehbPlaceholders.ExerciseName, exercise.Name);
        Add(values, CehbPlaceholders.FormalExerciseName, exercise.Name);
        Add(values, CehbPlaceholders.CoverDate, ExerciseText.DateRange(exercise));
        Add(values, CehbPlaceholders.ExerciseDates, ExerciseText.DateRange(exercise));
        Add(values, CehbPlaceholders.ExerciseType, exercise.Type.DoctrineName());
        Add(values, CehbPlaceholders.ExerciseDuration, ExerciseText.Duration(exercise));
        Add(values, CehbPlaceholders.ExerciseLocation, exercise.Location);
        Add(values, CehbPlaceholders.ExerciseParameters, exercise.Scope);
        Add(values, CehbPlaceholders.ThreatOrHazard, exercise.ThreatOrHazard);
        Add(values, CehbPlaceholders.MissionAreas, ExerciseText.MissionAreas(exercise));
        Add(values, CehbPlaceholders.CoreCapabilities, ExerciseText.Capabilities(exercise, NameOfCapability));
        Add(values, CehbPlaceholders.Objectives, ExerciseText.Objectives(exercise));
        Add(values, CehbPlaceholders.SponsorOrganization, exercise.SponsorOrganization);
        Add(values, CehbPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, CehbPlaceholders.ProtectiveMarking, ExerciseText.HandlingMarking(exercise));
        Add(values, CehbPlaceholders.ParticipantSummary, ExerciseText.ParticipantSummary(exercise));
        Add(values, CehbPlaceholders.PointOfContact, ExerciseText.PointOfContact(exercise));
        Add(values, CehbPlaceholders.ScenarioDescription, exercise.Scenario.Background);
        Add(values, CehbPlaceholders.DetailedScenario, exercise.Scenario.DetailedNarrative);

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
