using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Fills the parts of the C/E Handbook that repeat — the objectives table, the participant appendix,
/// the acronym list, and the controller / simulation-cell / evaluator directories.
/// </summary>
/// <remarks>
/// The objectives table, participant appendix and acronyms are the tables FEMA shares across its
/// templates, filled through <see cref="CommonRegions"/>. The three staff directories are unique to
/// the C/E Handbook: each is a plain contact table (Name, Agency, [Location,] Phone, Email) located by
/// the heading above it and filled from the roster, split by participant role.
/// <para>
/// The position-by-position assignment matrix (who covers which function at which venue) is left as
/// FEMA's sample: mapping people to exercise positions and venues is the job of the future
/// C/E-assignment feature (PLAN P5), which needs roster data the model does not yet carry.
/// </para>
/// </remarks>
internal sealed class CehbRegions
{
    private readonly Exercise _exercise;
    private readonly Func<ExerciseObjective, string> _capabilityNames;

    public CehbRegions(Exercise exercise, Func<ExerciseObjective, string> capabilityNames)
    {
        _exercise = exercise;
        _capabilityNames = capabilityNames;
    }

    public void FillAll(Body body)
    {
        CommonRegions.FillObjectivesTable(
            body, _exercise.Objectives, CehbPlaceholders.InsertObjective, _capabilityNames);
        CommonRegions.FillParticipantsTable(body, _exercise, CehbPlaceholders.FederalParticipant);
        CommonRegions.FillAcronymsTable(body, _exercise, CehbPlaceholders.Acronym);

        FillDirectory(body, "Controller Directory",
            [ParticipantRole.ExerciseDirector, ParticipantRole.Controller]);
        FillDirectory(body, "Simulation Cell Directory", [ParticipantRole.Simulator]);
        FillDirectory(body, "Evaluator Directory", [ParticipantRole.Evaluator]);

        FillAssignmentMatrix(body);
    }

    /// <summary>Roles that belong in the controller/evaluator assignment matrix.</summary>
    private static readonly ParticipantRole[] AssignmentRoles =
    [
        ParticipantRole.ExerciseDirector,
        ParticipantRole.Controller,
        ParticipantRole.Evaluator,
        ParticipantRole.Simulator,
        ParticipantRole.Facilitator
    ];

    /// <summary>
    /// Fills the controller/evaluator assignment matrix (Name / Role / Position / Venue) from the
    /// roster, replacing FEMA's sample rows with the exercise's actual staff assignments.
    /// </summary>
    private void FillAssignmentMatrix(Body body)
    {
        var staff = _exercise.Participants.Where(p => AssignmentRoles.Contains(p.Role)).ToList();
        if (staff.Count == 0)
        {
            return;
        }

        var table = FindTableAfterHeading(body, "sample list of controller and evaluator");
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

        foreach (var participant in staff)
        {
            var clone = (TableRow)prototype.CloneNode(deep: true);
            prototype.InsertBeforeSelf(clone);

            var cells = DocxRepeater.CellParagraphs(clone);
            if (cells.Count < 4)
            {
                continue;
            }

            DocxRepeater.SetText(cells[0], participant.Name);
            DocxRepeater.SetText(cells[1], ExerciseText.RoleName(participant.Role));
            DocxRepeater.SetText(cells[2], PositionOf(participant));
            DocxRepeater.SetText(cells[3], participant.AssignedVenue ?? string.Empty);
        }

        foreach (var sampleRow in rows.Skip(1))
        {
            sampleRow.Remove();
        }
    }

    private static string PositionOf(Participant participant)
        => string.IsNullOrWhiteSpace(participant.ExercisePosition)
            ? participant.Title ?? string.Empty
            : participant.ExercisePosition;

    /// <summary>
    /// Fills the contact table under <paramref name="headingContains"/> with the roster members whose
    /// role is in <paramref name="roles"/>.
    /// </summary>
    private void FillDirectory(Body body, string headingContains, IReadOnlyCollection<ParticipantRole> roles)
    {
        var people = _exercise.Participants.Where(p => roles.Contains(p.Role)).ToList();
        if (people.Count == 0)
        {
            return;
        }

        var table = FindTableAfterHeading(body, headingContains);
        if (table is null)
        {
            return;
        }

        var rows = table.Elements<TableRow>().ToList();

        // The first row is the column header; the rest are FEMA's sample rows, used as prototypes.
        if (rows.Count < 2)
        {
            return;
        }

        var prototype = rows[1];
        var columns = DocxRepeater.CellParagraphs(prototype).Count;

        foreach (var participant in people)
        {
            var clone = (TableRow)prototype.CloneNode(deep: true);
            prototype.InsertBeforeSelf(clone);
            FillDirectoryRow(DocxRepeater.CellParagraphs(clone), participant, columns);
        }

        foreach (var sampleRow in rows.Skip(1))
        {
            sampleRow.Remove();
        }
    }

    /// <summary>
    /// Fills one directory row. The controller and evaluator tables carry a Location column
    /// (Name, Agency, Location, Phone, Email); the SimCell table does not (Name, Agency, Phone,
    /// Email). No per-person location lives on the model, so that column is cleared rather than left
    /// showing a stray prompt.
    /// </summary>
    private void FillDirectoryRow(IReadOnlyList<Paragraph> cells, Participant participant, int columns)
    {
        if (columns >= 5)
        {
            DocxRepeater.SetText(cells[0], participant.Name);
            DocxRepeater.SetText(cells[1], AgencyOf(participant));
            DocxRepeater.SetText(cells[2], string.Empty);
            DocxRepeater.SetText(cells[3], participant.Phone ?? string.Empty);
            DocxRepeater.SetText(cells[4], participant.Email ?? string.Empty);
        }
        else if (columns == 4)
        {
            DocxRepeater.SetText(cells[0], participant.Name);
            DocxRepeater.SetText(cells[1], AgencyOf(participant));
            DocxRepeater.SetText(cells[2], participant.Phone ?? string.Empty);
            DocxRepeater.SetText(cells[3], participant.Email ?? string.Empty);
        }
    }

    private string AgencyOf(Participant participant)
    {
        if (participant.OrganizationId is not { } organizationId)
        {
            return string.Empty;
        }

        var organization = _exercise.Organizations.FirstOrDefault(o => o.Id == organizationId);
        if (organization is null)
        {
            return string.Empty;
        }

        return string.IsNullOrWhiteSpace(organization.Acronym)
            ? organization.Name
            : $"{organization.Name} ({organization.Acronym})";
    }

    /// <summary>
    /// The first table whose nearest preceding non-empty paragraph contains
    /// <paramref name="headingContains"/>.
    /// </summary>
    private static Table? FindTableAfterHeading(Body body, string headingContains)
    {
        var lastHeading = string.Empty;

        foreach (var element in body.Elements())
        {
            if (element is Paragraph paragraph)
            {
                var text = DocxPlaceholderFiller.ParagraphText(paragraph).Trim();
                if (text.Length > 0)
                {
                    lastHeading = text;
                }
            }
            else if (element is Table table &&
                     lastHeading.Contains(headingContains, StringComparison.OrdinalIgnoreCase))
            {
                return table;
            }
        }

        return null;
    }
}
