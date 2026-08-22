using System.IO.Compression;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Exercise Evaluation Guides — one FEMA EEG per capability the exercise carries —
/// packaged as a single <c>.zip</c>.
/// </summary>
/// <remarks>
/// <para>
/// Unlike the other documents, the EEGs are a <em>set</em>: one guide per capability, each from a
/// different FEMA template chosen by mission area (see <see cref="EegTemplateLibrary"/>). The set is
/// returned as a zip so the one-document-one-stream shape the rest of the pipeline uses still holds.
/// </para>
/// <para>
/// Each guide is filled from the exercise's own capability definitions: the identity header, the
/// exercise objective, and the capability's targets and critical tasks — both in the page-1 definition
/// section (filled positionally, since FEMA uses one generic prompt per slot there) and in the rating
/// table (filled by the numbered back-references). The rating values, source references, venue and
/// evaluator details are left as FEMA's prompts for the evaluator to complete during play (D9).
/// </para>
/// </remarks>
public sealed class EegGenerator : IDocumentGenerator
{
    private static readonly Regex TargetHeading = new(
        @"Organizational Capability Target (\d+):",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    private readonly ITemplateSource _templateSource;
    private readonly ICapabilityNameLookup? _capabilityNames;

    public EegGenerator(ITemplateSource templateSource, ICapabilityNameLookup? capabilityNames = null)
    {
        ArgumentNullException.ThrowIfNull(templateSource);

        _templateSource = templateSource;
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.ExerciseEvaluationGuides;

    public async Task GenerateAsync(
        Exercise exercise,
        Stream output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(output);

        using var zipBuffer = new MemoryStream();

        using (var archive = new ZipArchive(zipBuffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            var usedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var capability in exercise.Capabilities)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var missionArea = EegTemplateLibrary.ResolveMissionArea(
                    capability.CoreCapabilityId, exercise.MissionAreas);

                if (missionArea is not { } area)
                {
                    continue;
                }

                var relativePath = EegTemplateLibrary.PathFor(area, capability.CoreCapabilityId);
                if (relativePath is null || !_templateSource.HasTemplate(relativePath))
                {
                    continue;
                }

                var filled = BuildGuide(exercise, capability, relativePath, cancellationToken);

                var entryName = UniqueEntryName(usedNames, capability, area);
                var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);

                await using var entryStream = entry.Open();
                filled.Position = 0;
                await filled.CopyToAsync(entryStream, cancellationToken).ConfigureAwait(false);
            }
        }

        zipBuffer.Position = 0;
        await zipBuffer.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
    }

    private MemoryStream BuildGuide(
        Exercise exercise,
        ExerciseCapability capability,
        string relativePath,
        CancellationToken cancellationToken)
    {
        var working = new MemoryStream();

        using (var template = _templateSource.OpenTemplate(relativePath))
        {
            template.CopyTo(working);
        }

        working.Position = 0;

        using (var document = WordprocessingDocument.Open(working, isEditable: true))
        {
            var body = document.MainDocumentPart?.Document.Body
                ?? throw new InvalidOperationException($"The EEG template '{relativePath}' has no document body.");

            FillTargetDefinitions(body, capability);
            DocxPlaceholderFiller.Fill(document, BuildValues(exercise, capability));
            document.Save();
        }

        return working;
    }

