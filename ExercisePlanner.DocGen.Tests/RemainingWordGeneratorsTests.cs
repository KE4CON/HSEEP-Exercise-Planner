using System.Reflection;
using DocumentFormat.OpenXml.Packaging;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen.Tests;

/// <summary>
/// End-to-end generation of the remaining single-template Word documents — the Extent of Play
/// Agreement, the Facilitator Guide and the Participant Feedback Form — against the real committed
/// FEMA templates, completing the Word document set.
/// </summary>
public class RemainingWordGeneratorsTests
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

    private static FileSystemTemplateSource Templates() => new(TestTemplates.LibraryDirectory);

    private static Exercise SampleExercise()
    {
        var ema = new ParticipatingOrganization
        {
            Name = "McHenry County EMA",
            Acronym = "MCEMA",
            Level = OrganizationLevel.Local,
            Jurisdiction = "McHenry County"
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

        var player = new Participant
        {
            Name = "Casey Nolan",
            Role = ParticipantRole.Player,
            OrganizationId = ema.Id
        };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.TabletopExercise,
            Purpose = "Practise keeping the county connected when the power and phones go down.",
            Scope = "county EOC staff and their radio support",
            ThreatOrHazard = "Technological / long-duration power outage",
            RelevantPlans = "McHenry County EOP, Annex B (Communications), validated 2025.",
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            Location = "McHenry County EOC, Woodstock, IL",
            SponsorOrganization = "McHenry County Emergency Management Agency",
            Handling = HandlingMarking.ForOfficialUseOnly,
            MissionAreas = [MissionArea.Response, MissionArea.Recovery],
            Organizations = [ema],
            Participants = [director, player],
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
                Background = "A derecho crosses the county and takes down the commercial power grid."
            }
        };
    }

    private static async Task<MemoryStream> GenerateAsync(IDocumentGenerator generator, Exercise exercise)
    {
        var output = new MemoryStream();
        await generator.GenerateAsync(exercise, output);
        output.Position = 0;
        return output;
    }

    private static void AssertMappingIsComplete(Type placeholders, HseepDocumentType type)
    {
        var source = new FileSystemTemplateSource(TestTemplates.LibraryDirectory);
        using var stream = source.OpenTemplate(type);
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        copy.Position = 0;

        using var document = WordprocessingDocument.Open(copy, isEditable: false);
        var actual = DocxPlaceholderFiller.FindPlaceholders(document).ToHashSet(StringComparer.Ordinal);

        var declared = placeholders
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .Select(f => (Name: f.Name, Value: (string)f.GetRawConstantValue()!))
            .ToList();

        var missing = declared.Where(d => !actual.Contains(d.Value)).Select(d => d.Name).ToList();
        var undeclared = actual.Where(p => !declared.Select(d => d.Value).Contains(p)).ToList();

        Assert.Empty(missing);
        Assert.Empty(undeclared);
    }

    // ---- Extent of Play Agreement ----

    [Fact]
    public void The_XPA_placeholder_mapping_matches_FEMAs_template_in_both_directions()
        => AssertMappingIsComplete(typeof(XpaPlaceholders), HseepDocumentType.ExtentOfPlayAgreement);

    [Fact]
    public async Task The_XPA_fills_the_overview_objectives_and_participants()
    {
        var generator = new XpaGenerator(Templates(), new StubCapabilityNames());
        using var output = await GenerateAsync(generator, SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("Cascading Outage 2026", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County Emergency Management Agency", text, StringComparison.Ordinal);
        Assert.Contains("A derecho crosses the county", text, StringComparison.Ordinal);

        // Objectives table (numbered slots + capability).
        Assert.Contains("Establish backup communications within 30 minutes.", text, StringComparison.Ordinal);
        Assert.Contains("Operational Communications", text, StringComparison.Ordinal);

        // Participant list: name, position and role substituted within the row.
        Assert.Contains("Alex Rivera", text, StringComparison.Ordinal);
        Assert.Contains("Casey Nolan", text, StringComparison.Ordinal);
        Assert.Contains("Player", text, StringComparison.Ordinal);

        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var remaining = DocxPlaceholderFiller.FindPlaceholders(document);
        Assert.DoesNotContain(XpaPlaceholders.ExerciseName, remaining);
        Assert.DoesNotContain(XpaPlaceholders.CapabilitySlot, remaining);
        Assert.DoesNotContain(XpaPlaceholders.ParticipantName, remaining);
    }

    // ---- Facilitator Guide ----

    [Fact]
    public void The_Facilitator_Guide_placeholder_mapping_matches_FEMAs_template_in_both_directions()
        => AssertMappingIsComplete(typeof(FacilitatorGuidePlaceholders), HseepDocumentType.FacilitatorGuide);

    [Fact]
    public async Task The_Facilitator_Guide_fills_the_overview_and_objectives_table()
    {
        var generator = new FacilitatorGuideGenerator(Templates(), new StubCapabilityNames());
        using var output = await GenerateAsync(generator, SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("Cascading Outage 2026", text, StringComparison.Ordinal);
        Assert.Contains("Tabletop Exercise", text, StringComparison.Ordinal);
        Assert.Contains("Establish backup communications within 30 minutes.", text, StringComparison.Ordinal);
        Assert.Contains("Operational Communications", text, StringComparison.Ordinal);

        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var remaining = DocxPlaceholderFiller.FindPlaceholders(document);
        Assert.DoesNotContain(FacilitatorGuidePlaceholders.FormalExerciseName, remaining);
        Assert.DoesNotContain(FacilitatorGuidePlaceholders.InsertObjective, remaining);

        // Slide-deck content is deliberately left for the facilitator.
        Assert.Contains(FacilitatorGuidePlaceholders.InsertDiscussionQuestion, remaining);
    }

    // ---- Participant Feedback Form ----

    [Fact]
    public void The_Feedback_Form_placeholder_mapping_matches_FEMAs_template_in_both_directions()
        => AssertMappingIsComplete(typeof(FeedbackFormPlaceholders), HseepDocumentType.ParticipantFeedbackForm);

    [Fact]
    public async Task The_Feedback_Form_stamps_the_identity_header_and_leaves_the_response_fields()
    {
        var generator = new FeedbackFormGenerator(Templates());
        using var output = await GenerateAsync(generator, SampleExercise());
        var text = TestTemplates.AllText(output);

        Assert.Contains("Cascading Outage 2026", text, StringComparison.Ordinal);
        Assert.Contains("McHenry County Emergency Management Agency", text, StringComparison.Ordinal);

        using var document = WordprocessingDocument.Open(output, isEditable: false);
        var remaining = DocxPlaceholderFiller.FindPlaceholders(document);

        // Identity filled; participant-completed fields left as prompts.
        Assert.DoesNotContain(FeedbackFormPlaceholders.ExerciseName, remaining);
        Assert.Contains(FeedbackFormPlaceholders.ListStrengths, remaining);
        Assert.Contains(FeedbackFormPlaceholders.FreeText, remaining);
    }

    [Fact]
    public async Task All_three_never_modify_the_committed_templates()
    {
        var exercise = SampleExercise();

        (IDocumentGenerator Generator, HseepDocumentType Type)[] cases =
        [
            (new XpaGenerator(Templates(), new StubCapabilityNames()), HseepDocumentType.ExtentOfPlayAgreement),
            (new FacilitatorGuideGenerator(Templates(), new StubCapabilityNames()), HseepDocumentType.FacilitatorGuide),
            (new FeedbackFormGenerator(Templates()), HseepDocumentType.ParticipantFeedbackForm)
        ];

        foreach (var (generator, type) in cases)
        {
            var path = Path.Combine(
                TestTemplates.LibraryDirectory,
                HseepTemplateLibrary.PathFor(type)!.Replace('/', Path.DirectorySeparatorChar));

            var before = File.GetLastWriteTimeUtc(path);
            var lengthBefore = new FileInfo(path).Length;

            using var output = await GenerateAsync(generator, exercise);

            Assert.Equal(before, File.GetLastWriteTimeUtc(path));
            Assert.Equal(lengthBefore, new FileInfo(path).Length);
        }
    }
}
