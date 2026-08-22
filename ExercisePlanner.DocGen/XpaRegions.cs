using DocumentFormat.OpenXml.Wordprocessing;
using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Fills the repeating parts of the Extent of Play Agreement — the objectives table and the
/// participant list.
/// </summary>
/// <remarks>
/// The objectives table reuses <see cref="CommonRegions"/> (keyed on the shared "[Capability]" slot,
/// like the AAR/IP). The participant list is filled a row at a time: each row carries three separate
/// prompts in one cell (name, position, organization) plus the role, so it is filled by placeholder
/// substitution within the cloned row rather than by cell position. Each participant's expected level
/// of play is left as FEMA's prompt — the model does not carry it.
/// </remarks>
internal sealed class XpaRegions
{
    private readonly Exercise _exercise;
    private readonly Func<ExerciseObjective, string> _capabilityNames;

    public XpaRegions(Exercise exercise, Func<ExerciseObjective, string> capabilityNames)
    {
        _exercise = exercise;
        _capabilityNames = capabilityNames;
    }

    public void FillAll(Body body)
    {
        CommonRegions.FillObjectivesTable(
            body, _exercise.Objectives, XpaPlaceholders.CapabilitySlot, _capabilityNames);
        FillParticipants(body);
    }

    private void FillParticipants(Body body)
    {
        if (_exercise.Participants.Count == 0)
        {
            return;
        }

        var rows = DocxRepeater.RowsContaining(body, XpaPlaceholders.ParticipantName);
        if (rows.Count == 0)
        {
            return;
        }

        DocxRepeater.Repeat(rows, _exercise.Participants, (clone, participant, _) =>
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                [XpaPlaceholders.ParticipantName] = participant.Name,
                [XpaPlaceholders.ParticipantPosition] = PositionOf(participant),
                [XpaPlaceholders.ParticipantOrganization] = OrganizationOf(participant),
                [XpaPlaceholders.ParticipantExerciseRole] = RoleName(participant.Role)
            };

            // Substitute within the cloned row; the expected-level-of-play prompt is left in place.
            DocxPlaceholderFiller.Fill(clone, values);
        });
    }

    private static string PositionOf(Participant participant)
        => string.IsNullOrWhiteSpace(participant.Title) ? RoleName(participant.Role) : participant.Title;

    private string OrganizationOf(Participant participant)
    {
        if (participant.OrganizationId is not { } id)
        {
            return string.Empty;
        }

        return _exercise.Organizations.FirstOrDefault(o => o.Id == id)?.Name ?? string.Empty;
    }

    private static string RoleName(ParticipantRole role) => role switch
    {
        ParticipantRole.Player => "Player",
        ParticipantRole.Controller => "Controller",
        ParticipantRole.Evaluator => "Evaluator",
        ParticipantRole.Facilitator => "Facilitator",
        ParticipantRole.Observer => "Observer",
        ParticipantRole.Actor => "Actor",
        ParticipantRole.Simulator => "Simulator",
        ParticipantRole.ExerciseDirector => "Exercise Director",
        ParticipantRole.PlanningTeam => "Planning Team",
        ParticipantRole.SeniorLeader => "Senior Leader",
        ParticipantRole.Vip => "VIP",
        _ => role.ToString()
    };
}
