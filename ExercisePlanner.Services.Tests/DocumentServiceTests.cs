using ExercisePlanner.DocGen;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services.Tests;

/// <summary>
/// The document-orchestration seam: given an exercise, work out its document set and produce the ones
/// the app can generate today from the single model.
/// </summary>
public class DocumentServiceTests
{
    private static DocumentService CreateService()
        => new(new FileSystemTemplateSource(TemplateLibrary.Directory));

    /// <summary>A minimal complex tabletop, so the plan includes the SitMan (discussion-based).</summary>
    private static Exercise ComplexTabletop() => new()
    {
        Name = "Tabletop: Winter Storm",
        Type = ExerciseType.TabletopExercise,
        IsComplex = true
    };

    [Fact]
    public void The_service_supports_exactly_the_five_implemented_documents()
    {
        var service = CreateService();

        Assert.Contains(HseepDocumentType.SituationManual, service.SupportedDocuments);
        Assert.Contains(HseepDocumentType.ExercisePlan, service.SupportedDocuments);
        Assert.Contains(HseepDocumentType.ControllerEvaluatorHandbook, service.SupportedDocuments);
        Assert.Contains(HseepDocumentType.MasterScenarioEventsList, service.SupportedDocuments);
        Assert.Contains(HseepDocumentType.AfterActionReportImprovementPlan, service.SupportedDocuments);

        // Not implemented yet.
        Assert.False(service.CanGenerate(HseepDocumentType.ExerciseEvaluationGuides));
        Assert.False(service.CanGenerate(HseepDocumentType.ExtentOfPlayAgreement));
        Assert.False(service.CanGenerate(HseepDocumentType.FacilitatorGuide));
        Assert.False(service.CanGenerate(HseepDocumentType.ParticipantFeedbackForm));
    }

    [Fact]
    public void The_plan_for_a_functional_exercise_marks_required_and_supported_documents()
    {
        var service = CreateService();
        var plan = service.PlanFor(SampleExercise.FullyPopulated()); // complex Functional Exercise

        DocumentPlanItem Item(HseepDocumentType type) => plan.Single(i => i.Type == type);

        // Operations-based: the SitMan is not part of this exercise's set at all.
        Assert.DoesNotContain(plan, i => i.Type == HseepDocumentType.SituationManual);

        // Required and generatable today.
        foreach (var type in new[]
        {
            HseepDocumentType.ExercisePlan,
            HseepDocumentType.ControllerEvaluatorHandbook,
            HseepDocumentType.MasterScenarioEventsList,
            HseepDocumentType.AfterActionReportImprovementPlan
        })
        {
            Assert.True(Item(type).IsRequired);
            Assert.True(Item(type).IsSupported);
        }

        // Required by doctrine, but no generator yet — surfaced, not hidden.
        foreach (var type in new[]
        {
            HseepDocumentType.ExerciseEvaluationGuides,
            HseepDocumentType.ExtentOfPlayAgreement,
            HseepDocumentType.ParticipantFeedbackForm
        })
        {
            Assert.True(Item(type).IsRequired);
            Assert.False(Item(type).IsSupported);
        }
    }

    [Fact]
    public void A_complex_tabletop_includes_the_SitMan_in_its_plan()
    {
        var service = CreateService();
        var plan = service.PlanFor(ComplexTabletop());

        var sitMan = plan.SingleOrDefault(i => i.Type == HseepDocumentType.SituationManual);
        Assert.NotNull(sitMan);
        Assert.True(sitMan!.IsRequired);
        Assert.True(sitMan.IsSupported);
    }

    [Fact]
    public async Task Generating_a_supported_document_writes_a_real_package()
    {
        var service = CreateService();

        using var output = new MemoryStream();
        await service.GenerateAsync(ComplexTabletop(), HseepDocumentType.SituationManual, output);

        Assert.True(output.Length > 0);
        Assert.True(IsZipPackage(output.ToArray()));
    }

    [Fact]
    public async Task Generating_an_unsupported_document_throws()
    {
        var service = CreateService();

        using var output = new MemoryStream();

        await Assert.ThrowsAsync<NotSupportedException>(() =>
            service.GenerateAsync(ComplexTabletop(), HseepDocumentType.ExerciseEvaluationGuides, output));
    }

    [Fact]
    public async Task Generating_to_a_directory_writes_the_required_supported_documents()
    {
        var service = CreateService();
        var directory = CreateTempDirectory();

        try
        {
            var written = await service.GenerateToDirectoryAsync(SampleExercise.FullyPopulated(), directory);

            var types = written.Select(w => w.Type).ToList();
            Assert.Equal(
                new[]
                {
                    HseepDocumentType.ExercisePlan,
                    HseepDocumentType.ControllerEvaluatorHandbook,
                    HseepDocumentType.MasterScenarioEventsList,
                    HseepDocumentType.AfterActionReportImprovementPlan
                },
                types);

            // Every reported file exists, is non-empty, and is a real package.
            foreach (var document in written)
            {
                Assert.True(File.Exists(document.Path));
                Assert.True(new FileInfo(document.Path).Length > 0);
                Assert.True(IsZipPackage(await File.ReadAllBytesAsync(document.Path)));
            }

            // The MSEL is a spreadsheet; the rest are Word documents.
            Assert.EndsWith(".xlsx", written.Single(w => w.Type == HseepDocumentType.MasterScenarioEventsList).Path,
                StringComparison.Ordinal);
            Assert.EndsWith(".docx", written.Single(w => w.Type == HseepDocumentType.ExercisePlan).Path,
                StringComparison.Ordinal);

            // Unsupported required documents are not written.
            Assert.DoesNotContain(written, w => w.Type == HseepDocumentType.ExerciseEvaluationGuides);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public async Task Optional_documents_are_written_only_when_asked_for()
    {
        // A complex tabletop's ExPlan is Optional; it should appear only with includeOptional.
        var service = CreateService();
        var exercise = ComplexTabletop();

        var withoutDirectory = CreateTempDirectory();
        var withDirectory = CreateTempDirectory();

        try
        {
            var without = await service.GenerateToDirectoryAsync(exercise, withoutDirectory);
            var with = await service.GenerateToDirectoryAsync(exercise, withDirectory, includeOptional: true);

            Assert.DoesNotContain(without, w => w.Type == HseepDocumentType.ExercisePlan);
            Assert.Contains(with, w => w.Type == HseepDocumentType.ExercisePlan);
        }
        finally
        {
            Directory.Delete(withoutDirectory, recursive: true);
            Directory.Delete(withDirectory, recursive: true);
        }
    }

    [Fact]
    public void Suggested_file_names_use_the_exercise_name_and_the_right_extension()
    {
        var service = CreateService();
        var exercise = ComplexTabletop();

        Assert.Equal("Tabletop_ Winter Storm - SitMan.docx",
            service.SuggestedFileName(exercise, HseepDocumentType.SituationManual));
        Assert.Equal("Tabletop_ Winter Storm - MSEL.xlsx",
            service.SuggestedFileName(exercise, HseepDocumentType.MasterScenarioEventsList));

        Assert.Equal(".xlsx", DocumentService.FileExtension(HseepDocumentType.MasterScenarioEventsList));
        Assert.Equal(".docx", DocumentService.FileExtension(HseepDocumentType.ExercisePlan));
    }

    // ".docx"/".xlsx" are ZIP packages: the first two bytes are "PK".
    private static bool IsZipPackage(byte[] bytes)
        => bytes.Length >= 2 && bytes[0] == (byte)'P' && bytes[1] == (byte)'K';

    private static string CreateTempDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), "hseep-doc-service-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(path);
        return path;
    }
}
