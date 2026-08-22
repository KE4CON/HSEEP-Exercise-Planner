using System.Globalization;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Generates the Master Scenario Events List (MSEL) as a native <c>.xlsx</c> spreadsheet from an
/// exercise's injects.
/// </summary>
/// <remarks>
/// <para>
/// The MSEL is the one document we <em>build</em> rather than fill from FEMA's template. FEMA ships it
/// only as a legacy binary <c>.xls</c> (BIFF), which <c>DocumentFormat.OpenXml</c> cannot read — so
/// there is no file to fill. Unlike the prose documents, though, the MSEL is a data grid, not a layout:
/// reproducing it faithfully means reproducing its <em>columns</em>, which HSEEP doctrine standardises
/// (see the research summary — "scenario time; event synopsis; responsible controller + instructions;
/// intended player; expected response; the objective/core capability/target/critical task addressed;
/// and a notes field"). We write exactly those columns to a modern <c>.xlsx</c>, so the result reads as
/// a proper MSEL and stays a working spreadsheet the control staff can sort and filter during play.
/// </para>
/// <para>
/// Only <c>DocumentFormat.OpenXml</c> is used — it writes <c>.xlsx</c> even though it cannot read the
/// old <c>.xls</c> — so no new package is introduced (D-decision on the MSEL format).
/// </para>
/// </remarks>
public sealed class MselGenerator : IDocumentGenerator
{
    private static readonly string[] Headers =
    [
        "#",
        "Scenario Time",
        "Event Synopsis",
        "Responsible Controller",
        "Controller Instructions",
        "Intended Recipient",
        "Expected Response",
        "Objective",
        "Core Capability / Critical Task",
        "Notes"
    ];

    // Column widths, in Excel's character units, one per column above.
    private static readonly double[] ColumnWidths = [5, 14, 42, 20, 32, 20, 32, 30, 30, 26];

    private readonly ICapabilityNameLookup? _capabilityNames;

    public MselGenerator(ICapabilityNameLookup? capabilityNames = null)
    {
        _capabilityNames = capabilityNames;
    }

    public HseepDocumentType DocumentType => HseepDocumentType.MasterScenarioEventsList;

    public async Task GenerateAsync(
        Exercise exercise,
        Stream output,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(output);

        cancellationToken.ThrowIfCancellationRequested();

        using var working = new MemoryStream();
        BuildWorkbook(exercise, working);

        working.Position = 0;
        await working.CopyToAsync(output, cancellationToken).ConfigureAwait(false);
    }

    private void BuildWorkbook(Exercise exercise, Stream stream)
    {
        using var document = SpreadsheetDocument.Create(stream, SpreadsheetDocumentType.Workbook);

        var workbookPart = document.AddWorkbookPart();
        workbookPart.Workbook = new Workbook();

        var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
        stylesPart.Stylesheet = BuildStylesheet();
        stylesPart.Stylesheet.Save();

        var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();

        var sheetData = new SheetData();
        var rowIndex = 1u;

        // ---- Banner: handling marking, title, dates ----
        if (ExerciseText.HandlingMarking(exercise) is { } marking)
        {
            sheetData.Append(BannerRow(rowIndex++, marking, StyleMarking));
        }

        sheetData.Append(BannerRow(rowIndex++, $"{exercise.Name} — Master Scenario Events List", StyleTitle));

        if (ExerciseText.DateRange(exercise) is { } dates)
        {
            sheetData.Append(BannerRow(rowIndex++, dates, StyleBannerText));
        }

        rowIndex++; // one blank row before the table

        // ---- Header ----
        var headerRowIndex = rowIndex;
        sheetData.Append(HeaderRow(rowIndex++));

        // ---- Injects, in scenario-time order ----
        var injects = exercise.Injects.OrderBy(i => i.ScenarioTime).ToList();
        var number = 1;
        foreach (var inject in injects)
        {
            sheetData.Append(InjectRow(rowIndex++, number++, inject, exercise));
        }

        var lastRowIndex = injects.Count > 0 ? rowIndex - 1 : headerRowIndex;

        // Freeze the banner and header so they stay visible while scrolling injects.
        var sheetViews = new SheetViews(new SheetView
        {
            WorkbookViewId = 0U,
            Pane = new Pane
            {
                VerticalSplit = headerRowIndex,
                TopLeftCell = $"A{headerRowIndex + 1}",
                ActivePane = PaneValues.BottomLeft,
                State = PaneStateValues.Frozen
            }
        });

        var worksheet = new Worksheet();
        worksheet.Append(sheetViews);
        worksheet.Append(BuildColumns());
        worksheet.Append(sheetData);

        // Autofilter over the header and its data, so the control staff can filter during play.
        worksheet.Append(new AutoFilter
        {
            Reference = $"A{headerRowIndex}:{ColumnLetter(Headers.Length)}{lastRowIndex}"
        });

        worksheetPart.Worksheet = worksheet;

        var sheets = workbookPart.Workbook.AppendChild(new Sheets());
        sheets.Append(new Sheet
        {
            Id = workbookPart.GetIdOfPart(worksheetPart),
            SheetId = 1U,
            Name = "MSEL"
        });

        workbookPart.Workbook.Save();
    }

