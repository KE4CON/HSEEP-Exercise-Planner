using System.Text;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Replaces the bracketed placeholders in a FEMA HSEEP <c>.docx</c> template with values from the
/// exercise.
/// </summary>
/// <remarks>
/// <para>
/// The templates carry no content controls and no form fields — fill-in points are ordinary text
/// like <c>[Exercise Name]</c>. Two things make naive string replacement wrong, and this class
/// exists to handle both:
/// </para>
/// <list type="number">
///   <item>
///   <b>Word splits placeholders across runs.</b> A single <c>[Exercise Name]</c> can be stored as
///   <c>[Exer</c> + <c>cise Name]</c> in two <c>w:t</c> elements, usually because of an edit or a
///   spell-check marker. Replacing run by run silently misses those and ships a document with the
///   placeholder still visible. So matching happens on the paragraph's whole text, and the result is
///   written back across exactly the runs the match covered — which keeps any formatting on the
///   surrounding text intact instead of flattening the paragraph.
///   </item>
///   <item>
///   <b>Placeholders live in headers and footers too</b>, not just the body. The SitMan's footers
///   carry the sponsor organization and the protective marking, so every part of the package is
///   processed.
///   </item>
/// </list>
/// </remarks>
public static class DocxPlaceholderFiller
{
    /// <summary>
    /// Matches a bracketed placeholder that does not itself contain brackets.
    /// </summary>
    /// <remarks>
    /// The length bound stops a stray <c>[</c> from pairing with a <c>]</c> much later in a
    /// paragraph and swallowing real content. It has to be generous: FEMA's longest SitMan prompt
    /// runs to nearly 300 characters, and a bound below that silently makes those placeholders
    /// invisible rather than failing loudly.
    /// </remarks>
    private static readonly Regex PlaceholderPattern = new(
        @"\[[^\[\]]{1,500}\]",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    /// <summary>
    /// Replaces every placeholder that <paramref name="values"/> has an entry for, across the body,
    /// headers, and footers.
    /// </summary>
    /// <returns>How many placeholder occurrences were replaced.</returns>
    public static int Fill(WordprocessingDocument document, IReadOnlyDictionary<string, string> values)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count == 0)
        {
            return 0;
        }

        var replaced = 0;

        // Materialised first: filling a multi-line value adds sibling paragraphs, which would
        // otherwise mutate the collection being walked.
        foreach (var paragraph in AllParagraphs(document).ToList())
        {
            replaced += FillParagraph(paragraph, values);
        }

