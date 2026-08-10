using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Grows and shrinks the repeating parts of a template — table rows, bullet lists, whole module
/// sections — to match how many items the exercise actually has.
/// </summary>
/// <remarks>
/// <para>
/// FEMA's templates hard-code a fixed number of slots: five objective rows, three module sections,
/// four functional-group bullets, five acronym rows. Substitution alone can only fill what is there,
/// which is why a planner with two objectives is left staring at three leftover
/// <c>[Insert objective]</c> prompts — and one with six has nowhere to put the sixth.
/// </para>
/// <para>
/// The approach is the same everywhere: take the template's first slot as a <em>prototype</em>, deep
/// clone it once per real item, and delete every original slot afterwards. Cloning rather than
/// building elements from scratch is what keeps FEMA's styling, numbering, and table borders intact,
/// which is the whole point of filling their template instead of recreating it (F5).
/// </para>
/// </remarks>
public static class DocxRepeater
{
    /// <summary>
    /// Replaces a run of prototype elements with one clone of the prototype per item.
    /// </summary>
    /// <param name="prototype">
    /// The template's slots, in document order. The first is cloned; all of them are removed at the
    /// end. Must be siblings.
    /// </param>
    /// <param name="items">What to repeat over. If empty, every slot is simply removed.</param>
    /// <param name="fill">Populates one set of cloned elements for one item.</param>
    /// <returns>How many clones were produced.</returns>
    public static int Repeat<TItem>(
        IReadOnlyList<OpenXmlElement> prototype,
        IReadOnlyList<TItem> items,
        Action<OpenXmlElement, TItem, int> fill)
    {
        ArgumentNullException.ThrowIfNull(prototype);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(fill);

        if (prototype.Count == 0)
        {
            return 0;
        }

        var anchor = prototype[0];

        for (var i = 0; i < items.Count; i++)
        {
            var clone = anchor.CloneNode(deep: true);

            // Insert before the prototype so clones come out in order and the prototype stays put
            // as the insertion point for the next one.
            anchor.InsertBeforeSelf(clone);

            fill(clone, items[i], i);
        }

        foreach (var element in prototype)
        {
            element.Remove();
        }

        return items.Count;
    }

    /// <summary>
    /// The same, for a prototype made of several consecutive elements — one module section is a
    /// heading plus everything under it.
    /// </summary>
    /// <param name="prototypeBlock">The consecutive elements making up one slot.</param>
    /// <param name="extraBlocks">Further slots in the template, removed without being filled.</param>
    public static int RepeatBlock<TItem>(
        IReadOnlyList<OpenXmlElement> prototypeBlock,
        IReadOnlyList<IReadOnlyList<OpenXmlElement>> extraBlocks,
        IReadOnlyList<TItem> items,
        Action<IReadOnlyList<OpenXmlElement>, TItem, int> fill)
    {
        ArgumentNullException.ThrowIfNull(prototypeBlock);
        ArgumentNullException.ThrowIfNull(extraBlocks);
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(fill);

        if (prototypeBlock.Count == 0)
        {
            return 0;
        }

        var anchor = prototypeBlock[0];

        for (var i = 0; i < items.Count; i++)
        {
            var clones = new List<OpenXmlElement>(prototypeBlock.Count);

            foreach (var element in prototypeBlock)
            {
                var clone = element.CloneNode(deep: true);
                anchor.InsertBeforeSelf(clone);
                clones.Add(clone);
            }

            fill(clones, items[i], i);
        }

        foreach (var element in extraBlocks.SelectMany(block => block).Concat(prototypeBlock))
        {
            element.Remove();
        }

        return items.Count;
    }

    /// <summary>Every table row whose text contains <paramref name="placeholder"/>.</summary>
    public static IReadOnlyList<TableRow> RowsContaining(OpenXmlElement root, string placeholder)
    {
        ArgumentNullException.ThrowIfNull(root);

        return [.. root.Descendants<TableRow>().Where(row => Contains(row, placeholder))];
    }

    /// <summary>Every paragraph whose text contains <paramref name="placeholder"/>.</summary>
    public static IReadOnlyList<Paragraph> ParagraphsContaining(OpenXmlElement root, string placeholder)
    {
        ArgumentNullException.ThrowIfNull(root);

        return [.. root.Descendants<Paragraph>().Where(paragraph => Contains(paragraph, placeholder))];
    }

    /// <summary>The paragraphs of a table row's cells, in order.</summary>
    public static IReadOnlyList<Paragraph> CellParagraphs(OpenXmlElement row)
    {
        ArgumentNullException.ThrowIfNull(row);

        return [.. row.Descendants<TableCell>().Select(cell => cell.Descendants<Paragraph>().First())];
    }

    /// <summary>
    /// Replaces a paragraph's entire text with <paramref name="text"/>, keeping its style and the
    /// formatting of its first run.
    /// </summary>
    public static void SetText(Paragraph paragraph, string text)
    {
        ArgumentNullException.ThrowIfNull(paragraph);
        ArgumentNullException.ThrowIfNull(text);

        // A cloned slot carries FEMA's "replace me" highlighting with it; now that it holds a real
        // value, that has to go — as does justification that would stretch it across a cell.
        DocxPlaceholderFiller.ClearFillHighlight(paragraph);
        DocxPlaceholderFiller.LeftAlignJustifiedTableValue(paragraph);

        var texts = paragraph.Descendants<Text>().ToList();

        if (texts.Count == 0)
        {
            var run = paragraph.AppendChild(new Run());
            run.AppendChild(new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            return;
        }

        texts[0].Text = text;
        texts[0].Space = SpaceProcessingModeValues.Preserve;

        for (var i = 1; i < texts.Count; i++)
        {
            texts[i].Text = string.Empty;
        }
    }

    private static bool Contains(OpenXmlElement element, string placeholder)
        => element.Descendants<Paragraph>()
            .Concat(element is Paragraph paragraph ? [paragraph] : [])
            .Any(p => DocxPlaceholderFiller.ParagraphText(p).Contains(placeholder, StringComparison.Ordinal));
}
