using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Fills the parts of the SitMan that repeat — the objectives table, the module sections, the
/// schedule, the participant appendix and the acronym table.
/// </summary>
/// <remarks>
/// These are where "enter once, generate all" actually pays off: an objective typed once appears in
/// the overview list <em>and</em> the objectives table; a module title typed once appears in the
/// module list, its own section heading, and the schedule.
/// <para>
/// Every region follows the same rule: if the exercise has nothing to put there, the template's
/// prompts are left exactly as FEMA wrote them (see D9). Growing an empty section into nothing would
/// destroy the guidance a planner needs to fill it in by hand.
/// </para>
/// </remarks>
internal sealed class SitManRegions
{
    private readonly Exercise _exercise;
    private readonly Func<string, string> _capabilityName;

    public SitManRegions(Exercise exercise, Func<string, string> capabilityName)
    {
        _exercise = exercise;
        _capabilityName = capabilityName;
    }

    public void FillAll(Body body)
    {
        FillObjectivesTable(body);
        FillModuleList(body);
        FillFunctionalGroupList(body);
        FillModuleSections(body);
        FillScheduleTable(body);
        FillParticipantsTable(body);
        FillAcronymsTable(body);
    }

    // ---- Objectives and capabilities table (General Information) ----

    private void FillObjectivesTable(Body body)
        => CommonRegions.FillObjectivesTable(
            body, _exercise.Objectives, SitManPlaceholders.InsertObjective, CapabilityNamesFor);

    private string CapabilityNamesFor(ExerciseObjective objective)
        => objective.CoreCapabilityIds.Count == 0
            ? string.Empty
            : string.Join(", ", objective.CoreCapabilityIds.Select(_capabilityName));

    // ---- "Players will participate in the following N modules" ----

