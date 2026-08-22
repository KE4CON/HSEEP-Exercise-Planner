using System.Reflection;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen.Tests;

/// <summary>
/// End-to-end generation of the Controller/Evaluator Handbook against the real committed FEMA
/// template — the third document of the "enter once, generate all" set (P2).
/// </summary>
public class CehbGeneratorTests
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

    private static CehbGenerator CreateGenerator()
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

        var controller = new Participant
        {
            Name = "Sam Okafor",
            Role = ParticipantRole.Controller,
            OrganizationId = iema.Id,
            Email = "controller@example.org",
            Phone = "815-555-0111",
            ExercisePosition = "Lead Controller",
            AssignedVenue = "County EOC"
        };

        var evaluator = new Participant
        {
            Name = "Jordan Blake",
            Role = ParticipantRole.Evaluator,
            OrganizationId = ema.Id,
            Email = "evaluator@example.org",
            Phone = "815-555-0122",
            ExercisePosition = "Communications Evaluator",
            AssignedVenue = "Radio Room"
        };

        var simulator = new Participant
        {
            Name = "Robin Vance",
            Role = ParticipantRole.Simulator,
            OrganizationId = iema.Id,
            Email = "simcell@example.org",
            Phone = "815-555-0133"
        };

        var player = new Participant
        {
            Name = "Casey Nolan",
            Role = ParticipantRole.Player,
            OrganizationId = ema.Id
        };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.FullScaleExercise,
            IsComplex = true,
            Scope = "county EOC staff and their radio support",
            ThreatOrHazard = "Technological / long-duration power outage",
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            Location = "McHenry County EOC, Woodstock, IL",
            SponsorOrganization = "McHenry County Emergency Management Agency",
            Handling = HandlingMarking.ForOfficialUseOnly,
            MissionAreas = [MissionArea.Response, MissionArea.Recovery],
            Organizations = [ema, iema],
            Participants = [director, controller, evaluator, simulator, player],
            Acronyms = [new AcronymEntry { Acronym = "EOC", Term = "Emergency Operations Center" }],
            Objectives =
            [
                new ExerciseObjective
                {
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
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.OperationalCommunications },
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning }
            ],
            Scenario = new Scenario
            {
                Background = "A derecho crosses the county and takes down the commercial power grid.",
                DetailedNarrative = "At 0900 a derecho with 90 mph winds downs the main transmission line "
                    + "feeding the northern half of the county; two substations trip offline."
            }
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
    public void The_committed_template_library_contains_the_CE_Handbook()
    {
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        Assert.True(source.HasTemplate(HseepDocumentType.ControllerEvaluatorHandbook));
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
    public async Task Exercise_details_entered_once_appear_in_the_generated_handbook()
    {
        var exercise = SampleExercise();
        using var output = await GenerateAsync(exercise);

        var text = TestTemplates.AllText(output);

        Assert.Contains("Cascading Outage 2026", text, StringComparison.Ordinal);
        Assert.Contains("Full-Scale Exercise", text, StringComparison.Ordinal);
        Assert.Contains("September 12, 2026", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County EOC, Woodstock, IL", text, StringComparison.Ordinal);
        Assert.Contains("county EOC staff and their radio support", text, StringComparison.Ordinal);
        Assert.Contains("Response and Recovery", text, StringComparison.Ordinal);
        Assert.Contains("Establish backup communications within 30 minutes.", text, StringComparison.Ordinal);
        Assert.Contains("Operational Communications", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_filled_placeholders_are_gone_from_the_output()
    {
        using var output = await GenerateAsync(SampleExercise());

        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var remaining = DocxPlaceholderFiller.FindPlaceholders(document);

        Assert.DoesNotContain(CehbPlaceholders.ExerciseName, remaining);
        Assert.DoesNotContain(CehbPlaceholders.FormalExerciseName, remaining);
        Assert.DoesNotContain(CehbPlaceholders.ExerciseType, remaining);
        Assert.DoesNotContain(CehbPlaceholders.ExerciseLocation, remaining);
        Assert.DoesNotContain(CehbPlaceholders.Objectives, remaining);
        Assert.DoesNotContain(CehbPlaceholders.CoreCapabilities, remaining);
        Assert.DoesNotContain(CehbPlaceholders.MissionAreas, remaining);
        Assert.DoesNotContain(CehbPlaceholders.ProtectiveMarking, remaining);
        Assert.DoesNotContain(CehbPlaceholders.SponsorOrganizationBanner, remaining);
        Assert.DoesNotContain(CehbPlaceholders.InsertObjective, remaining);
        Assert.DoesNotContain(CehbPlaceholders.InsertAlignedCapability, remaining);
        Assert.DoesNotContain(CehbPlaceholders.FederalParticipant, remaining);
        Assert.DoesNotContain(CehbPlaceholders.Acronym, remaining);
        Assert.DoesNotContain(CehbPlaceholders.ScenarioDescription, remaining);
        Assert.DoesNotContain(CehbPlaceholders.DetailedScenario, remaining);

        // Every directory column is filled once all three directories are populated.
        Assert.DoesNotContain(CehbPlaceholders.DirectoryAgency, remaining);
        Assert.DoesNotContain(CehbPlaceholders.DirectoryEmail, remaining);
    }

    [Fact]
    public async Task The_sponsor_organization_reaches_the_header_and_footer()
    {
        using var output = await GenerateAsync(SampleExercise());

        output.Position = 0;
        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var main = document.MainDocumentPart!;

        var headerText = string.Join("\n", main.HeaderParts.Select(h => h.Header.InnerText));
        var footerText = string.Join("\n", main.FooterParts.Select(f => f.Footer.InnerText));

        Assert.Contains("McHenry County Emergency Management Agency", headerText, StringComparison.Ordinal);
        Assert.Contains("McHenry County Emergency Management Agency", footerText, StringComparison.Ordinal);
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
    public async Task An_unmarked_exercise_keeps_FEMAs_marking_prompt_rather_than_going_blank()
    {
        var exercise = SampleExercise() with { Handling = HandlingMarking.None };
        using var output = await GenerateAsync(exercise);

        using var document = WordprocessingDocument.Open(output, isEditable: false);

        Assert.Contains(CehbPlaceholders.ProtectiveMarking, DocxPlaceholderFiller.FindPlaceholders(document));
    }

    [Fact]
    public async Task A_barely_started_exercise_still_generates_and_keeps_every_prompt_it_cannot_fill()
    {
        var exercise = new Exercise { Name = "Barely started", Type = ExerciseType.FullScaleExercise };
        using var output = await GenerateAsync(exercise);

        var text = TestTemplates.AllText(output);

        Assert.Contains("Barely started", text, StringComparison.Ordinal);
        Assert.Contains(CehbPlaceholders.ExerciseLocation, text, StringComparison.Ordinal);
        Assert.Contains(CehbPlaceholders.DetailedScenario, text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Generating_never_modifies_the_committed_template()
    {
        var path = Path.Combine(
            TestTemplates.LibraryDirectory,
            HseepTemplateLibrary.PathFor(HseepDocumentType.ControllerEvaluatorHandbook)!
                .Replace('/', Path.DirectorySeparatorChar));

        var before = File.GetLastWriteTimeUtc(path);
        var lengthBefore = new FileInfo(path).Length;

        using var output = await GenerateAsync(SampleExercise());

        Assert.Equal(before, File.GetLastWriteTimeUtc(path));
        Assert.Equal(lengthBefore, new FileInfo(path).Length);
    }

    [Fact]
    public async Task The_objectives_table_grows_and_shrinks_to_the_real_objectives()
    {
        using var output = await GenerateAsync(SampleExercise());

        var text = TestTemplates.AllText(output);

        // Each objective appears exactly twice — once in the overview list, once in the table.
        Assert.Equal(2, CountOccurrences(text, "Establish backup communications within 30 minutes."));
        Assert.Equal(2, CountOccurrences(text, "Issue a public warning within 15 minutes of the decision."));
    }

    [Fact]
    public async Task The_staff_directories_are_filled_from_the_roster_by_role()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        // Controller directory (director + controllers), SimCell directory, evaluator directory.
        Assert.Contains("Alex Rivera", text, StringComparison.Ordinal);
        Assert.Contains("Sam Okafor", text, StringComparison.Ordinal);
        Assert.Contains("Robin Vance", text, StringComparison.Ordinal);
        Assert.Contains("Jordan Blake", text, StringComparison.Ordinal);
        Assert.Contains("simcell@example.org", text, StringComparison.Ordinal);
        Assert.Contains("evaluator@example.org", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_assignment_matrix_lists_each_staff_member_with_position_and_venue()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        // Exercise positions and venues from the roster reach the assignment matrix.
        Assert.Contains("Lead Controller", text, StringComparison.Ordinal);
        Assert.Contains("County EOC", text, StringComparison.Ordinal);
        Assert.Contains("Communications Evaluator", text, StringComparison.Ordinal);
        Assert.Contains("Radio Room", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_player_is_not_listed_among_the_control_and_evaluation_staff()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.DoesNotContain("Casey Nolan", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Both_the_control_awareness_scenario_and_the_detailed_ground_truth_appear()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("A derecho crosses the county", text, StringComparison.Ordinal);
        Assert.Contains("a derecho with 90 mph winds", text, StringComparison.Ordinal);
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
    public async Task Acronyms_are_derived_from_the_exercise_without_repeating_FEMAs_own_rows()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        // The planner's own acronym is added to the appendix, exactly once.
        Assert.Equal(1, CountOccurrences(text, "Emergency Operations Center"));
    }

    [Fact]
    public async Task The_documents_section_breaks_survive_being_regrown()
    {
        using var output = await GenerateAsync(SampleExercise());

        output.Position = 0;
        using var generated = WordprocessingDocument.Open(output, isEditable: false);
        var generatedBreaks = generated.MainDocumentPart!.Document.Descendants<SectionProperties>().Count();

        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);
        using var templateStream = source.OpenTemplate(HseepDocumentType.ControllerEvaluatorHandbook);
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

        using var stream = source.OpenTemplate(HseepDocumentType.ControllerEvaluatorHandbook);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document).ToHashSet(StringComparer.Ordinal);

        var declared = typeof(CehbPlaceholders)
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

        using var stream = source.OpenTemplate(HseepDocumentType.ControllerEvaluatorHandbook);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document);

        var declared = typeof(CehbPlaceholders)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToHashSet(StringComparer.Ordinal);

        var undeclared = actual.Where(p => !declared.Contains(p)).ToList();

        Assert.Empty(undeclared);
    }

    private static int CountOccurrences(string haystack, string needle)
    {
        var count = 0;
        var index = 0;

        while ((index = haystack.IndexOf(needle, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += needle.Length;
        }

        return count;
    }
}
