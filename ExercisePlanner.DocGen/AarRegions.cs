using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Fills the repeating parts of the AAR/IP — the core-capability performance table, the Improvement
/// Plan matrix, and the participant appendix.
/// </summary>
/// <remarks>
/// The performance table (objective → capability, with the P/S/M/U rating columns left for the
/// evaluator) and the participant appendix reuse <see cref="CommonRegions"/>. The Improvement Plan
/// matrix is the AAR/IP's own: one row per corrective action, grouped under its area-for-improvement
/// finding and capability — the "finding → corrective action → owner → due date" chain the product
/// tracks to closure across exercises.
/// </remarks>
internal sealed class AarRegions
{
    private readonly Exercise _exercise;
    private readonly Func<string, string> _capabilityName;

    public AarRegions(Exercise exercise, Func<string, string> capabilityName)
    {
        _exercise = exercise;
        _capabilityName = capabilityName;
    }

    public void FillAll(Body body)
    {
        CommonRegions.FillObjectivesTable(
            body, _exercise.Objectives, AarPlaceholders.CapabilitySlot, CapabilityNamesFor);
        FillImprovementPlan(body);
        CommonRegions.FillParticipantsTable(body, _exercise, AarPlaceholders.FederalParticipant);
    }

    private string CapabilityNamesFor(ExerciseObjective objective)
        => objective.CoreCapabilityIds.Count == 0
            ? string.Empty
            : string.Join(", ", objective.CoreCapabilityIds.Select(_capabilityName));

    // ---- Improvement Plan matrix ----

    private void FillImprovementPlan(Body body)
    {
        var areas = _exercise.Findings.Where(f => f.Kind == FindingKind.AreaForImprovement).ToList();
        if (areas.Count == 0)
        {
            return;
        }

        var sampleRows = DocxRepeater.RowsContaining(body, AarPlaceholders.CorrectiveAction1);
        if (sampleRows.Count == 0)
        {
            return;
        }

        var table = sampleRows[0].Ancestors<Table>().FirstOrDefault();
        if (table is null)
        {
            return;
        }

        var rows = table.Elements<TableRow>().ToList();
        if (rows.Count < 2)
        {
            return;
        }

        var prototype = rows[1];
        var entries = BuildEntries(areas);

        foreach (var entry in entries)
        {
            var clone = (TableRow)prototype.CloneNode(deep: true);
            prototype.InsertBeforeSelf(clone);
            FillMatrixRow(DocxRepeater.CellParagraphs(clone), entry);
        }

        // Everything after the header row was FEMA's sample; the real rows now sit above it.
        foreach (var sampleRow in rows.Skip(1))
        {
            sampleRow.Remove();
        }
    }

    /// <summary>One Improvement Plan row: an area for improvement paired with one corrective action.</summary>
    private readonly record struct MatrixEntry(
        string Capability,
        string AreaForImprovement,
        string CorrectiveAction,
        string ResponsibleOrganization,
        string PointOfContact,
        string CompletionDate);

    private List<MatrixEntry> BuildEntries(IReadOnlyList<Finding> areas)
    {
        var entries = new List<MatrixEntry>();

        // Group by capability in first-seen order, numbering the findings within each capability the
        // way the template does ("1.", "2." under a capability).
        foreach (var capabilityId in areas.Select(f => f.CoreCapabilityId).Distinct())
        {
            var findingsForCapability = areas.Where(f => f.CoreCapabilityId == capabilityId).ToList();
            var capabilityName = capabilityId is null ? string.Empty : _capabilityName(capabilityId);

            for (var i = 0; i < findingsForCapability.Count; i++)
            {
                var finding = findingsForCapability[i];
                var areaLabel = $"{i + 1}. {finding.Description}";
                var actions = _exercise.CorrectiveActions.Where(a => a.FindingId == finding.Id).ToList();

                if (actions.Count == 0)
                {
                    entries.Add(new MatrixEntry(
                        capabilityName, areaLabel, string.Empty, string.Empty, string.Empty, string.Empty));
                    continue;
                }

                foreach (var action in actions)
                {
                    entries.Add(new MatrixEntry(
                        capabilityName,
                        areaLabel,
                        action.Description,
                        OrganizationName(action.ResponsibleOrganizationId),
                        action.PointOfContact ?? string.Empty,
                        action.DueDate is { } due ? ExerciseText.Date(due) : string.Empty));
                }
            }
        }

        return entries;
    }

    private static void FillMatrixRow(IReadOnlyList<Paragraph> cells, MatrixEntry entry)
    {
        // Capability | Issue/Area for Improvement | Corrective Action | Capability Element |
        // Primary Responsible Organization | Organization POC | Start Date | Completion Date
        if (cells.Count < 8)
        {
            return;
        }

        DocxRepeater.SetText(cells[0], entry.Capability);
        DocxRepeater.SetText(cells[1], entry.AreaForImprovement);
        DocxRepeater.SetText(cells[2], entry.CorrectiveAction);
        DocxRepeater.SetText(cells[3], string.Empty);
        DocxRepeater.SetText(cells[4], entry.ResponsibleOrganization);
        DocxRepeater.SetText(cells[5], entry.PointOfContact);
        DocxRepeater.SetText(cells[6], string.Empty);
        DocxRepeater.SetText(cells[7], entry.CompletionDate);
    }

    private string OrganizationName(Guid? organizationId)
    {
        if (organizationId is not { } id)
        {
            return string.Empty;
        }

        var organization = _exercise.Organizations.FirstOrDefault(o => o.Id == id);
        if (organization is null)
        {
            return string.Empty;
        }

        return string.IsNullOrWhiteSpace(organization.Acronym)
            ? organization.Name
            : $"{organization.Name} ({organization.Acronym})";
    }
}
