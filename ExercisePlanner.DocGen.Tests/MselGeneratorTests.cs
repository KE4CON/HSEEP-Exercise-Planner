using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen.Tests;

/// <summary>
/// Generation of the MSEL as a native <c>.xlsx</c> — the one document built from scratch rather than
/// filled from a FEMA template, because FEMA ships the MSEL only as a legacy binary <c>.xls</c> that
/// OpenXml cannot read (P2 MSEL decision).
/// </summary>
public class MselGeneratorTests
{
    private sealed class StubCapabilityNames : ICapabilityNameLookup
    {
        public string? NameFor(string coreCapabilityId) => coreCapabilityId switch
        {
            CoreCapabilityIds.OperationalCommunications => "Operational Communications",
            _ => null
        };
    }

    private static readonly Guid ControllerId = Guid.NewGuid();
    private static readonly Guid ObjectiveId = Guid.NewGuid();
    private static readonly Guid CriticalTaskId = Guid.NewGuid();

    private static Exercise SampleExercise()
    {
        var criticalTask = new CriticalTask { Id = CriticalTaskId, Description = "Stand up the backup radio net." };

        return new Exercise
        {
            Name = "Cascading Outage 2026",
            Type = ExerciseType.FunctionalExercise,
            StartDate = new DateOnly(2026, 9, 12),
            EndDate = new DateOnly(2026, 9, 12),
            Handling = HandlingMarking.ForOfficialUseOnly,
            Participants =
            [
                new Participant { Id = ControllerId, Name = "Sam Okafor", Role = ParticipantRole.Controller }
            ],
            Objectives =
            [
                new ExerciseObjective
                {
                    Id = ObjectiveId,
                    Statement = "Establish backup communications within 30 minutes."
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
                            Description = "Backup net operational within 30 minutes.",
                            CriticalTasks = [criticalTask]
                        }
                    ]
                }
            ],
            Injects =
            [
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(30),
                    Synopsis = "Cellular service fails countywide.",
                    ResponsibleControllerId = ControllerId,
                    ControllerInstructions = "Call the EOC on the control line.",
                    IntendedRecipient = "Radio Room",
                    ExpectedResponse = "Radio room activates the backup net.",
                    ObjectiveId = ObjectiveId,
                    CriticalTaskId = CriticalTaskId,
                    Notes = "Planned."
                },
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(5),
                    Synopsis = "Commercial power fails in the north of the county.",
                    IntendedRecipient = "EOC"
                },
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(75),
                    Synopsis = "The water utility requests a boil order.",
                    IntendedRecipient = "Public Information"
                }
            ]
        };
    }

    private static async Task<MemoryStream> GenerateAsync(Exercise exercise)
    {
        var output = new MemoryStream();
        await new MselGenerator(new StubCapabilityNames()).GenerateAsync(exercise, output);
        output.Position = 0;
        return output;
    }

    /// <summary>Every cell's text, row by row, in document order.</summary>
    private static List<List<string>> ReadRows(Stream stream)
    {
        stream.Position = 0;
        using var document = SpreadsheetDocument.Open(stream, isEditable: false);
        var worksheetPart = document.WorkbookPart!.WorksheetParts.First();
        var sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>()!;

        return [.. sheetData.Elements<Row>().Select(row =>
            row.Elements<Cell>().Select(CellText).ToList())];
    }

    private static string CellText(Cell cell)
    {
        if (cell.DataType?.Value == CellValues.InlineString)
        {
            return cell.InlineString?.Text?.Text ?? string.Empty;
        }

        return cell.CellValue?.Text ?? string.Empty;
    }

    private static string AllText(Stream stream)
        => string.Join("\n", ReadRows(stream).Select(row => string.Join("\t", row)));

    [Fact]
    public async Task Generating_produces_a_readable_workbook_with_an_MSEL_sheet()
    {
        using var output = await GenerateAsync(SampleExercise());

        output.Position = 0;
        using var document = SpreadsheetDocument.Open(output, isEditable: false);

        var sheet = document.WorkbookPart!.Workbook.Sheets!.Elements<Sheet>().Single();
        Assert.Equal("MSEL", sheet.Name);
    }

    [Fact]
    public async Task The_header_row_carries_the_doctrinal_MSEL_columns()
    {
        using var output = await GenerateAsync(SampleExercise());
        var rows = ReadRows(output);

        var header = rows.FirstOrDefault(r => r.Contains("Event Synopsis"));
        Assert.NotNull(header);

        Assert.Contains("Scenario Time", header);
        Assert.Contains("Responsible Controller", header);
        Assert.Contains("Controller Instructions", header);
        Assert.Contains("Intended Recipient", header);
        Assert.Contains("Expected Response", header);
        Assert.Contains("Objective", header);
        Assert.Contains("Core Capability / Critical Task", header);
        Assert.Contains("Notes", header);
    }

    [Fact]
    public async Task The_banner_carries_the_exercise_name_and_handling_marking()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = AllText(output);

        Assert.Contains("Cascading Outage 2026 — Master Scenario Events List", text, StringComparison.Ordinal);
        Assert.Contains("FOR OFFICIAL USE ONLY", text, StringComparison.Ordinal);
        Assert.Contains("September 12, 2026", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Injects_are_listed_in_scenario_time_order_and_numbered()
    {
        using var output = await GenerateAsync(SampleExercise());
        var rows = ReadRows(output);

        // The data rows are the ones whose first cell is a plain integer.
        var dataRows = rows.Where(r => r.Count > 2 && int.TryParse(r[0], out _)).ToList();

        Assert.Equal(3, dataRows.Count);

        // Ordered by scenario time (5 → 30 → 75 minutes), numbered 1..3.
        Assert.Equal("1", dataRows[0][0]);
        Assert.Equal("00:05", dataRows[0][1]);
        Assert.Contains("Commercial power fails", dataRows[0][2], StringComparison.Ordinal);

        Assert.Equal("2", dataRows[1][0]);
        Assert.Equal("00:30", dataRows[1][1]);
        Assert.Contains("Cellular service fails", dataRows[1][2], StringComparison.Ordinal);

        Assert.Equal("3", dataRows[2][0]);
        Assert.Equal("01:15", dataRows[2][1]);
        Assert.Contains("boil order", dataRows[2][2], StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_inject_resolves_its_controller_objective_and_capability_task()
    {
        using var output = await GenerateAsync(SampleExercise());
        var text = AllText(output);

        Assert.Contains("Sam Okafor", text, StringComparison.Ordinal);
        Assert.Contains("Call the EOC on the control line.", text, StringComparison.Ordinal);
        Assert.Contains("Radio room activates the backup net.", text, StringComparison.Ordinal);
        Assert.Contains("Establish backup communications within 30 minutes.", text, StringComparison.Ordinal);

        // Capability name (resolved via the lookup) paired with the critical task it points at.
        Assert.Contains("Operational Communications: Stand up the backup radio net.", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task An_exercise_with_no_injects_still_produces_a_valid_workbook_with_headers()
    {
        var exercise = new Exercise { Name = "Barely started", Type = ExerciseType.FunctionalExercise };
        using var output = await GenerateAsync(exercise);

        var rows = ReadRows(output);

        Assert.Contains(rows, r => r.Contains("Event Synopsis"));
        Assert.DoesNotContain(rows, r => r.Count > 0 && int.TryParse(r.ElementAtOrDefault(0), out _));
    }

    [Fact]
    public async Task An_unmarked_exercise_produces_no_handling_banner()
    {
        var exercise = SampleExercise() with { Handling = HandlingMarking.None };
        using var output = await GenerateAsync(exercise);

        var text = AllText(output);

        Assert.DoesNotContain("FOR OFFICIAL USE ONLY", text, StringComparison.Ordinal);
        Assert.Contains("Master Scenario Events List", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task The_generator_needs_no_template_source()
    {
        // The MSEL is built from scratch — unlike the other generators it takes no ITemplateSource,
        // which is the whole point of the format decision.
        var output = new MemoryStream();
        await new MselGenerator().GenerateAsync(SampleExercise(), output);

        Assert.True(output.Length > 0);
    }
}
