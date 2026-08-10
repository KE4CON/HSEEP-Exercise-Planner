using System.Globalization;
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
    {
        if (_exercise.Objectives.Count == 0)
        {
            return;
        }

        var rows = DocxRepeater.RowsContaining(body, SitManPlaceholders.InsertObjective);
        if (rows.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(rows, _exercise.Objectives, (clone, objective, _) =>
        {
            var cells = DocxRepeater.CellParagraphs(clone);
            if (cells.Count < 2)
            {
                return;
            }

            DocxRepeater.SetText(cells[0], objective.Statement);
            DocxRepeater.SetText(cells[1], CapabilityNamesFor(objective));
        });
    }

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
            ? value.ToString("MMMM d, yyyy", CultureInfo.InvariantCulture)
            : SitManPlaceholders.MonthDayYear;

        var timePart = scenarioEvent.Time is { } time
            ? FormatTime(time)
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
    {
        if (_exercise.Schedule.Count == 0)
        {
            return;
        }

        var rows = DocxRepeater.RowsContaining(body, SitManPlaceholders.Time);
        if (rows.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(rows, _exercise.Schedule, (clone, item, _) =>
        {
            var cells = DocxRepeater.CellParagraphs(clone);
            if (cells.Count < 2)
            {
                return;
            }

            DocxRepeater.SetText(cells[0], FormatTimeRange(item));
            DocxRepeater.SetText(cells[1], DescribeScheduleItem(item));
        });
    }

    private string DescribeScheduleItem(ScheduleItem item)
    {
        if (item.ModuleId is { } moduleId)
        {
            var modules = _exercise.Scenario.Modules;
            var index = -1;

            for (var i = 0; i < modules.Count; i++)
            {
                if (modules[i].Id == moduleId)
                {
                    index = i;
                    break;
                }
            }

            if (index >= 0)
            {
                return $"Module {index + 1}: {modules[index].Title}";
            }
        }

        return item.Activity ?? string.Empty;
    }

    private static string FormatTimeRange(ScheduleItem item)
    {
        if (item.StartTime is not { } start)
        {
            return string.Empty;
        }

        return item.EndTime is { } end
            ? $"{FormatTime(start)} – {FormatTime(end)}"
            : FormatTime(start);
    }

    private static string FormatTime(TimeOnly time)
        => time.ToString("h:mm tt", CultureInfo.InvariantCulture);

    // ---- Appendix B: participating organizations ----

    private void FillParticipantsTable(Body body)
    {
        if (_exercise.Organizations.Count == 0)
        {
            return;
        }

        var participantRows = DocxRepeater.RowsContaining(body, SitManPlaceholders.FederalParticipant);
        if (participantRows.Count == 0)
        {
            return;
        }

        var table = participantRows[0].Ancestors<Table>().FirstOrDefault();
        if (table is null)
        {
            return;
        }

        var rows = table.Elements<TableRow>().ToList();
        var firstParticipantIndex = rows.IndexOf(participantRows[0]);

        // The row above the first participant is the group heading ("Federal").
        if (firstParticipantIndex < 1)
        {
            return;
        }

        var headingPrototype = rows[firstParticipantIndex - 1];
        var participantPrototype = participantRows[0];
        var anchor = headingPrototype;

        foreach (var group in GroupOrganizations())
        {
            var headingClone = (TableRow)headingPrototype.CloneNode(deep: true);
            anchor.InsertBeforeSelf(headingClone);
            DocxRepeater.SetText(DocxRepeater.CellParagraphs(headingClone)[0], group.Key);

            foreach (var organization in group.Value)
            {
                var rowClone = (TableRow)participantPrototype.CloneNode(deep: true);
                anchor.InsertBeforeSelf(rowClone);
                DocxRepeater.SetText(DocxRepeater.CellParagraphs(rowClone)[0], DescribeOrganization(organization));
            }
        }

        // Everything from the original first group heading onwards was template scaffolding.
        foreach (var row in rows.Skip(firstParticipantIndex - 1))
        {
            row.Remove();
        }
    }

    private static string DescribeOrganization(ParticipatingOrganization organization)
        => string.IsNullOrWhiteSpace(organization.Acronym)
            ? organization.Name
            : $"{organization.Name} ({organization.Acronym})";

    /// <summary>
    /// Groups the participating organizations the way HSEEP documents present them: by level of
    /// government, with local organizations gathered under their own named jurisdiction.
    /// </summary>
    private IReadOnlyList<KeyValuePair<string, List<ParticipatingOrganization>>> GroupOrganizations()
    {
        var groups = new List<KeyValuePair<string, List<ParticipatingOrganization>>>();

        void AddGroup(string name, IEnumerable<ParticipatingOrganization> organizations)
        {
            var list = organizations.ToList();
            if (list.Count > 0)
            {
                groups.Add(new KeyValuePair<string, List<ParticipatingOrganization>>(name, list));
            }
        }

        AddGroup("Federal", _exercise.Organizations.Where(o => o.Level == OrganizationLevel.Federal));
        AddGroup("State", _exercise.Organizations.Where(o => o.Level == OrganizationLevel.State));
        AddGroup("Tribal", _exercise.Organizations.Where(o => o.Level == OrganizationLevel.Tribal));
        AddGroup("Territorial", _exercise.Organizations.Where(o => o.Level == OrganizationLevel.Territorial));

        var local = _exercise.Organizations.Where(o => o.Level == OrganizationLevel.Local).ToList();
        foreach (var jurisdiction in local
            .Select(o => o.Jurisdiction)
            .Where(j => !string.IsNullOrWhiteSpace(j))
            .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            AddGroup(
                jurisdiction!,
                local.Where(o => string.Equals(o.Jurisdiction, jurisdiction, StringComparison.OrdinalIgnoreCase)));
        }

        AddGroup("Local", local.Where(o => string.IsNullOrWhiteSpace(o.Jurisdiction)));
        AddGroup(
            "Non-Governmental Organizations",
            _exercise.Organizations.Where(o => o.Level == OrganizationLevel.NonGovernmental));
        AddGroup("Private Sector", _exercise.Organizations.Where(o => o.Level == OrganizationLevel.PrivateSector));
        AddGroup(
            "Other Participating Organizations",
            _exercise.Organizations.Where(o => o.Level == OrganizationLevel.Unspecified));

        return groups;
    }

    // ---- Appendix D: acronyms ----

    private void FillAcronymsTable(Body body)
    {
        var rows = DocxRepeater.RowsContaining(body, SitManPlaceholders.Acronym);
        if (rows.Count == 0)
        {
            return;
        }

        var table = rows[0].Ancestors<Table>().FirstOrDefault();
        if (table is null)
        {
            return;
        }

        // FEMA already seeds the generic HSEEP terms (HSEEP, SitMan, TTX). Skip anything the
        // template has covered so the appendix does not list the same acronym twice.
        var alreadyListed = table.Elements<TableRow>()
            .Except(rows)
            .Select(row => DocxRepeater.CellParagraphs(row) is { Count: > 0 } cells
                ? DocxPlaceholderFiller.ParagraphText(cells[0]).Trim()
                : string.Empty)
            .Where(text => text.Length > 0)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var entries = ExerciseAcronyms.For(_exercise)
            .Where(entry => !alreadyListed.Contains(entry.Acronym))
            .ToList();

        if (entries.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(rows, entries, (clone, entry, _) =>
        {
            var cells = DocxRepeater.CellParagraphs(clone);
            if (cells.Count < 2)
            {
                return;
            }

            DocxRepeater.SetText(cells[0], entry.Acronym);
            DocxRepeater.SetText(cells[1], entry.Term);
        });
    }
}
