namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's Extent of Play Agreement (XPA) template.
/// </summary>
/// <remarks>
/// The XPA records how far one organization will play. We fill the shared exercise identity, the
/// objectives table and the participant list; the per-agreement specifics a signing organization
/// negotiates — which organization this copy is for, each participant's expected level of play — are
/// left as FEMA's prompts (D9), and the instructional notes stay put too.
/// </remarks>
public static class XpaPlaceholders
{
    public const string ExerciseName = "[Exercise Name]";
    public const string CoverDate = "[Date]";
    public const string SponsorOrganizationBanner = "[Sponsor Organization]";
    public const string SponsoringOrganization = "[Sponsoring Organization]";
    public const string ParticipatingOrganization = "[Participating Organization]";

    public const string InstructionNote = "[Insert the information in the brackets below.]";

    public const string ExerciseDescription = "[Provide a brief description and overview of the exercise.]";

    public const string ObjectivesIntro =
        "[Provide a list of exercise objectives and the capabilities aligned to each objective.]";

    // Objectives table (numbered objective slots + a shared capability slot).
    public const string ObjectiveSlot1 = "[Exercise Objective 1]";
    public const string ObjectiveSlot2 = "[Exercise Objective 2]";
    public const string ObjectiveSlot3 = "[Exercise Objective 3]";
    public const string ObjectiveSlot4 = "[Exercise Objective 4]";
    public const string CapabilitySlot = "[Capability]";

    public const string PlanPolicyProcedure =
        "[Insert plan, policy, or procedure, include validation date of plan]";

    public const string ScenarioOverview =
        "[Provide an overview of the exercise scenario and intended outcome of the exercise.  Include details "
        + "such as the date, time, and location of the exercise and the intended exercise type (e.g. tabletop, "
        + "functional exercise, or full-scale exercise).]";

    public const string ParticipantsIntro =
        "[Identify participants and their intended role in the exercise. Include players, with expected level of "
        + "play, observers, and intended media participation.]";

    // Participant table row.
    public const string ParticipantName = "[Insert Participant Name]";
    public const string ParticipantPosition = "[Insert Position]";
    public const string ParticipantOrganization = "[Insert Organization]";
    public const string ParticipantExerciseRole = "[Insert Exercise Role]";
    public const string ExpectedLevelOfPlay = "[Insert Expected Level of Play]";
}
