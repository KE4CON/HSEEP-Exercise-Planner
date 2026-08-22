using System.IO.Compression;
using System.Reflection;
using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen.Tests;

/// <summary>
/// Generation of the Exercise Evaluation Guides — one FEMA EEG per capability, chosen by mission area
/// and packaged as a zip. Completes the HSEEP document set.
/// </summary>
public class EegGeneratorTests
{
    private sealed class StubCapabilityNames : ICapabilityNameLookup
    {
        public string? NameFor(string coreCapabilityId) => coreCapabilityId switch
        {
            CoreCapabilityIds.OperationalCommunications => "Operational Communications",
            CoreCapabilityIds.PublicInformationAndWarning => "Public Information and Warning",
            _ => null
        };
    }

    private static EegGenerator CreateGenerator()
        => new(new FileSystemTemplateSource(TestTemplates.LibraryDirectory), new StubCapabilityNames());

    private static readonly Guid CommsObjectiveId = Guid.NewGuid();

    private static Exercise SampleExercise()
    {
        var backupTask = new CriticalTask { Description = "Establish the backup radio net within 30 minutes." };
        var confirmTask = new CriticalTask { Description = "Confirm contact with every participating agency." };
        var warnTask = new CriticalTask { Description = "Issue the public warning over available channels." };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.FunctionalExercise,
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            SponsorOrganization = "McHenry County Emergency Management Agency",
            Handling = HandlingMarking.ForOfficialUseOnly,
            MissionAreas = [MissionArea.Response, MissionArea.Recovery],
            Objectives =
            [
                new ExerciseObjective
                {
                    Id = CommsObjectiveId,
                    Statement = "Establish backup communications within 30 minutes.",
                    CoreCapabilityIds = [CoreCapabilityIds.OperationalCommunications]
                },
                new ExerciseObjective
                {
                    Statement = "Issue a public warning within 15 minutes of the decision.",
                    CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
                }
            ],
            Capabilities =
            [
                new ExerciseCapability
                {
                    CoreCapabilityId = CoreCapabilityIds.OperationalCommunications,
                    Targets =
                    [
                        new CapabilityTarget
                        {
                            Description = "Maintain communications with all agencies for the outage.",
                            CriticalTasks = [backupTask, confirmTask]
                        }
                    ]
                },
                new ExerciseCapability
                {
                    CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning,
                    Targets =
                    [
                        new CapabilityTarget
                        {
                            Description = "Warn the affected public within 15 minutes.",
                            CriticalTasks = [warnTask]
                        }
                    ]
                }
            ]
        };
    }

    private static async Task<List<(string Name, string Text)>> GenerateGuidesAsync(Exercise exercise)
    {
        using var output = new MemoryStream();
        await CreateGenerator().GenerateAsync(exercise, output);

        output.Position = 0;
        using var archive = new ZipArchive(output, ZipArchiveMode.Read);

        var guides = new List<(string, string)>();
        foreach (var entry in archive.Entries)
        {
            using var entryStream = entry.Open();
            using var buffer = new MemoryStream();
            entryStream.CopyTo(buffer);
            buffer.Position = 0;
            guides.Add((entry.Name, TestTemplates.AllText(buffer)));
        }

        return guides;
    }

    [Fact]
    public void The_library_has_an_EEG_for_every_mission_area_capability_pair_it_maps()
    {
        // Every mapped path resolves to a file that actually ships in the library.
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        Assert.Equal(48, EegTemplateLibrary.AvailablePairs.Count);
        foreach (var (missionArea, capabilityId) in EegTemplateLibrary.AvailablePairs)
        {
            var path = EegTemplateLibrary.PathFor(missionArea, capabilityId);
            Assert.NotNull(path);
            Assert.True(source.HasTemplate(path!), $"Missing EEG file for {missionArea}/{capabilityId}: {path}");
        }
    }

    [Fact]
    public void Every_catalog_capability_has_at_least_one_EEG()
    {
        // All 32 core capabilities must be evaluable — each maps to a guide in at least one area.
        var mapped = EegTemplateLibrary.AvailablePairs.Select(p => p.CoreCapabilityId).ToHashSet(StringComparer.Ordinal);

        foreach (var id in CoreCapabilityIds.All)
        {
            Assert.Contains(id, mapped);
        }
    }

    [Fact]
    public async Task One_guide_is_produced_per_capability_named_for_the_capability_and_area()
    {
        var guides = await GenerateGuidesAsync(SampleExercise());

        Assert.Equal(2, guides.Count);

        // The exercise is Response/Recovery; both capabilities are evaluated under Response.
        Assert.Contains(guides, g => g.Name == "EEG - Operational Communications (Response).docx");
        Assert.Contains(guides, g => g.Name == "EEG - Public Information and Warning (Response).docx");
    }

    [Fact]
    public async Task A_guide_carries_the_identity_objective_targets_and_critical_tasks()
    {
        var guides = await GenerateGuidesAsync(SampleExercise());
        var comms = guides.Single(g => g.Name.Contains("Operational Communications", StringComparison.Ordinal)).Text;

        // Identity + objective.
        Assert.Contains("Cascading Outage 2026", comms, StringComparison.Ordinal);
        Assert.Contains("September 12, 2026", comms, StringComparison.Ordinal);
        Assert.Contains("Establish backup communications within 30 minutes.", comms, StringComparison.Ordinal);

        // The capability's target and its critical tasks (page-1 definition section).
        Assert.Contains("Maintain communications with all agencies for the outage.", comms, StringComparison.Ordinal);
        Assert.Contains("Establish the backup radio net within 30 minutes.", comms, StringComparison.Ordinal);
        Assert.Contains("Confirm contact with every participating agency.", comms, StringComparison.Ordinal);

        // The right objective went to the right capability's guide.
        var warning = guides.Single(g => g.Name.Contains("Public Information", StringComparison.Ordinal)).Text;
        Assert.Contains("Issue a public warning within 15 minutes of the decision.", warning, StringComparison.Ordinal);
        Assert.DoesNotContain("Establish backup communications within 30 minutes.", warning, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unfilled_target_slots_and_evaluator_fields_keep_FEMAs_prompts()
    {
        // Only one target is authored, so the template's second and third target slots — and the
        // evaluator's own rating fields — stay as prompts.
        var guides = await GenerateGuidesAsync(SampleExercise());
        var comms = guides.Single(g => g.Name.Contains("Operational Communications", StringComparison.Ordinal)).Text;

        Assert.Contains(EegPlaceholders.RatingTarget2, comms, StringComparison.Ordinal);
        Assert.Contains(EegPlaceholders.TargetRating, comms, StringComparison.Ordinal);
        Assert.Contains(EegPlaceholders.VenueName, comms, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_exercise_with_no_capabilities_produces_an_empty_but_valid_zip()
    {
        var exercise = new Exercise { Name = "Barely started", Type = ExerciseType.FunctionalExercise };
        using var output = new MemoryStream();
        await CreateGenerator().GenerateAsync(exercise, output);

        output.Position = 0;
        using var archive = new ZipArchive(output, ZipArchiveMode.Read);
        Assert.Empty(archive.Entries);
    }

    [Fact]
    public async Task A_capability_with_no_declared_mission_area_still_resolves_a_guide()
    {
        // The exercise declares no mission areas; the generator falls back to any area with a guide.
        var exercise = SampleExercise() with { MissionAreas = [] };
        var guides = await GenerateGuidesAsync(exercise);

        Assert.Equal(2, guides.Count);
        Assert.All(guides, g => Assert.StartsWith("EEG - ", g.Name, StringComparison.Ordinal));
    }

    [Fact]
    public void Every_placeholder_constant_matches_a_sample_EEG_template_and_vice_versa()
    {
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);
        var path = EegTemplateLibrary.PathFor(MissionArea.Response, CoreCapabilityIds.OperationalCommunications)!;

        using var stream = source.OpenTemplate(path);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document).ToHashSet(StringComparer.Ordinal);

        var declared = typeof(EegPlaceholders)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Empty(actual.Where(p => !declared.Contains(p)));
        Assert.Empty(declared.Where(p => !actual.Contains(p)));
    }
}
