using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Participant Feedback Form by filling FEMA's official template from an exercise.
/// </summary>
/// <remarks>
/// This is the lightest generator in the set: the feedback form is completed by the participant, so
/// there is almost nothing to fill from the model. We stamp the identity header — which exercise, whose
/// — and leave every response field as FEMA's prompt for the participant to complete (D9).
/// </remarks>
public sealed class FeedbackFormGenerator : IDocumentGenerator
{
    private readonly ITemplateSource _templateSource;

    public FeedbackFormGenerator(ITemplateSource templateSource)
    {
        ArgumentNullException.ThrowIfNull(templateSource);
        _templateSource = templateSource;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.ParticipantFeedbackForm;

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
            DocxPlaceholderFiller.Fill(document, BuildValues(exercise));
            document.Save();
        }

        working.Position = 0;
        await working.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The identity header values; response fields keep FEMA's prompts.</summary>
    public IReadOnlyDictionary<string, string> BuildValues(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        Add(values, FeedbackFormPlaceholders.ExerciseName, exercise.Name);
        Add(values, FeedbackFormPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, FeedbackFormPlaceholders.JurisdictionOrOrganization, exercise.SponsorOrganization);

        return values;
    }

    private static void Add(Dictionary<string, string> values, string placeholder, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values[placeholder] = value;
        }
    }
}
