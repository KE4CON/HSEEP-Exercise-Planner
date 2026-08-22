using System.Reflection;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen.Tests;

/// <summary>
/// End-to-end generation of the After-Action Report / Improvement Plan against the real committed FEMA
/// template — the fourth document of the "enter once, generate all" set (P2), and the one that projects
/// findings and corrective actions into the trackable Improvement Plan matrix.
/// </summary>
public class AarGeneratorTests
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

    private static AarGenerator CreateGenerator()
        => new(new FileSystemTemplateSource(TestTemplates.LibraryDirectory), new StubCapabilityNames());

    private static Exercise SampleExercise()
    {
        var ema = new ParticipatingOrganization
        {
            Name = "McHenry County EMA",
            Acronym = "MCEMA",
            Level = OrganizationLevel.Local,
            Jurisdiction = "McHenry County"
        };

        var iema = new ParticipatingOrganization
        {
            Name = "Illinois Emergency Management Agency",
            Acronym = "IEMA",
            Level = OrganizationLevel.State
        };

        var director = new Participant
        {
            Name = "Alex Rivera",
            Role = ParticipantRole.ExerciseDirector,
            Title = "Exercise Director",
            OrganizationId = ema.Id,
            Email = "director@example.org",
            Phone = "815-555-0100"
        };

        var comms = new ExerciseObjective
        {
            Statement = "Establish backup communications within 30 minutes.",
            CoreCapabilityIds = [CoreCapabilityIds.OperationalCommunications]
        };

        var warning = new ExerciseObjective
        {
            Statement = "Issue a public warning within 15 minutes of the decision.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        };

        var strength = new Finding
        {
            Kind = FindingKind.Strength,
            Description = "The EOC generator started automatically and carried the full load.",
            CoreCapabilityId = CoreCapabilityIds.OperationalCommunications
        };

        var slowNet = new Finding
        {
            Kind = FindingKind.AreaForImprovement,
            Description = "The backup radio net took 45 minutes to establish.",
            CoreCapabilityId = CoreCapabilityIds.OperationalCommunications
        };

        var noCallList = new Finding
        {
            Kind = FindingKind.AreaForImprovement,
            Description = "No written call-down list existed for the radio room.",
            CoreCapabilityId = CoreCapabilityIds.OperationalCommunications
        };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.FunctionalExercise,
            Scope = "county EOC staff and their radio support",
            ThreatOrHazard = "Technological / long-duration power outage",
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            Location = "McHenry County EOC, Woodstock, IL",
            SponsorOrganization = "McHenry County Emergency Management Agency",
            Handling = HandlingMarking.ForOfficialUseOnly,
            MissionAreas = [MissionArea.Response, MissionArea.Recovery],
            Organizations = [ema, iema],
            Participants = [director],
            Objectives = [comms, warning],
            Capabilities =
            [
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.OperationalCommunications },
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning }
            ],
            Scenario = new Scenario
            {
                Background = "A derecho crosses the county and takes down the commercial power grid."
            },
            Findings = [strength, slowNet, noCallList],
            CorrectiveActions =
            [
                new CorrectiveAction
                {
                    FindingId = slowNet.Id,
                    Description = "Pre-stage a portable repeater at the EOC.",
                    ResponsibleOrganizationId = ema.Id,
                    PointOfContact = "Alex Rivera",
                    DueDate = new DateOnly(2026, 12, 31),
                    Status = CorrectiveActionStatus.InProgress
                },
                new CorrectiveAction
                {
                    FindingId = slowNet.Id,
                    Description = "Train two more operators on the backup net.",
                    ResponsibleOrganizationId = iema.Id,
                    PointOfContact = "Sam Okafor",
                    DueDate = new DateOnly(2027, 3, 1)
                },
                new CorrectiveAction
                {
                    FindingId = noCallList.Id,
                    Description = "Publish a call-down list in the EOP communications annex.",
                    ResponsibleOrganizationId = ema.Id,
                    PointOfContact = "Jordan Blake",
                    DueDate = new DateOnly(2026, 11, 15)
                }
            ]
        };
    }

    private static async Task<MemoryStream> GenerateAsync(Exercise exercise)
    {
        var output = new MemoryStream();
        await CreateGenerator().GenerateAsync(exercise, output);
        output.Position = 0;
        return output;
    }

    [Fact]
    public void The_committed_template_library_contains_the_AAR_IP()
    {
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        Assert.True(source.HasTemplate(HseepDocumentType.AfterActionReportImprovementPlan));
    }

    [Fact]
    public async Task Generating_produces_a_readable_word_document()
    {
        using var output = await GenerateAsync(SampleExercise());

        using var document = WordprocessingDocument.Open(output, isEditable: false);

        Assert.NotNull(document.MainDocumentPart);
        Assert.NotEmpty(document.MainDocumentPart!.Document.InnerText);
    }

    [Fact]
    public async Task Exercise_details_entered_once_appear_in_the_generated_AAR()
    {
        using var output = await GenerateAsync(SampleExercise());

        var text = TestTemplates.AllText(output);

        Assert.Contains("Cascading Outage 2026", text, StringComparison.Ordinal);
        Assert.Contains("Functional Exercise", text, StringComparison.Ordinal);
        Assert.Contains("September 12, 2026", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County EOC, Woodstock, IL", text, StringComparison.Ordinal);
        Assert.Contains("Response and Recovery", text, StringComparison.Ordinal);
        Assert.Contains("A derecho crosses the county", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_filled_placeholders_are_gone_from_the_output()
    {
        using var output = await GenerateAsync(SampleExercise());

        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var remaining = DocxPlaceholderFiller.FindPlaceholders(document);

        Assert.DoesNotContain(AarPlaceholders.ExerciseName, remaining);
        Assert.DoesNotContain(AarPlaceholders.FormalExerciseName, remaining);
        Assert.DoesNotContain(AarPlaceholders.ExerciseType, remaining);
        Assert.DoesNotContain(AarPlaceholders.ExerciseLocation, remaining);
        Assert.DoesNotContain(AarPlaceholders.Objectives, remaining);
        Assert.DoesNotContain(AarPlaceholders.CoreCapabilities, remaining);
        Assert.DoesNotContain(AarPlaceholders.ScenarioOverview, remaining);
        Assert.DoesNotContain(AarPlaceholders.ProtectiveMarking, remaining);
        Assert.DoesNotContain(AarPlaceholders.SponsorOrganizationBanner, remaining);
        Assert.DoesNotContain(AarPlaceholders.OrganizationOrJurisdiction, remaining);
        Assert.DoesNotContain(AarPlaceholders.DateOfExercise, remaining);

        // Performance table (objective → capability). Its "[Objective N]" slots are filled, though
        // the same wording recurs as a heading in the narrative section we deliberately leave — so
        // the capability slot, which is unique to this table, is the one that proves it was filled.
        Assert.DoesNotContain(AarPlaceholders.CapabilitySlot, remaining);

        // Improvement Plan matrix.
        Assert.DoesNotContain(AarPlaceholders.CapabilityName, remaining);
        Assert.DoesNotContain(AarPlaceholders.AreaForImprovement, remaining);
        Assert.DoesNotContain(AarPlaceholders.CorrectiveAction1, remaining);
        Assert.DoesNotContain(AarPlaceholders.CorrectiveAction2, remaining);

        // Participant appendix.
        Assert.DoesNotContain(AarPlaceholders.FederalParticipant, remaining);
    }

    [Fact]
    public async Task The_improvement_plan_matrix_projects_findings_and_corrective_actions()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        // Areas for improvement, numbered within their capability.
        Assert.Contains("1. The backup radio net took 45 minutes to establish.", text, StringComparison.Ordinal);
        Assert.Contains("2. No written call-down list existed for the radio room.", text, StringComparison.Ordinal);

        // Their corrective actions, each with owner, POC and due date.
        Assert.Contains("Pre-stage a portable repeater at the EOC.", text, StringComparison.Ordinal);
        Assert.Contains("Train two more operators on the backup net.", text, StringComparison.Ordinal);
        Assert.Contains("Publish a call-down list in the EOP communications annex.", text, StringComparison.Ordinal);
        Assert.Contains("December 31, 2026", text, StringComparison.Ordinal);
        Assert.Contains("March 1, 2027", text, StringComparison.Ordinal);
        Assert.Contains("Jordan Blake", text, StringComparison.Ordinal);
        Assert.Contains("Operational Communications", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_strength_is_not_carried_into_the_improvement_plan_matrix()
    {
        // The IP tracks areas for improvement → corrective actions; strengths are analysis, not work.
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        // The strength must never appear numbered as an improvement-plan area.
        Assert.DoesNotContain("1. The EOC generator started automatically", text, StringComparison.Ordinal);
        Assert.DoesNotContain("2. The EOC generator started automatically", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_performance_table_lists_each_objective_with_its_capability()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("Establish backup communications within 30 minutes.", text, StringComparison.Ordinal);
        Assert.Contains("Issue a public warning within 15 minutes of the decision.", text, StringComparison.Ordinal);
        Assert.Contains("Public Information and Warning", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_improvement_plan_is_addressed_to_the_sponsor_organization()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        // "This IP is developed specifically for [Organization or Jurisdiction]…"
        Assert.DoesNotContain(AarPlaceholders.OrganizationOrJurisdiction, text, StringComparison.Ordinal);
        Assert.Contains("McHenry County Emergency Management Agency", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_evaluator_narrative_prose_keeps_FEMAs_prompts_for_the_evaluator_to_write()
    {
        using var output = await GenerateAsync(SampleExercise());

        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var remaining = DocxPlaceholderFiller.FindPlaceholders(document);

        // The analysis narrative is the evaluator's own writing, deliberately left as guidance.
        Assert.Contains(AarPlaceholders.ObservationStatement, remaining);
        Assert.Contains(AarPlaceholders.RootCauseAnalysis, remaining);
    }

    [Fact]
    public async Task The_handling_marking_is_stamped_into_the_footer()
    {
        using var output = await GenerateAsync(SampleExercise());

        output.Position = 0;
        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var footerText = string.Join("\n", document.MainDocumentPart!.FooterParts.Select(f => f.Footer.InnerText));

        Assert.Contains("FOR OFFICIAL USE ONLY", footerText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_barely_started_exercise_still_generates_and_keeps_every_prompt_it_cannot_fill()
    {
        var exercise = new Exercise { Name = "Barely started", Type = ExerciseType.FunctionalExercise };
        using var output = await GenerateAsync(exercise);

        var text = TestTemplates.AllText(output);

        Assert.Contains("Barely started", text, StringComparison.Ordinal);
        Assert.Contains(AarPlaceholders.ExerciseLocation, text, StringComparison.Ordinal);

        // With no findings, the IP matrix keeps FEMA's sample prompts.
        using var document = WordprocessingDocument.Open(output, isEditable: false);
        Assert.Contains(AarPlaceholders.CorrectiveAction1, DocxPlaceholderFiller.FindPlaceholders(document));
    }

    [Fact]
    public async Task Generating_never_modifies_the_committed_template()
    {
        var path = Path.Combine(
            TestTemplates.LibraryDirectory,
            HseepTemplateLibrary.PathFor(HseepDocumentType.AfterActionReportImprovementPlan)!
                .Replace('/', Path.DirectorySeparatorChar));

        var before = File.GetLastWriteTimeUtc(path);
        var lengthBefore = new FileInfo(path).Length;

        using var output = await GenerateAsync(SampleExercise());

        Assert.Equal(before, File.GetLastWriteTimeUtc(path));
        Assert.Equal(lengthBefore, new FileInfo(path).Length);
    }

    [Fact]
    public async Task The_participant_appendix_is_grouped_by_level_and_jurisdiction()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("Illinois Emergency Management Agency (IEMA)", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County EMA (MCEMA)", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_documents_section_breaks_survive_being_regrown()
    {
        using var output = await GenerateAsync(SampleExercise());

        output.Position = 0;
        using var generated = WordprocessingDocument.Open(output, isEditable: false);
        var generatedBreaks = generated.MainDocumentPart!.Document.Descendants<SectionProperties>().Count();

        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);
        using var templateStream = source.OpenTemplate(HseepDocumentType.AfterActionReportImprovementPlan);
        using var copy = new MemoryStream();
        templateStream.CopyTo(copy);
        copy.Position = 0;
        using var template = WordprocessingDocument.Open(copy, isEditable: false);
        var templateBreaks = template.MainDocumentPart!.Document.Descendants<SectionProperties>().Count();

        Assert.Equal(templateBreaks, generatedBreaks);
    }

    [Fact]
    public void Every_placeholder_constant_we_declare_really_exists_in_FEMAs_template()
    {
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        using var stream = source.OpenTemplate(HseepDocumentType.AfterActionReportImprovementPlan);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document).ToHashSet(StringComparer.Ordinal);

        var declared = typeof(AarPlaceholders)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (Name: f.Name, Value: (string)f.GetRawConstantValue()!))
            .ToList();

        var missing = declared.Where(d => !actual.Contains(d.Value)).Select(d => d.Name).ToList();

        Assert.Empty(missing);
    }

    [Fact]
    public void Every_placeholder_in_FEMAs_template_is_accounted_for_by_a_constant()
    {
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        using var stream = source.OpenTemplate(HseepDocumentType.AfterActionReportImprovementPlan);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document);

        var declared = typeof(AarPlaceholders)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToHashSet(StringComparer.Ordinal);

        var undeclared = actual.Where(p => !declared.Contains(p)).ToList();

        Assert.Empty(undeclared);
    }
}