    private void FillModuleList(Body body)
    {
        var modules = _exercise.Scenario.Modules;
        if (modules.Count == 0)
        {
            return;
        }

        // Matches both "[Module name]" and "[Module name, e.g. Incident Notification]" — but not
        // the capitalised "[Module Name]" used in the section headings.
        var bullets = DocxRepeater.ParagraphsContaining(body, "[Module name");
        if (bullets.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(bullets, modules, (clone, module, index) =>
            DocxRepeater.SetText((Paragraph)clone, $"Module {index + 1}: {module.Title}"));
    }

    private void FillFunctionalGroupList(Body body)
    {
        if (_exercise.FunctionalGroups.Count == 0)
        {
            return;
        }

        var bullets = DocxRepeater.ParagraphsContaining(body, "[Functional group");
        if (bullets.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(bullets, _exercise.FunctionalGroups, (clone, group, _) =>
            DocxRepeater.SetText((Paragraph)clone, group.Name));
    }

    // ---- One section per module: scenario events, key issues, questions ----

    private void FillModuleSections(Body body)
    {
        var modules = _exercise.Scenario.Modules;
        if (modules.Count == 0)
        {
            return;
        }

        var blocks = FindModuleBlocks(body);
        if (blocks.Count == 0)
        {
            return;
        }

        DocxRepeater.RepeatBlock(
            blocks[0],
            [.. blocks.Skip(1)],
            modules,
            (clones, module, index) => FillModuleSection(clones, module, index));

        ClearOrphanedModulePrompts(body);
    }

    /// <summary>
    /// Empties any leftover module prompt that sits in a paragraph carrying a section break.
    /// </summary>
    /// <remarks>
    /// Such a paragraph cannot simply be deleted with the rest of its block — the section break
    /// controls page layout for everything before it, and removing it would reflow the document.
    /// So the paragraph stays and its text is cleared, leaving the break intact without a stale
    /// <c>[Provide suggested discussion questions]</c> stranded before the appendices.
    /// </remarks>
    private static void ClearOrphanedModulePrompts(Body body)
    {
        string[] modulePrompts =
        [
            SitManPlaceholders.DiscussionQuestions,
            SitManPlaceholders.DiscussionQuestionsWithPeriod,
            SitManPlaceholders.FirstDiscussionQuestion,
            SitManPlaceholders.KeyIssue,
            SitManPlaceholders.ScenarioEventDetails,
            SitManPlaceholders.MonthDayYear,
            SitManPlaceholders.FunctionalGroupHeading,
            SitManPlaceholders.ModuleNameHeading
        ];

        foreach (var paragraph in body.Descendants<Paragraph>())
        {
            if (!paragraph.Descendants<SectionProperties>().Any())
            {
                continue;
            }

            var text = DocxPlaceholderFiller.ParagraphText(paragraph);

            if (modulePrompts.Any(prompt => text.Contains(prompt, StringComparison.Ordinal)))
            {
                DocxRepeater.SetText(paragraph, string.Empty);
            }
        }
    }

    private void FillModuleSection(IReadOnlyList<OpenXmlElement> block, ScenarioModule module, int index)
    {
        // A cloned block must not carry a duplicate section break with it.
        foreach (var element in block)
        {
            foreach (var section in element.Descendants<SectionProperties>().ToList())
            {
                section.Remove();
            }
        }

        var heading = block.OfType<Paragraph>()
            .FirstOrDefault(p => DocxPlaceholderFiller.ParagraphText(p)
                .Contains(SitManPlaceholders.ModuleNameHeading, StringComparison.Ordinal));

        if (heading is not null)
        {
            DocxRepeater.SetText(heading, $"Module {index + 1}: {module.Title}");
        }

        FillScenarioEvents(block, module);
        FillKeyIssues(block, module);
        FillDiscussions(block, module);
    }

    /// <summary>
    /// Each scenario event is a date/time heading followed by a narrative paragraph, so the
    /// prototype is that pair rather than a single element.
    /// </summary>
    private void FillScenarioEvents(IReadOnlyList<OpenXmlElement> block, ScenarioModule module)
    {
        if (module.Events.Count == 0)
        {
            return;
        }

        var pairs = new List<IReadOnlyList<OpenXmlElement>>();

        foreach (var element in block)
        {
            if (element is not Paragraph paragraph ||
                !DocxPlaceholderFiller.ParagraphText(paragraph)
                    .Contains(SitManPlaceholders.MonthDayYear, StringComparison.Ordinal))
            {
                continue;
            }

            pairs.Add(paragraph.NextSibling() is Paragraph narrative
                ? new OpenXmlElement[] { paragraph, narrative }
                : [paragraph]);
        }

        if (pairs.Count == 0)
        {
            return;
        }

        DocxRepeater.RepeatBlock(pairs[0], [.. pairs.Skip(1)], module.Events, (clones, scenarioEvent, _) =>
        {
            var paragraphs = clones.OfType<Paragraph>().ToList();

            DocxRepeater.SetText(paragraphs[0], FormatEventHeading(scenarioEvent));

            if (paragraphs.Count > 1)
            {
                DocxRepeater.SetText(paragraphs[1], scenarioEvent.Narrative);
            }
        });
    }

    private string FormatEventHeading(ScenarioEvent scenarioEvent)
    {
        var date = scenarioEvent.Date ?? _exercise.StartDate;

        var datePart = date is { } value
            ? ExerciseText.Date(value)
            : SitManPlaceholders.MonthDayYear;

        var timePart = scenarioEvent.Time is { } time
            ? ExerciseText.Time(time)
            : SitManPlaceholders.Time;

        return $"{datePart}: {timePart}";
    }

    private static void FillKeyIssues(IReadOnlyList<OpenXmlElement> block, ScenarioModule module)
    {
        if (module.KeyIssues.Count == 0)
        {
            return;
        }

        var bullets = block.OfType<Paragraph>()
            .Where(p => DocxPlaceholderFiller.ParagraphText(p)
                .Contains(SitManPlaceholders.KeyIssue, StringComparison.Ordinal))
            .Cast<OpenXmlElement>()
            .ToList();

        if (bullets.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(bullets, module.KeyIssues, (clone, issue, _) =>
            DocxRepeater.SetText((Paragraph)clone, issue));
    }

    /// <summary>
    /// The questions block is a functional-group heading followed by that group's numbered
    /// questions, repeated per group.
    /// </summary>
    private void FillDiscussions(IReadOnlyList<OpenXmlElement> block, ScenarioModule module)
    {
        if (module.Discussions.Count == 0)
        {
            return;
        }

        var groupBlocks = new List<List<OpenXmlElement>>();
        List<OpenXmlElement>? current = null;

        foreach (var element in block)
        {
            if (element is Paragraph paragraph &&
                DocxPlaceholderFiller.ParagraphText(paragraph)
                    .Contains(SitManPlaceholders.FunctionalGroupHeading, StringComparison.Ordinal))
            {
                current = [paragraph];
                groupBlocks.Add(current);
            }
            else if (current is not null && element is Paragraph question && IsQuestionPrompt(question))
            {
                current.Add(question);
            }
        }

        if (groupBlocks.Count == 0)
        {
            return;
        }

        DocxRepeater.RepeatBlock(
            groupBlocks[0],
            [.. groupBlocks.Skip(1)],
            module.Discussions,
            (clones, discussion, _) =>
            {
                var paragraphs = clones.OfType<Paragraph>().ToList();

                DocxRepeater.SetText(paragraphs[0], NameOfGroup(discussion.FunctionalGroupId));

                var questionSlots = paragraphs.Skip(1).Cast<OpenXmlElement>().ToList();
                if (questionSlots.Count > 0 && discussion.Questions.Count > 0)
                {
                    DocxRepeater.Repeat(questionSlots, discussion.Questions, (clone, question, _) =>
                        DocxRepeater.SetText((Paragraph)clone, question));
                }
            });
    }

    /// <summary>
    /// All three wordings FEMA uses for a question slot. Missing any one of them breaks the block
    /// boundaries rather than just skipping a slot: an unrecognised paragraph belongs to no group,
    /// so it survives deletion and shows up as a stray prompt after the real questions. Note that
    /// the trailing-period variant is not a substring of the plain one — "questions.]" versus
    /// "questions]" — so it has to be tested separately.
    /// </summary>
    private static bool IsQuestionPrompt(Paragraph paragraph)
    {
        var text = DocxPlaceholderFiller.ParagraphText(paragraph);

        return text.Contains(SitManPlaceholders.DiscussionQuestions, StringComparison.Ordinal)
            || text.Contains(SitManPlaceholders.DiscussionQuestionsWithPeriod, StringComparison.Ordinal)
            || text.Contains(SitManPlaceholders.FirstDiscussionQuestion, StringComparison.Ordinal);
    }

    private string NameOfGroup(Guid? functionalGroupId)
    {
        if (functionalGroupId is not { } id)
        {
            return "All Participants";
        }

        return _exercise.FunctionalGroups.FirstOrDefault(g => g.Id == id)?.Name ?? "All Participants";
    }

    /// <summary>
    /// A module section runs from its heading up to the next module heading, the next appendix, or
    /// a paragraph carrying a section break — section breaks are layout, not content, and must not
    /// be cloned or deleted with a block.
    /// </summary>
    private static IReadOnlyList<IReadOnlyList<OpenXmlElement>> FindModuleBlocks(Body body)
    {
        var elements = body.ChildElements.ToList();

        var starts = new List<int>();
        for (var i = 0; i < elements.Count; i++)
        {
            if (elements[i] is Paragraph paragraph &&
                DocxPlaceholderFiller.ParagraphText(paragraph)
                    .Contains(SitManPlaceholders.ModuleNameHeading, StringComparison.Ordinal))
            {
                starts.Add(i);
            }
        }

        var blocks = new List<IReadOnlyList<OpenXmlElement>>();

        for (var s = 0; s < starts.Count; s++)
        {
            var start = starts[s];
            var limit = s + 1 < starts.Count ? starts[s + 1] : elements.Count;

            var block = new List<OpenXmlElement>();

            for (var i = start; i < limit; i++)
            {
                var element = elements[i];

                if (element.Descendants<SectionProperties>().Any())
                {
                    break;
                }

                if (i > start && IsHeading1(element))
                {
                    break;
                }

                block.Add(element);
            }

            blocks.Add(block);
        }

        return blocks;
    }

    private static bool IsHeading1(OpenXmlElement element)
        => element is Paragraph paragraph &&
           paragraph.ParagraphProperties?.ParagraphStyleId?.Val?.Value is "Heading1";

    // ---- Appendix A: schedule ----

    private void FillScheduleTable(Body body)
        => CommonRegions.FillScheduleTable(body, _exercise, SitManPlaceholders.Time);

    // ---- Appendix B: participating organizations ----

    private void FillParticipantsTable(Body body)
        => CommonRegions.FillParticipantsTable(body, _exercise, SitManPlaceholders.FederalParticipant);

    // ---- Appendix D: acronyms ----

    private void FillAcronymsTable(Body body)
        => CommonRegions.FillAcronymsTable(body, _exercise, SitManPlaceholders.Acronym);
}
