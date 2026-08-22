using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Fills the parts of the ExPlan that repeat — the objectives table, the exercise directory, the
/// participating-organizations appendix, the schedule and the acronym list.
/// </summary>
/// <remarks>
/// The objectives table, participant appendix, schedule and acronyms are the same tables FEMA carries
/// in the SitMan, so they are filled through <see cref="CommonRegions"/>. The exercise directory —
/// the roster of controllers, evaluators and SimCell staff with their contact details — is unique to
/// the operations-facing documents and is filled here.
/// <para>
/// As everywhere, a region the exercise has nothing for keeps FEMA's own prompts so the planner can
/// still fill it in by hand (D9).
/// </para>
/// </remarks>
internal sealed class ExPlanRegions
{
    /// <summary>
    /// The roster roles that belong in the exercise directory — the people who run the exercise,
    /// not the players being exercised.
    /// </summary>
    private static readonly HashSet<ParticipantRole> DirectoryRoles =
    [
        ParticipantRole.ExerciseDirector,
        ParticipantRole.Controller,
        ParticipantRole.Evaluator,
        ParticipantRole.Facilitator,
        ParticipantRole.Simulator,
        ParticipantRole.PlanningTeam
    ];

    private readonly Exercise _exercise;
    private readonly Func<ExerciseObjective, string> _capabilityNames;

    public ExPlanRegions(Exercise exercise, Func<ExerciseObjective, string> capabilityNames)
    {
        _exercise = exercise;
        _capabilityNames = capabilityNames;
    }

    public void FillAll(Body body)
    {
        CommonRegions.FillObjectivesTable(
            body, _exercise.Objectives, ExPlanPlaceholders.InsertObjective, _capabilityNames);
        FillExerciseDirectory(body);
        CommonRegions.FillParticipantsTable(body, _exercise, ExPlanPlaceholders.FederalParticipant);
        CommonRegions.FillScheduleTable(body, _exercise, ExPlanPlaceholders.Time);
        CommonRegions.FillAcronymsTable(body, _exercise, ExPlanPlaceholders.Acronym);
    }

    // ---- Exercise Directory: Name / Agency / Location / Phone / Email ----

    private void FillExerciseDirectory(Body body)
    {
        var staff = _exercise.Participants
            .Where(p => DirectoryRoles.Contains(p.Role))
            .ToList();

        if (staff.Count == 0)
        {
            return;
        }

        var rows = DocxRepeater.RowsContaining(body, ExPlanPlaceholders.DirectoryName);
        if (rows.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(rows, staff, (clone, participant, _) =>
        {
            var cells = DocxRepeater.CellParagraphs(clone);
            if (cells.Count < 5)
            {
                return;
            }

            DocxRepeater.SetText(cells[0], participant.Name);
            DocxRepeater.SetText(cells[1], AgencyOf(participant));

            // No per-person location lives on the model — clear the prompt rather than leave a
            // stray "[Location]" in an otherwise-filled row.
            DocxRepeater.SetText(cells[2], string.Empty);
            DocxRepeater.SetText(cells[3], participant.Phone ?? string.Empty);
            DocxRepeater.SetText(cells[4], participant.Email ?? string.Empty);
        });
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
}
