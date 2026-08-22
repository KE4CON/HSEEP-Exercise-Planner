using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Extent of Play Agreement (XPA) by filling FEMA's official template from an exercise.
/// </summary>
/// <remarks>
/// The XPA is negotiated per participating organization, so a generated copy fills the shared exercise
/// content — identity, description, objectives, scenario overview, participant list — and leaves the
/// per-agreement specifics (which organization this copy is for, each participant's expected level of
/// play) as FEMA's prompts for the signing parties to complete (D9).
/// </remarks>
public sealed class XpaGenerator : IDocumentGenerator
{
    private readonly ITemplateSource _templateSource;
    private readonly ICapabilityNameLookup? _capabilityNames;

    public XpaGenerator(ITemplateSource templateSource, ICapabilityNameLookup? capabilityNames = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        _templateSource = templateSource;
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.ExtentOfPlayAgreement;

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
                ?? throw new InvalidOperationException("The XPA template has no document body.");

            new XpaRegions(exercise, CapabilityNamesFor).FillAll(body);

            DocxPlaceholderFiller.Fill(document, BuildValues(exercise));
            document.Save();
        }

        working.Position = 0;
        await working.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The single-value map; per-agreement specifics keep FEMA's prompts.</summary>
    public IReadOnlyDictionary<string, string> BuildValues(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        Add(values, XpaPlaceholders.ExerciseName, exercise.Name);
        Add(values, XpaPlaceholders.CoverDate, ExerciseText.DateRange(exercise));
        Add(values, XpaPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, XpaPlaceholders.SponsoringOrganization, exercise.SponsorOrganization);
        Add(values, XpaPlaceholders.ExerciseDescription, exercise.Purpose ?? exercise.Scope);
        Add(values, XpaPlaceholders.PlanPolicyProcedure, exercise.RelevantPlans);
        Add(values, XpaPlaceholders.ScenarioOverview, exercise.Scenario.Background);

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