    // ---- Row builders ----

    private static Row BannerRow(uint rowIndex, string text, uint styleIndex)
    {
        var row = new Row { RowIndex = rowIndex };
        row.Append(TextCell(ColumnLetter(1) + rowIndex, text, styleIndex));
        return row;
    }

    private static Row HeaderRow(uint rowIndex)
    {
        var row = new Row { RowIndex = rowIndex };
        for (var c = 0; c < Headers.Length; c++)
        {
            row.Append(TextCell($"{ColumnLetter(c + 1)}{rowIndex}", Headers[c], StyleHeader));
        }

        return row;
    }

    private Row InjectRow(uint rowIndex, int number, Inject inject, Exercise exercise)
    {
        var row = new Row { RowIndex = rowIndex };

        var values = new[]
        {
            number.ToString(CultureInfo.InvariantCulture),
            FormatScenarioTime(inject.ScenarioTime),
            inject.Synopsis,
            ControllerName(exercise, inject.ResponsibleControllerId),
            inject.ControllerInstructions ?? string.Empty,
            inject.IntendedRecipient ?? string.Empty,
            inject.ExpectedResponse ?? string.Empty,
            ObjectiveText(exercise, inject.ObjectiveId),
            CapabilityAndTaskText(exercise, inject.CriticalTaskId),
            inject.Notes ?? string.Empty
        };

        for (var c = 0; c < values.Length; c++)
        {
            var reference = $"{ColumnLetter(c + 1)}{rowIndex}";

            // The "#" column is a real number; everything else is text.
            row.Append(c == 0
                ? NumberCell(reference, number, StyleDataNumber)
                : TextCell(reference, values[c], StyleData));
        }

        return row;
    }

    // ---- Value resolution ----

