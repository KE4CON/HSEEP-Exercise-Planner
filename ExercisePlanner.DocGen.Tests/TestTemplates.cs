using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExercisePlanner.DocGen.Tests;

/// <summary>Locates the committed FEMA template library, and builds small documents to test against.</summary>
internal static class TestTemplates
{
    /// <summary>
    /// The committed template library. Found by walking up from the test binaries to the folder
    /// holding the solution, rather than copying 10 MB of templates into every test output folder.
    /// </summary>
    public static string LibraryDirectory { get; } = FindLibraryDirectory();

    private static string FindLibraryDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (directory.GetFiles("ExercisePlanner.slnx").Length > 0)
            {
                return Path.Combine(directory.FullName, "templates", "hseep-2020");
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not find the solution root above '{AppContext.BaseDirectory}', so the FEMA template "
            + "library could not be located.");
    }

    /// <summary>
    /// A one-paragraph document whose text is split across the given runs, so a test can reproduce
    /// the way Word breaks a placeholder into pieces.
    /// </summary>
    public static MemoryStream DocumentWithRuns(params string[] runTexts)
        => DocumentWithParagraphs([runTexts]);

    /// <summary>A document where each item is one paragraph, itself split into the given runs.</summary>
    public static MemoryStream DocumentWithParagraphs(IReadOnlyList<string[]> paragraphs)
    {
        var stream = new MemoryStream();

        using (var document = WordprocessingDocument.Create(stream, WordprocessingDocumentType.Document))
        {
            var body = new Body();

            foreach (var runTexts in paragraphs)
            {
                var paragraph = new Paragraph();

                foreach (var runText in runTexts)
                {
                    paragraph.AppendChild(new Run(
                        new Text(runText) { Space = SpaceProcessingModeValues.Preserve }));
                }

                body.AppendChild(paragraph);
            }

            document.AddMainDocumentPart().Document = new Document(body);
        }

        stream.Position = 0;
        return stream;
    }

    /// <summary>The visible text of every paragraph in the body, headers and footers.</summary>
    public static IReadOnlyList<string> AllParagraphText(Stream documentStream)
    {
        documentStream.Position = 0;

        using var document = WordprocessingDocument.Open(documentStream, isEditable: false);
        var main = document.MainDocumentPart!;

        var paragraphs = main.Document.Descendants<Paragraph>()
            .Concat(main.HeaderParts.SelectMany(h => h.Header.Descendants<Paragraph>()))
            .Concat(main.FooterParts.SelectMany(f => f.Footer.Descendants<Paragraph>()));

        return [.. paragraphs.Select(DocxPlaceholderFiller.ParagraphText)];
    }

    /// <summary>All text in the document, joined — for simple "does it contain" assertions.</summary>
    public static string AllText(Stream documentStream)
        => string.Join("\n", AllParagraphText(documentStream));
}
