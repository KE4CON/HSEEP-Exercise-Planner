using System.Collections.Frozen;
using ExercisePlanner.DocGen;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>
/// One document in an exercise's plan: which document, how strongly the exercise type calls for it,
/// whether it is required for this exercise's complexity, and whether the app can generate it yet.
/// </summary>
public sealed record DocumentPlanItem(
    HseepDocumentType Type,
    DocumentRequirement Requirement,
    bool IsRequired,
    bool IsSupported);

/// <summary>A document the service produced, and where it was written.</summary>
public sealed record GeneratedDocument(HseepDocumentType Type, string Path);

/// <summary>
/// Orchestrates document generation: works out which HSEEP documents an exercise needs, and produces
/// the ones the app can generate today from the single <see cref="Exercise"/> model.
/// </summary>
/// <remarks>
/// <para>
/// This is the seam the UI calls — it never touches a generator directly. The service owns the set of
/// generators, wires each one to the template library and the capability catalog, and maps the
/// document matrix (<see cref="HseepDocumentSet"/>) onto what is actually implemented.
/// </para>
/// <para>
/// Not every document in the matrix has a generator yet: the EEGs, Extent of Play Agreement,
/// Facilitator Guide and Participant Feedback Form are still to come. Those surface through
/// <see cref="PlanFor"/> with <see cref="DocumentPlanItem.IsSupported"/> <c>false</c> rather than being
/// hidden, so the UI can show a planner the whole required set and mark what it cannot produce yet.
/// </para>
/// </remarks>
public sealed class DocumentService
{
    private readonly FrozenDictionary<HseepDocumentType, IDocumentGenerator> _generators;

    /// <summary>
    /// Creates the service over a template source (for the Word documents) and the capability catalog
    /// (to resolve capability ids to their official names in the output).
    /// </summary>
    public DocumentService(ITemplateSource templateSource, CoreCapabilityCatalog? catalog = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        var names = new CatalogCapabilityNames(catalog ?? CoreCapabilityCatalog.Default);

        IDocumentGenerator[] generators =
        [
            new SitManGenerator(templateSource, names),
            new ExPlanGenerator(templateSource, names),
            new CehbGenerator(templateSource, names),
            new AarGenerator(templateSource, names),
            new MselGenerator(names),
            new XpaGenerator(templateSource, names),
            new FacilitatorGuideGenerator(templateSource, names),
            new FeedbackFormGenerator(templateSource),
            new EegGenerator(templateSource, names)
        ];

        _generators = generators.ToFrozenDictionary(g => g.DocumentType);
    }

    /// <summary>The document types the app can generate today.</summary>
    public IReadOnlyCollection<HseepDocumentType> SupportedDocuments => _generators.Keys;

    /// <summary>True when the app has a generator for <paramref name="type"/>.</summary>
    public bool CanGenerate(HseepDocumentType type) => _generators.ContainsKey(type);

    /// <summary>
    /// The document plan for <paramref name="exercise"/>: every document its type can produce, each
    /// tagged with how strongly it is called for, whether it is required here, and whether the app can
    /// generate it yet.
    /// </summary>
    public IReadOnlyList<DocumentPlanItem> PlanFor(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        return
        [
            .. HseepDocumentSet.ApplicableTo(exercise.Type).Select(type => new DocumentPlanItem(
                type,
                HseepDocumentSet.RequirementFor(type, exercise.Type),
                HseepDocumentSet.IsRequired(type, exercise.Type, exercise.IsComplex),
                CanGenerate(type)))
        ];
    }

    /// <summary>Generates one document to <paramref name="output"/>.</summary>
    /// <exception cref="NotSupportedException">There is no generator for <paramref name="type"/> yet.</exception>
    public async Task GenerateAsync(
        Exercise exercise,
        HseepDocumentType type,
        Stream output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(output);

        if (!_generators.TryGetValue(type, out var generator))
        {
            throw new NotSupportedException(
                $"No generator is available for {type} yet. Check {nameof(CanGenerate)} first.");
        }

        await generator.GenerateAsync(exercise, output, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Generates the documents for <paramref name="exercise"/> into <paramref name="directory"/>, one
    /// file each. By default only the required documents the app can generate are produced; set
    /// <paramref name="includeOptional"/> to also produce the optional ones.
    /// </summary>
    /// <returns>What was written, in document-set order. Unsupported documents are skipped silently —
    /// callers that need to warn about them should read <see cref="PlanFor"/>.</returns>
    public async Task<IReadOnlyList<GeneratedDocument>> GenerateToDirectoryAsync(
        Exercise exercise,
        string directory,
        bool includeOptional = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);

        Directory.CreateDirectory(directory);

        var written = new List<GeneratedDocument>();

        foreach (var item in PlanFor(exercise))
        {
            if (!item.IsSupported || (!item.IsRequired && !includeOptional))
            {
                continue;
            }

            var path = Path.Combine(directory, SuggestedFileName(exercise, item.Type));

            await using (var file = File.Create(path))
            {
                await GenerateAsync(exercise, item.Type, file, cancellationToken).ConfigureAwait(false);
            }

            written.Add(new GeneratedDocument(item.Type, path));
        }

        return written;
    }

    /// <summary>
    /// The file extension the document is written as — the MSEL is a spreadsheet, and the EEGs are a
    /// set of guides packaged as a zip.
    /// </summary>
    public static string FileExtension(HseepDocumentType type) => type switch
    {
        HseepDocumentType.MasterScenarioEventsList => ".xlsx",
        HseepDocumentType.ExerciseEvaluationGuides => ".zip",
        _ => ".docx"
    };

    /// <summary>A suggested file name, e.g. "Cascading Outage 2026 - SitMan.docx".</summary>
    public string SuggestedFileName(Exercise exercise, HseepDocumentType type)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var baseName = string.IsNullOrWhiteSpace(exercise.Name) ? "Exercise" : Sanitize(exercise.Name);
        return $"{baseName} - {ShortLabel(type)}{FileExtension(type)}";
    }

    /// <summary>A short human label for a document type, used in file names.</summary>
    public static string ShortLabel(HseepDocumentType type) => type switch
    {
        HseepDocumentType.SituationManual => "SitMan",
        HseepDocumentType.ExercisePlan => "ExPlan",
        HseepDocumentType.ControllerEvaluatorHandbook => "C-E Handbook",
        HseepDocumentType.MasterScenarioEventsList => "MSEL",
        HseepDocumentType.ExerciseEvaluationGuides => "EEGs",
        HseepDocumentType.ExtentOfPlayAgreement => "Extent of Play",
        HseepDocumentType.FacilitatorGuide => "Facilitator Guide",
        HseepDocumentType.ParticipantFeedbackForm => "Participant Feedback",
        HseepDocumentType.AfterActionReportImprovementPlan => "AAR-IP",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown document type.")
    };

    private static string Sanitize(string name)
    {
        var cleaned = string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
        return cleaned.Trim();
    }

    /// <summary>Adapts the capability catalog to the name lookup the generators ask for.</summary>
    private sealed class CatalogCapabilityNames(CoreCapabilityCatalog catalog) : ICapabilityNameLookup
    {
        public string? NameFor(string coreCapabilityId) => catalog.Find(coreCapabilityId)?.Name;
    }
}