        return replaced;
    }

    /// <summary>
    /// Every distinct placeholder still present in the document, in first-seen order. Used to prove
    /// a generator leaves nothing unfilled, and to discover what a template expects.
    /// </summary>
    public static IReadOnlyList<string> FindPlaceholders(WordprocessingDocument document)
    {
        ArgumentNullException.ThrowIfNull(document);

        var found = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var paragraph in AllParagraphs(document))
        {
            foreach (Match match in PlaceholderPattern.Matches(ParagraphText(paragraph)))
            {
                if (seen.Add(match.Value))
                {
                    found.Add(match.Value);
                }
            }
        }

        return found;
    }

    /// <summary>
    /// Replaces every placeholder <paramref name="values"/> covers, within one element (a
    /// paragraph, a table row, a cloned section) rather than the whole document.
    /// </summary>
    public static int Fill(OpenXmlElement element, IReadOnlyDictionary<string, string> values)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(values);

        var replaced = 0;

        foreach (var paragraph in element.Descendants<Paragraph>().Concat(AsParagraph(element)).ToList())
        {
            replaced += FillParagraph(paragraph, values);
        }

        return replaced;
    }

    /// <summary>
    /// Replaces literal text that is not a bracketed placeholder — FEMA hard-codes "Module 1:" into
    /// its module headings, so cloning a module section means rewriting the number too.
    /// </summary>
    public static bool ReplaceLiteral(OpenXmlElement element, string search, string replacement)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentException.ThrowIfNullOrEmpty(search);
        ArgumentNullException.ThrowIfNull(replacement);

        var changed = false;

        foreach (var paragraph in element.Descendants<Paragraph>().Concat(AsParagraph(element)))
        {
            var texts = paragraph.Descendants<Text>().ToList();
            if (texts.Count == 0)
            {
                continue;
            }

            var full = string.Concat(texts.Select(t => t.Text));
            var index = full.IndexOf(search, StringComparison.Ordinal);

            if (index < 0)
            {
                continue;
            }

            ApplyReplacement(texts, index, search.Length, replacement);
            changed = true;
        }

        return changed;
    }

    private static IEnumerable<Paragraph> AsParagraph(OpenXmlElement element)
        => element is Paragraph paragraph ? [paragraph] : [];

    /// <summary>
    /// Left-aligns a filled value sitting in a justified table cell.
    /// </summary>
    /// <remarks>
    /// FEMA justifies the overview table's cells. Word stretches every line of a justified
    /// paragraph except its last, so any value long enough to wrap — a point of contact, a scope
    /// statement — comes out with its first line spread across the cell and gaping holes between
    /// the words. Justified text in a narrow column is a typography flaw rather than doctrine, and
    /// the value is ours rather than FEMA's, so we straighten it.
    /// <para>
    /// Deliberately narrow: only inside a table cell, and only where the alignment is actually
    /// <c>both</c>. A centred or already-left cell keeps what the template gave it, and FEMA's
    /// prose paragraphs outside tables stay justified as written.
    /// </para>
    /// </remarks>
    public static void LeftAlignJustifiedTableValue(Paragraph paragraph)
    {
        ArgumentNullException.ThrowIfNull(paragraph);

        if (!paragraph.Ancestors<TableCell>().Any())
        {
            return;
        }

        var justification = paragraph.ParagraphProperties?.GetFirstChild<Justification>();

        if (justification?.Val?.Value == JustificationValues.Both)
        {
            justification.Val = JustificationValues.Left;
        }
    }

    /// <summary>
    /// Removes the yellow highlighting FEMA puts on text that is waiting to be replaced.
    /// </summary>
    /// <remarks>
    /// The templates highlight every fill-in point so a human author can find them. Once we have
    /// put a real value there the highlight is actively misleading — the finished document would
    /// arrive looking like it still needed filling in. Prompts we deliberately leave alone (D9)
    /// keep their highlight, which is exactly right: those really are still waiting for the planner.
    /// </remarks>
    public static void ClearFillHighlight(Paragraph paragraph)
    {
        ArgumentNullException.ThrowIfNull(paragraph);

        foreach (var highlight in paragraph.Descendants<Highlight>().ToList())
        {
            highlight.Remove();
        }
    }

    /// <summary>The visible text of a paragraph, with its runs joined back together.</summary>
    public static string ParagraphText(Paragraph paragraph)
    {
        ArgumentNullException.ThrowIfNull(paragraph);

        var builder = new StringBuilder();
        foreach (var text in paragraph.Descendants<Text>())
        {
            builder.Append(text.Text);
        }

        return builder.ToString();
    }

    private static IEnumerable<Paragraph> AllParagraphs(WordprocessingDocument document)
    {
        var main = document.MainDocumentPart
            ?? throw new InvalidOperationException("The document has no main part; it is not a Word document.");

        foreach (var paragraph in main.Document.Descendants<Paragraph>())
        {
            yield return paragraph;
        }

        foreach (var header in main.HeaderParts)
        {
            foreach (var paragraph in header.Header.Descendants<Paragraph>())
            {
                yield return paragraph;
            }
        }

        foreach (var footer in main.FooterParts)
        {
            foreach (var paragraph in footer.Footer.Descendants<Paragraph>())
            {
                yield return paragraph;
            }
        }
    }

    private static int FillParagraph(Paragraph paragraph, IReadOnlyDictionary<string, string> values)
    {
        var texts = paragraph.Descendants<Text>().ToList();
        if (texts.Count == 0)
        {
            return 0;
        }

        var full = string.Concat(texts.Select(t => t.Text));
        if (!full.Contains('[', StringComparison.Ordinal))
        {
            return 0;
        }

        var matches = PlaceholderPattern.Matches(full)
            .Where(m => values.ContainsKey(m.Value))
            .ToList();

        if (matches.Count == 0)
        {
            return 0;
        }

        // Work right to left so earlier offsets stay valid as text lengths change.
        foreach (var match in matches.OrderByDescending(m => m.Index))
        {
            ApplyReplacement(texts, match.Index, match.Length, values[match.Value]);
        }

        ClearFillHighlight(paragraph);
        LeftAlignJustifiedTableValue(paragraph);

        // Split last, so the paragraphs it clones inherit the cleaned-up formatting.
        SplitOnNewlines(paragraph);

        return matches.Count;
    }

    /// <summary>
    /// Writes <paramref name="replacement"/> over the character range
    /// [<paramref name="start"/>, start + <paramref name="length"/>) of the paragraph, which may
    /// span several runs. The replacement lands in the first covered run so it inherits that run's
    /// formatting; the covered characters are removed from the rest.
    /// </summary>
    private static void ApplyReplacement(List<Text> texts, int start, int length, string replacement)
    {
        var end = start + length;
        var cursor = 0;
        var placed = false;

        foreach (var text in texts)
        {
            var runStart = cursor;
            var runEnd = cursor + text.Text.Length;
            cursor = runEnd;

            if (runEnd <= start || runStart >= end)
            {
                continue;
            }

            var localStart = Math.Max(start - runStart, 0);
            var localEnd = Math.Min(end - runStart, text.Text.Length);

            var before = text.Text[..localStart];
            var after = text.Text[localEnd..];

            text.Text = placed ? before + after : before + replacement + after;

            // Leading/trailing spaces around a placeholder are meaningful; without this Word
            // collapses them away.
            text.Space = SpaceProcessingModeValues.Preserve;

            placed = true;
        }
    }

    /// <summary>
    /// Splits a paragraph holding a multi-line value into one paragraph per line.
    /// </summary>
    /// <remarks>
    /// The obvious alternative — a <c>w:br</c> line break inside the one paragraph — renders badly
    /// in these templates. FEMA justifies the overview paragraphs (<c>w:jc = both</c>), and Word
    /// stretches every line of a justified paragraph <em>except its last</em>. A line break makes
    /// the text before it a non-final line, so a short entry like "Operational Communications" gets
    /// spread across the full column width with a gaping hole in the middle. One paragraph per
    /// item makes each line a last line, so none of them are stretched.
    /// </remarks>
    private static void SplitOnNewlines(Paragraph paragraph)
    {
        var full = ParagraphText(paragraph);
        if (!full.Contains('\n', StringComparison.Ordinal))
        {
            return;
        }

        var lines = full.Split('\n');
        SetParagraphText(paragraph, lines[0]);

        var previous = paragraph;
        for (var i = 1; i < lines.Length; i++)
        {
            var clone = (Paragraph)paragraph.CloneNode(deep: true);
            SetParagraphText(clone, lines[i]);
            previous.InsertAfterSelf(clone);
            previous = clone;
        }
    }

    /// <summary>
    /// Replaces a paragraph's text, keeping its style and the formatting of its first run.
    /// </summary>
    private static void SetParagraphText(Paragraph paragraph, string text)
    {
        var texts = paragraph.Descendants<Text>().ToList();
        if (texts.Count == 0)
        {
            return;
        }

        texts[0].Text = text;
        texts[0].Space = SpaceProcessingModeValues.Preserve;

        for (var i = 1; i < texts.Count; i++)
        {
            texts[i].Text = string.Empty;
        }
    }
}
