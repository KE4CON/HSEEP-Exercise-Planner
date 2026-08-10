using System.Reflection;
using DocumentFormat.OpenXml.Packaging;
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

    private static Exercise SampleExercise() => new()
    {
        Name = "Cascading Outage 2026",
        Type = ExerciseType.TabletopExercise,
        Purpose = "Practise keeping the county connected when the power and phones go down.",
        Scope = "county EOC staff and their radio support",
        ThreatOrHazard = "Technological / long-duration power outage",
        StartDate = new DateOnly(2026, 9, 12),
        EndDate = new DateOnly(2026, 9, 12),
        Location = "McHenry County EOC, Woodstock, IL",
        SponsorOrganization = "McHenry County Emergency Management Agency",
        Handling = HandlingMarking.ForOfficialUseOnly,
        MissionAreas = [MissionArea.Response, MissionArea.Recovery],
        Organizations = [new ParticipatingOrganization { Name = "McHenry County EMA" }],
        Objectives =
        [
            new ExerciseObjective { Statement = "Establish backup communications within 30 minutes." },
            new ExerciseObjective { Statement = "Issue a public warning within 15 minutes of the decision." }
        ],
        Capabilities =
        [
            new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.OperationalCommunications },
            new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning }
        ],
        Scenario = new Scenario
        {
            Background = "A derecho crosses the county and takes down the commercial power grid.",
            Modules =
            [
                new ScenarioModule { Title = "Module 1: The lights go out" },
                new ScenarioModule { Title = "Module 2: Warning the public" }
            ]
        }
    };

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
