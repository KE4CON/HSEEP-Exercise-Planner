using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExercisePlanner.DocGen.Tests;

public class DocxPlaceholderFillerTests
{
    private static string FillAndRead(MemoryStream document, Dictionary<string, string> values, out int replaced)
    {
        using (var open = WordprocessingDocument.Open(document, isEditable: true))
        {
            replaced = DocxPlaceholderFiller.Fill(open, values);
            open.Save();
        }

        return TestTemplates.AllText(document);
    }

    [Fact]
    public void A_placeholder_inside_one_run_is_replaced()
    {
        using var document = TestTemplates.DocumentWithRuns("Welcome to [Exercise Name] today.");

        var text = FillAndRead(document, new() { ["[Exercise Name]"] = "Winter Storm" }, out var replaced);

        Assert.Equal(1, replaced);
        Assert.Equal("Welcome to Winter Storm today.", text);
    }

    [Fact]
    public void A_placeholder_split_across_runs_is_still_replaced()
    {
        // This is the case that makes naive run-by-run replacement wrong: Word stores one
        // placeholder as several runs, and the real FEMA header does exactly this.
        using var document = TestTemplates.DocumentWithRuns("Welcome to [Exer", "cise ", "Name] today.");

        var text = FillAndRead(document, new() { ["[Exercise Name]"] = "Winter Storm" }, out var replaced);

        Assert.Equal(1, replaced);
        Assert.Equal("Welcome to Winter Storm today.", text);
    }

    [Fact]
    public void A_placeholder_split_at_the_brackets_is_replaced()
    {
        using var document = TestTemplates.DocumentWithRuns("Sponsored by [", "Sponsor Organization", "]");

        var text = FillAndRead(document, new() { ["[Sponsor Organization]"] = "MCEMA" }, out _);

        Assert.Equal("Sponsored by MCEMA", text);
    }

    [Fact]
    public void Several_placeholders_in_one_paragraph_are_all_replaced()
    {
        using var document = TestTemplates.DocumentWithRuns(
            "This exercise is a [exercise type], planned for [exercise duration] at [exercise location].");

        var text = FillAndRead(document, new()
        {
            ["[exercise type]"] = "Functional Exercise",
            ["[exercise duration]"] = "one day",
            ["[exercise location]"] = "the county EOC"
        }, out var replaced);

        Assert.Equal(3, replaced);
        Assert.Equal("This exercise is a Functional Exercise, planned for one day at the county EOC.", text);
    }

    [Fact]
    public void Text_outside_the_placeholder_keeps_its_own_run_and_formatting()
    {
        // The replacement must not flatten the paragraph into a single run, or bold/italic
        // formatting on the surrounding words would be lost.
        using var document = TestTemplates.DocumentWithRuns("Prefix ", "[Exercise Name]", " suffix");

        using (var open = WordprocessingDocument.Open(document, isEditable: true))
        {
            DocxPlaceholderFiller.Fill(open, new Dictionary<string, string> { ["[Exercise Name]"] = "Cascade" });
            open.Save();
        }

        document.Position = 0;
        using var reopened = WordprocessingDocument.Open(document, isEditable: false);
        var runs = reopened.MainDocumentPart!.Document.Descendants<Run>().ToList();

        Assert.Equal(3, runs.Count);
        Assert.Equal("Prefix ", runs[0].InnerText);
        Assert.Equal("Cascade", runs[1].InnerText);
        Assert.Equal(" suffix", runs[2].InnerText);
    }

    [Fact]
    public void An_unmapped_placeholder_is_left_alone()
    {
        // FEMA's prompt text is more useful to a planner than a blank, so anything we have no
        // value for stays exactly as the template had it.
        using var document = TestTemplates.DocumentWithRuns("[Exercise Name] and [Something We Do Not Fill]");

        var text = FillAndRead(document, new() { ["[Exercise Name]"] = "Cascade" }, out var replaced);

        Assert.Equal(1, replaced);
        Assert.Equal("Cascade and [Something We Do Not Fill]", text);
    }

    [Fact]
    public void A_multi_line_value_becomes_real_line_breaks()
    {
        using var document = TestTemplates.DocumentWithRuns("Objectives: [List exercise objectives]");

        using (var open = WordprocessingDocument.Open(document, isEditable: true))
        {
            DocxPlaceholderFiller.Fill(open, new Dictionary<string, string>
            {
                ["[List exercise objectives]"] = "First objective\nSecond objective"
            });
            open.Save();
        }

        document.Position = 0;
        using var reopened = WordprocessingDocument.Open(document, isEditable: false);

        Assert.Single(reopened.MainDocumentPart!.Document.Descendants<Break>());
        Assert.Contains("First objective", reopened.MainDocumentPart.Document.InnerText, StringComparison.Ordinal);
        Assert.Contains("Second objective", reopened.MainDocumentPart.Document.InnerText, StringComparison.Ordinal);
    }

    [Fact]
    public void Placeholders_are_found_across_every_paragraph()
    {
        using var document = TestTemplates.DocumentWithParagraphs(
        [
            ["[Exercise Name]"],
            ["Some text with [Time] in it"],
            ["[Exercise Name] again"]
        ]);

        using var open = WordprocessingDocument.Open(document, isEditable: false);
        var found = DocxPlaceholderFiller.FindPlaceholders(open);

        Assert.Equal(["[Exercise Name]", "[Time]"], found);
    }

    [Fact]
    public void Filling_with_no_values_changes_nothing()
    {
        using var document = TestTemplates.DocumentWithRuns("[Exercise Name]");

        var text = FillAndRead(document, [], out var replaced);

        Assert.Equal(0, replaced);
        Assert.Equal("[Exercise Name]", text);
    }
}