    /// <summary>
    /// Fills the page-1 target-definition blocks. FEMA uses one generic prompt per slot there, so the
    /// blocks are distinguished by their "Organizational Capability Target N:" headings and filled in
    /// document order.
    /// </summary>
    private static void FillTargetDefinitions(Body body, ExerciseCapability capability)
    {
        var targets = capability.Targets;
        var currentTarget = -1;
        var currentTask = 0;

        foreach (var paragraph in body.Descendants<Paragraph>())
        {
            var text = DocxPlaceholderFiller.ParagraphText(paragraph);

            var heading = TargetHeading.Match(text);
            if (heading.Success)
            {
                currentTarget = int.Parse(heading.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture) - 1;
                currentTask = 0;

                if (currentTarget >= 0 && currentTarget < targets.Count)
                {
                    DocxPlaceholderFiller.Fill(paragraph, new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                        [EegPlaceholders.CustomizedTarget] = targets[currentTarget].Description
                    });
                }

                continue;
            }

            if (currentTarget >= 0 && currentTarget < targets.Count &&
                text.TrimStart().StartsWith("Critical Task:", StringComparison.Ordinal))
            {
                var tasks = targets[currentTarget].CriticalTasks;
                if (currentTask < tasks.Count)
                {
                    var description = tasks[currentTask].Description;
                    DocxPlaceholderFiller.Fill(paragraph, new Dictionary<string, string>(StringComparer.Ordinal)
                    {
                        [EegPlaceholders.CriticalTaskFirst] = description,
                        [EegPlaceholders.CriticalTask] = description
                    });
                }

                currentTask++;
            }
        }
    }

    /// <summary>The single-value map: identity, objective, and the numbered rating-table references.</summary>
    public IReadOnlyDictionary<string, string> BuildValues(Exercise exercise, ExerciseCapability capability)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(capability);

        var values = new Dictionary<string, string>(StringComparer.Ordinal);

        Add(values, EegPlaceholders.ExerciseName, exercise.Name);
        Add(values, EegPlaceholders.ExerciseNameBanner, exercise.Name);
        Add(values, EegPlaceholders.ExerciseDate, ExerciseText.DateRange(exercise));
        Add(values, EegPlaceholders.JurisdictionOrOrganization, exercise.SponsorOrganization);
        Add(values, EegPlaceholders.SponsorOrganizationBanner, exercise.SponsorOrganization);
        Add(values, EegPlaceholders.ProtectiveMarking, ExerciseText.HandlingMarking(exercise));
        Add(values, EegPlaceholders.ExerciseObjective, ObjectiveFor(exercise, capability.CoreCapabilityId));

        var targets = capability.Targets;
        string[] targetSlots = [EegPlaceholders.RatingTarget1, EegPlaceholders.RatingTarget2, EegPlaceholders.RatingTarget3];
        string[] taskSlots = [EegPlaceholders.RatingTasks1, EegPlaceholders.RatingTasks2, EegPlaceholders.RatingTasks3];

        for (var i = 0; i < targets.Count && i < targetSlots.Length; i++)
        {
            Add(values, targetSlots[i], targets[i].Description);
            Add(values, taskSlots[i], string.Join("\n", targets[i].CriticalTasks.Select(t => t.Description)));
        }

        return values;
    }

    private static string? ObjectiveFor(Exercise exercise, string coreCapabilityId)
    {
        // Prefer an evaluation guide authored for this capability; otherwise the first objective that
        // maps to it.
        var guide = exercise.EvaluationGuides.FirstOrDefault(g => g.CoreCapabilityId == coreCapabilityId);
        if (guide is not null &&
            exercise.Objectives.FirstOrDefault(o => o.Id == guide.ObjectiveId) is { } mapped)
        {
            return mapped.Statement;
        }

        return exercise.Objectives
            .FirstOrDefault(o => o.CoreCapabilityIds.Contains(coreCapabilityId))?.Statement;
    }

    private string UniqueEntryName(
        HashSet<string> used,
        ExerciseCapability capability,
        MissionArea missionArea)
    {
        var name = _capabilityNames?.NameFor(capability.CoreCapabilityId) ?? capability.CoreCapabilityId;
        var baseName = $"EEG - {Sanitize(name)} ({missionArea})";
        var candidate = baseName + ".docx";

        var counter = 2;
        while (!used.Add(candidate))
        {
            candidate = $"{baseName} ({counter}).docx";
            counter++;
        }

        return candidate;
    }

    private static string Sanitize(string name)
        => string.Concat(name.Select(c => Path.GetInvalidFileNameChars().Contains(c) ? '_' : c)).Trim();

    private static void Add(Dictionary<string, string> values, string placeholder, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            values[placeholder] = value;
        }
    }
}