    private static string FormatScenarioTime(TimeSpan scenarioTime)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"{(int)scenarioTime.TotalHours:D2}:{scenarioTime.Minutes:D2}");

    private static string ControllerName(Exercise exercise, Guid? controllerId)
    {
        if (controllerId is not { } id)
        {
            return string.Empty;
        }

        return exercise.Participants.FirstOrDefault(p => p.Id == id)?.Name ?? string.Empty;
    }

    private static string ObjectiveText(Exercise exercise, Guid? objectiveId)
    {
        if (objectiveId is not { } id)
        {
            return string.Empty;
        }

        return exercise.Objectives.FirstOrDefault(o => o.Id == id)?.Statement ?? string.Empty;
    }

    private string CapabilityAndTaskText(Exercise exercise, Guid? criticalTaskId)
    {
        if (criticalTaskId is not { } id)
        {
            return string.Empty;
        }

        foreach (var capability in exercise.Capabilities)
        {
            foreach (var target in capability.Targets)
            {
                var task = target.CriticalTasks.FirstOrDefault(t => t.Id == id);
                if (task is not null)
                {
                    var capabilityName = _capabilityNames?.NameFor(capability.CoreCapabilityId)
                        ?? capability.CoreCapabilityId;

                    return $"{capabilityName}: {task.Description}";
                }
            }
        }

        // The task id did not resolve (e.g. it was removed); fall back to whatever we can find.
        return exercise.FindCriticalTask(id)?.Description ?? string.Empty;
    }

    // ---- Cell helpers ----

    private static Cell TextCell(string reference, string text, uint styleIndex) => new()
    {
        CellReference = reference,
        StyleIndex = styleIndex,
        DataType = CellValues.InlineString,
        InlineString = new InlineString(new Text(text) { Space = SpaceProcessingModeValues.Preserve })
    };

    private static Cell NumberCell(string reference, int value, uint styleIndex) => new()
    {
        CellReference = reference,
        StyleIndex = styleIndex,
        DataType = CellValues.Number,
        CellValue = new CellValue(value.ToString(CultureInfo.InvariantCulture))
    };

    private static Columns BuildColumns()
    {
        var columns = new Columns();
        for (var c = 0; c < ColumnWidths.Length; c++)
        {
            columns.Append(new Column
            {
                Min = (uint)(c + 1),
                Max = (uint)(c + 1),
                Width = ColumnWidths[c],
                CustomWidth = true
            });
        }

        return columns;
    }

    /// <summary>Excel column letter for a 1-based column index (1 → A, 27 → AA).</summary>
    private static string ColumnLetter(int index)
    {
        var letters = string.Empty;
        while (index > 0)
        {
            var remainder = (index - 1) % 26;
            letters = (char)('A' + remainder) + letters;
            index = (index - 1) / 26;
        }

        return letters;
    }

    // ---- Styles ----

    private const uint StyleData = 1;
    private const uint StyleHeader = 2;
    private const uint StyleTitle = 3;
    private const uint StyleMarking = 4;
    private const uint StyleBannerText = 5;
    private const uint StyleDataNumber = 6;

    private static Stylesheet BuildStylesheet()
    {
        var fonts = new Fonts(
            new Font(new FontSize { Val = 11 }),                                        // 0 default
            new Font(new Bold(), new FontSize { Val = 11 }),                            // 1 bold
            new Font(new Bold(), new FontSize { Val = 14 }),                            // 2 title
            new Font(new Bold(), new FontSize { Val = 11 },                             // 3 marking (red)
                new Color { Rgb = "FFC00000" }))
        { Count = 4U };

        var fills = new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),             // 0 (required)
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 }),          // 1 (required)
            new Fill(new PatternFill                                                    // 2 header fill
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new ForegroundColor { Rgb = "FF1F3864" },
                BackgroundColor = new BackgroundColor { Indexed = 64U }
            }))
        { Count = 3U };

        var thin = BorderStyleValues.Thin;
        var borders = new Borders(
            new Border(),                                                               // 0 none
            new Border(                                                                 // 1 all thin
                new LeftBorder { Style = thin },
                new RightBorder { Style = thin },
                new TopBorder { Style = thin },
                new BottomBorder { Style = thin },
                new DiagonalBorder()))
        { Count = 2U };

        // Header font is bold + white on the dark fill.
        fonts.Append(new Font(new Bold(), new FontSize { Val = 11 },
            new Color { Rgb = "FFFFFFFF" }));                                           // 4 header white bold
        fonts.Count = 5U;

        var cellFormats = new CellFormats(
            new CellFormat(),                                                          // 0 default
            new CellFormat(new Alignment { Vertical = VerticalAlignmentValues.Top, WrapText = true })
            {
                FontId = 0U, FillId = 0U, BorderId = 1U, ApplyBorder = true, ApplyAlignment = true
            },                                                                          // 1 data
            new CellFormat(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Center,
                WrapText = true
            })
            {
                FontId = 4U, FillId = 2U, BorderId = 1U,
                ApplyFont = true, ApplyFill = true, ApplyBorder = true, ApplyAlignment = true
            },                                                                          // 2 header
            new CellFormat { FontId = 2U, ApplyFont = true },                           // 3 title
            new CellFormat { FontId = 3U, ApplyFont = true },                           // 4 marking
            new CellFormat { FontId = 1U, ApplyFont = true },                           // 5 banner text
            new CellFormat(new Alignment
            {
                Horizontal = HorizontalAlignmentValues.Center,
                Vertical = VerticalAlignmentValues.Top
            })
            {
                FontId = 0U, BorderId = 1U, ApplyBorder = true, ApplyAlignment = true
            })                                                                          // 6 data number
        { Count = 7U };

        // The named "Normal" cell style must be present, or Excel treats the workbook as missing its
        // default style and offers to "repair" it on open — exactly the kind of prompt we don't want.
        var cellStyles = new CellStyles(
            new CellStyle { Name = "Normal", FormatId = 0U, BuiltinId = 0U })
        { Count = 1U };

        return new Stylesheet(
            fonts,
            fills,
            borders,
            new CellStyleFormats(new CellFormat()) { Count = 1U },
            cellFormats,
            cellStyles);
    }
}
