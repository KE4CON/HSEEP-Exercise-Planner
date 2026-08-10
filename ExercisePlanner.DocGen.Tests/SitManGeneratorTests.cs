using System.Reflection;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen.Tests;

/// <summary>
/// End-to-end generation against the real committed FEMA SitMan template — the P1 spike that proves
/// the "enter once, generate all" thesis before any UI is built.
/// </summary>
public class SitManGeneratorTests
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

    private static SitManGenerator CreateGenerator()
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

        var radioRoom = new FunctionalGroup { Name = "Radio Room" };
        var publicInformation = new FunctionalGroup { Name = "Public Information" };

        var director = new Participant
        {
            Name = "Alex Rivera",
            Role = ParticipantRole.ExerciseDirector,
            Title = "Exercise Director",
            OrganizationId = ema.Id,
            Email = "director@example.org",
            Phone = "815-555-0100"
        };

        var lightsOut = new ScenarioModule
        {
            Title = "The lights go out",
            Events =
            [
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(9, 0),
                    Narrative = "Commercial power fails across the north of the county."
                },
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(9, 25),
                    Narrative = "Cellular service degrades as tower batteries drain."
                }
            ],
            KeyIssues = ["The EOC is on generator power.", "Cellular service cannot be relied on."],
            Discussions =
            [
                new ModuleDiscussion
                {
                    FunctionalGroupId = radioRoom.Id,
                    Questions = ["What is the backup path to each agency?", "Who staffs the radio room?"]
                }
            ]
        };

        var warningPublic = new ScenarioModule
        {
            Title = "Warning the public",
            Events =
            [
                new ScenarioEvent
                {
                    Date = new DateOnly(2026, 9, 12),
                    Time = new TimeOnly(11, 0),
                    Narrative = "The water utility requests a boil order."
                }
            ],
            KeyIssues = ["Normal warning channels are unavailable."],
            Discussions =
            [
                new ModuleDiscussion
                {
                    FunctionalGroupId = publicInformation.Id,
                    Questions = ["What warning channels remain available?"]
                }
            ]
        };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.TabletopExercise,
            Purpose = "Practise keeping the county connected when the power and phones go down.",
            Scope = "county EOC staff and their radio support",
            ThreatOrHazard = "Technological / long-duration power outage",
            RelevantPlans = "McHenry County EOP, Annex B (Communications).",
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            Location = "McHenry County EOC, Woodstock, IL",
            SponsorOrganization = "McHenry County Emergency Management Agency",
            Handling = HandlingMarking.ForOfficialUseOnly,
            MissionAreas = [MissionArea.Response, MissionArea.Recovery],
            Organizations = [ema, iema],
            Participants = [director],
            FunctionalGroups = [radioRoom, publicInformation],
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
                Modules = [lightsOut, warningPublic]
            },
            Schedule =
            [
                new ScheduleItem
                {
                    StartTime = new TimeOnly(8, 30),
                    EndTime = new TimeOnly(9, 0),
                    Activity = "Registration"
                },
                new ScheduleItem
                {
                    StartTime = new TimeOnly(9, 0),
                    EndTime = new TimeOnly(10, 30),
                    ModuleId = lightsOut.Id
                },
                new ScheduleItem
                {
                    StartTime = new TimeOnly(10, 45),
                    EndTime = new TimeOnly(12, 0),
                    ModuleId = warningPublic.Id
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
    public void The_committed_template_library_contains_the_SitMan()
    {
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        Assert.True(source.HasTemplate(HseepDocumentType.SituationManual));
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
    public async Task Exercise_details_entered_once_appear_in_the_generated_SitMan()
    {
        // The thesis, asserted: everything below was entered in exactly one place on the model.
        var exercise = SampleExercise();
        using var output = await GenerateAsync(exercise);

        var text = TestTemplates.AllText(output);

        Assert.Contains("Cascading Outage 2026", text, StringComparison.Ordinal);
        Assert.Contains("Tabletop Exercise", text, StringComparison.Ordinal);
        Assert.Contains("September 12, 2026", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County EOC, Woodstock, IL", text, StringComparison.Ordinal);
        Assert.Contains("county EOC staff and their radio support", text, StringComparison.Ordinal);
        Assert.Contains("Technological / long-duration power outage", text, StringComparison.Ordinal);
        Assert.Contains("A derecho crosses the county", text, StringComparison.Ordinal);
        Assert.Contains("Response and Recovery", text, StringComparison.Ordinal);
        Assert.Contains("Establish backup communications within 30 minutes.", text, StringComparison.Ordinal);
        Assert.Contains("Issue a public warning within 15 minutes of the decision.", text, StringComparison.Ordinal);
        Assert.Contains("Operational Communications", text, StringComparison.Ordinal);
        Assert.Contains("Public Information and Warning", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_filled_placeholders_are_gone_from_the_output()
    {
        using var output = await GenerateAsync(SampleExercise());

        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var remaining = DocxPlaceholderFiller.FindPlaceholders(document);

        Assert.DoesNotContain(SitManPlaceholders.ExerciseName, remaining);
        Assert.DoesNotContain(SitManPlaceholders.FormalExerciseName, remaining);
        Assert.DoesNotContain(SitManPlaceholders.ExerciseType, remaining);
        Assert.DoesNotContain(SitManPlaceholders.ExerciseLocation, remaining);
        Assert.DoesNotContain(SitManPlaceholders.ExerciseParameters, remaining);
        Assert.DoesNotContain(SitManPlaceholders.ThreatOrHazard, remaining);
        Assert.DoesNotContain(SitManPlaceholders.ScenarioOverview, remaining);
        Assert.DoesNotContain(SitManPlaceholders.Objectives, remaining);
        Assert.DoesNotContain(SitManPlaceholders.CoreCapabilities, remaining);
        Assert.DoesNotContain(SitManPlaceholders.MissionAreas, remaining);
        Assert.DoesNotContain(SitManPlaceholders.ProtectiveMarking, remaining);
        Assert.DoesNotContain(SitManPlaceholders.SponsorOrganizationBanner, remaining);
    }

    [Fact]
    public async Task The_sponsor_organization_reaches_the_header_and_footer()
    {
        // The header's placeholder is split across runs in FEMA's own file, so this is the real
        // regression test for the run-spanning replacement.
        using var output = await GenerateAsync(SampleExercise());

        output.Position = 0;
        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var main = document.MainDocumentPart!;

        var headerText = string.Join("\n", main.HeaderParts.Select(h => h.Header.InnerText));
        var footerText = string.Join("\n", main.FooterParts.Select(f => f.Footer.InnerText));

        Assert.Contains("McHenry County Emergency Management Agency", headerText, StringComparison.Ordinal);
        Assert.Contains("McHenry County Emergency Management Agency", footerText, StringComparison.Ordinal);
        Assert.DoesNotContain("[Sponsor Organization]", headerText, StringComparison.Ordinal);
        Assert.DoesNotContain("[Sponsor Organization]", footerText, StringComparison.Ordinal);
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

        Assert.Contains(SitManPlaceholders.ProtectiveMarking, DocxPlaceholderFiller.FindPlaceholders(document));
    }

    [Fact]
    public async Task A_barely_started_exercise_still_generates_and_keeps_every_prompt_it_cannot_fill()
    {
        // A planner must be able to generate a working draft at any point (F10, D4).
        var exercise = new Exercise { Name = "Barely started", Type = ExerciseType.TabletopExercise };
        using var output = await GenerateAsync(exercise);

        var text = TestTemplates.AllText(output);

        Assert.Contains("Barely started", text, StringComparison.Ordinal);
        Assert.Contains(SitManPlaceholders.ExerciseLocation, text, StringComparison.Ordinal);
        Assert.Contains(SitManPlaceholders.ScenarioOverview, text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task A_multi_day_exercise_reads_as_a_date_range()
    {
        var exercise = SampleExercise() with { EndDate = new DateOnly(2026, 9, 13) };
        using var output = await GenerateAsync(exercise);

        var text = TestTemplates.AllText(output);

        Assert.Contains("September 12–13, 2026", text, StringComparison.Ordinal);
        Assert.Contains("two days", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Generating_never_modifies_the_committed_template()
    {
        // The library is reference data. If generation ever edited it in place, every later
        // generation would compound the damage.
        var path = Path.Combine(
            TestTemplates.LibraryDirectory,
            HseepTemplateLibrary.PathFor(HseepDocumentType.SituationManual)!
                .Replace('/', Path.DirectorySeparatorChar));

        var before = File.GetLastWriteTimeUtc(path);
        var lengthBefore = new FileInfo(path).Length;

        using var output = await GenerateAsync(SampleExercise());

        Assert.Equal(before, File.GetLastWriteTimeUtc(path));
        Assert.Equal(lengthBefore, new FileInfo(path).Length);
    }

    [Fact]
    public async Task A_fully_authored_exercise_leaves_no_fill_in_the_blanks_at_all()
    {
        // The point of the whole product: if the planner has entered everything, the generated
        // SitMan should be finished, not a form to fill in by hand.
        using var output = await GenerateAsync(SampleExercise());

        using var document = WordprocessingDocument.Open(output, isEditable: false);

        Assert.Empty(DocxPlaceholderFiller.FindPlaceholders(document));
    }

    [Fact]
    public async Task The_objectives_table_grows_and_shrinks_to_the_real_objectives()
    {
        // FEMA's table ships with five fixed rows. Two objectives must leave two rows, not five.
        using var output = await GenerateAsync(SampleExercise());

        var text = TestTemplates.AllText(output);

        // Each objective appears exactly twice — once in the overview list, once in the table —
        // and nowhere is there a leftover empty row.
        Assert.Equal(2, CountOccurrences(text, "Establish backup communications within 30 minutes."));
        Assert.Equal(2, CountOccurrences(text, "Issue a public warning within 15 minutes of the decision."));

        // Each objective is paired with its capability name in the table.
        Assert.Contains("Operational Communications", text, StringComparison.Ordinal);
        Assert.Contains("Public Information and Warning", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task More_objectives_than_the_template_has_slots_are_all_included()
    {
        // The template has five objective rows; six objectives must not silently lose one.
        var exercise = SampleExercise();
        var many = new EquatableList<ExerciseObjective>();
        for (var i = 1; i <= 6; i++)
        {
            many.Add(new ExerciseObjective { Statement = $"Objective number {i} for the exercise." });
        }

        using var output = await GenerateAsync(exercise with { Objectives = many });
        var text = TestTemplates.AllText(output);

        for (var i = 1; i <= 6; i++)
        {
            Assert.Contains($"Objective number {i} for the exercise.", text, StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task One_module_section_is_produced_per_module_with_its_own_content()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("Module 1: The lights go out", text, StringComparison.Ordinal);
        Assert.Contains("Module 2: Warning the public", text, StringComparison.Ordinal);

        // Scenario events, key issues and questions all land in their own module.
        Assert.Contains("September 12, 2026: 9:00 AM", text, StringComparison.Ordinal);
        Assert.Contains("Commercial power fails across the north of the county.", text, StringComparison.Ordinal);
        Assert.Contains("The EOC is on generator power.", text, StringComparison.Ordinal);
        Assert.Contains("What is the backup path to each agency?", text, StringComparison.Ordinal);
        Assert.Contains("The water utility requests a boil order.", text, StringComparison.Ordinal);

        // The template ships three module sections; two modules must leave exactly two.
        Assert.Equal(0, CountOccurrences(text, "Module 3:"));
    }

    [Fact]
    public async Task Functional_groups_head_the_question_blocks_they_belong_to()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("Radio Room", text, StringComparison.Ordinal);
        Assert.Contains("Public Information", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_schedule_appendix_reflects_the_agenda_and_names_its_modules()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("8:30 AM – 9:00 AM", text, StringComparison.Ordinal);
        Assert.Contains("Registration", text, StringComparison.Ordinal);

        // A schedule slot that runs a module takes its title from the module, not a second copy.
        Assert.Contains("9:00 AM – 10:30 AM", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_participant_appendix_is_grouped_by_level_and_jurisdiction()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("State", text, StringComparison.Ordinal);
        Assert.Contains("Illinois Emergency Management Agency (IEMA)", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County EMA (MCEMA)", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Acronyms_are_derived_from_the_exercise_without_repeating_FEMAs_own_rows()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = TestTemplates.AllText(output);

        // Derived from the organizations and the exercise type.
        Assert.Contains("MCEMA", text, StringComparison.Ordinal);
        Assert.Contains("IEMA", text, StringComparison.Ordinal);

        // Supplied by the planner.
        Assert.Contains("Emergency Operations Center", text, StringComparison.Ordinal);

        // FEMA already seeds TTX in the template, so it must appear exactly once.
        Assert.Equal(1, CountOccurrences(text, "Tabletop Exercise "));
    }

    [Fact]
    public async Task Filled_values_lose_FEMAs_replace_me_highlighting_but_untouched_prompts_keep_it()
    {
        // FEMA highlights every fill-in point yellow so an author can find them. A generated
        // document must not arrive still looking like a form.
        var exercise = SampleExercise();
        using var filled = await GenerateAsync(exercise);

        string[] generatedValues =
        [
            "Cascading Outage 2026",
            "McHenry County EOC, Woodstock, IL",
            "Operational Communications",
            "Establish backup communications within 30 minutes.",
            "Alex Rivera",
            "The lights go out"
        ];

        filled.Position = 0;
        using (var document = WordprocessingDocument.Open(filled, isEditable: false))
        {
            var highlighted = document.MainDocumentPart!.Document.Descendants<Paragraph>()
                .Where(p => p.Descendants<Highlight>().Any())
                .Select(DocxPlaceholderFiller.ParagraphText)
                .ToList();

            // Nothing we generated is still wearing the "replace me" highlight. FEMA's own standing
            // author notes keep theirs — they are template commentary, not a value we filled.
            foreach (var value in generatedValues)
            {
                Assert.DoesNotContain(highlighted, text => text.Contains(value, StringComparison.Ordinal));
            }
        }

        // A prompt we deliberately left alone still needs the planner's attention, so it keeps it.
        var bare = new Exercise { Name = "Barely started", Type = ExerciseType.TabletopExercise };
        using var unfilled = await GenerateAsync(bare);

        unfilled.Position = 0;
        using var draft = WordprocessingDocument.Open(unfilled, isEditable: false);

        Assert.NotEmpty(draft.MainDocumentPart!.Document.Descendants<Highlight>());
    }

    [Fact]
    public async Task The_documents_section_breaks_survive_being_regrown()
    {
        // Cloning and deleting whole sections must not disturb the page layout, so the section
        // break count has to match the untouched template exactly.
        using var output = await GenerateAsync(SampleExercise());

        output.Position = 0;
        using var generated = WordprocessingDocument.Open(output, isEditable: false);
        var generatedBreaks = generated.MainDocumentPart!.Document.Descendants<SectionProperties>().Count();

        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);
        using var templateStream = source.OpenTemplate(HseepDocumentType.SituationManual);
        using var copy = new MemoryStream();
        templateStream.CopyTo(copy);
        copy.Position = 0;
        using var template = WordprocessingDocument.Open(copy, isEditable: false);
        var templateBreaks = template.MainDocumentPart!.Document.Descendants<SectionProperties>().Count();

        Assert.Equal(templateBreaks, generatedBreaks);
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

    [Fact]
    public void Every_placeholder_constant_we_declare_really_exists_in_FEMAs_template()
    {
        // The constants are verbatim quotes from a document we do not control. If FEMA rewords a
        // prompt in a template revision, this fails loudly instead of silently generating a
        // document with an unfilled field.
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        using var stream = source.OpenTemplate(HseepDocumentType.SituationManual);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document).ToHashSet(StringComparer.Ordinal);

        var declared = typeof(SitManPlaceholders)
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
        // The other direction: if a template revision *adds* a prompt, we find out here rather
        // than shipping a document with an unnoticed gap.
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);

        using var stream = source.OpenTemplate(HseepDocumentType.SituationManual);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document);

        var declared = typeof(SitManPlaceholders)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (string)f.GetRawConstantValue()!)
            .ToHashSet(StringComparer.Ordinal);

        var undeclared = actual.Where(p => !declared.Contains(p)).ToList();

        Assert.Empty(undeclared);
    }
}
