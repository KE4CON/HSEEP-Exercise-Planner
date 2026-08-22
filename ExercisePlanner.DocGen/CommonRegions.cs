using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Fills the repeating tables that FEMA reuses verbatim across its HSEEP templates — the objectives
/// table, the schedule, the participating-organizations appendix and the acronym list.
/// </summary>
/// <remarks>
/// The SitMan, the ExPlan and the C/E Handbook all carry these same four tables with the same
/// bracketed prompts, so the row-cloning logic lives here once. Each document passes in its own
/// placeholder strings rather than this class hard-coding them: the strings are near-identical between
/// templates but not guaranteed to be, and keeping them owned by each document is what lets each
/// document's completeness test still prove it accounts for every prompt in its own template.
/// <para>
/// Every method leaves the template untouched when the exercise has nothing to put in the table, so
/// FEMA's prompts survive as guidance for a planner to fill in by hand (D9).
/// </para>
/// </remarks>
internal static class CommonRegions
{
    /// <summary>Fills the two-column "objective → aligned capability" table.</summary>
    public static void FillObjectivesTable(
        Body body,
        IReadOnlyList<ExerciseObjective> objectives,
        string objectivePlaceholder,
        Func<ExerciseObjective, string> capabilityNames)
    {
        if (objectives.Count == 0)
        {
            return;
        }

        var rows = DocxRepeater.RowsContaining(body, objectivePlaceholder);
        if (rows.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(rows, objectives, (clone, objective, _) =>
        {
            var cells = DocxRepeater.CellParagraphs(clone);
            if (cells.Count < 2)
            {
                return;
            }

            DocxRepeater.SetText(cells[0], objective.Statement);
            DocxRepeater.SetText(cells[1], capabilityNames(objective));
        });
    }

    /// <summary>Fills the schedule/agenda table, naming any slot that runs a module from the module.</summary>
    public static void FillScheduleTable(Body body, Exercise exercise, string timePlaceholder)
    {
        if (exercise.Schedule.Count == 0)
        {
            return;
        }

        var rows = DocxRepeater.RowsContaining(body, timePlaceholder);
        if (rows.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(rows, exercise.Schedule, (clone, item, _) =>
        {
            var cells = DocxRepeater.CellParagraphs(clone);
            if (cells.Count < 2)
            {
                return;
            }

            DocxRepeater.SetText(cells[0], FormatTimeRange(item));
            DocxRepeater.SetText(cells[1], DescribeScheduleItem(exercise, item));
        });
    }

    private static string DescribeScheduleItem(Exercise exercise, ScheduleItem item)
    {
        if (item.ModuleId is { } moduleId)
        {
            var modules = exercise.Scenario.Modules;

            for (var i = 0; i < modules.Count; i++)
            {
                if (modules[i].Id == moduleId)
                {
                    return $"Module {i + 1}: {modules[i].Title}";
                }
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
            ? $"{ExerciseText.Time(start)} – {ExerciseText.Time(end)}"
            : ExerciseText.Time(start);
    }

    /// <summary>
    /// Fills the participating-organizations appendix, grouped by level of government with local
    /// organizations gathered under their own named jurisdiction.
    /// </summary>
    public static void FillParticipantsTable(Body body, Exercise exercise, string federalParticipantPlaceholder)
    {
        if (exercise.Organizations.Count == 0)
        {
            return;
        }

        var participantRows = DocxRepeater.RowsContaining(body, federalParticipantPlaceholder);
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

        foreach (var group in GroupOrganizations(exercise))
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

    private static IReadOnlyList<KeyValuePair<string, List<ParticipatingOrganization>>> GroupOrganizations(
        Exercise exercise)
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

        AddGroup("Federal", exercise.Organizations.Where(o => o.Level == OrganizationLevel.Federal));
        AddGroup("State", exercise.Organizations.Where(o => o.Level == OrganizationLevel.State));
        AddGroup("Tribal", exercise.Organizations.Where(o => o.Level == OrganizationLevel.Tribal));
        AddGroup("Territorial", exercise.Organizations.Where(o => o.Level == OrganizationLevel.Territorial));

        var local = exercise.Organizations.Where(o => o.Level == OrganizationLevel.Local).ToList();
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
            exercise.Organizations.Where(o => o.Level == OrganizationLevel.NonGovernmental));
        AddGroup("Private Sector", exercise.Organizations.Where(o => o.Level == OrganizationLevel.PrivateSector));
        AddGroup(
            "Other Participating Organizations",
            exercise.Organizations.Where(o => o.Level == OrganizationLevel.Unspecified));

        return groups;
    }

    /// <summary>
    /// Fills the acronym appendix from the exercise, skipping any acronym FEMA has already seeded so
    /// the list never shows the same abbreviation twice.
    /// </summary>
    public static void FillAcronymsTable(
        Body body,
        Exercise exercise,
        string acronymPlaceholder)
    {
        var rows = DocxRepeater.RowsContaining(body, acronymPlaceholder);
        if (rows.Count == 0)
        {
            return;
        }

        var table = rows[0].Ancestors<Table>().FirstOrDefault();
        if (table is null)
        {
            return;
        }

        var alreadyListed = table.Elements<TableRow>()
            .Except(rows)
            .Select(row => DocxRepeater.CellParagraphs(row) is { Count: > 0 } cells
                ? DocxPlaceholderFiller.ParagraphText(cells[0]).Trim()
                : string.Empty)
            .Where(text => text.Length > 0)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var entries = ExerciseAcronyms.For(exercise)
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
