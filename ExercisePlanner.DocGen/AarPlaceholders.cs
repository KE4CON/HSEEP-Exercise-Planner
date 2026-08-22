namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's After-Action Report / Improvement Plan (AAR/IP) template.
/// </summary>
/// <remarks>
/// <para>
/// The AAR/IP carries the same exercise overview as the other documents, plus the two things unique to
/// evaluation: the analysis of core-capability performance and the Improvement Plan. As elsewhere the
/// constants are verbatim quotes from the 2020 template, declared so the mapping can be tested for
/// completeness in both directions.
/// </para>
/// <para>
/// The <b>Improvement Plan matrix</b> is filled from the exercise's findings and corrective actions —
/// the trackable "area for improvement → corrective action → owner → due date" chain the product
/// carries across exercises. The narrative <b>Analysis of Capabilities</b> prose (per-capability
/// strengths, observation statements, root-cause analysis) is the evaluator's writing: those prompts
/// are declared but left as FEMA's guided template (D9), a candidate for a later evaluation-authoring
/// pass.
/// </para>
/// </remarks>
public static class AarPlaceholders
{
    // ---- Cover page, header and footer ----

    public const string ExerciseName = "[Exercise Name]";
    public const string CoverDate = "[Date]";
    public const string SponsorOrganizationBanner = "[Sponsor Organization]";
    public const string ProtectiveMarking = "[PROTECTIVE MARKING, AS APPROPRIATE]";

    // ---- Exercise Overview ----

    public const string FormalExerciseName =
        "[Insert the formal name of exercise, which should match the name in the document header]";

    public const string ExerciseDates = "[Indicate the start and end dates of the exercise]";
    public const string ExerciseType = "[exercise type]";
    public const string ExerciseDuration = "[exercise duration]";
    public const string ExerciseLocation = "[exercise location]";
    public const string ExerciseParameters = "[exercise parameters]";
    public const string MissionAreas = "[Prevention, Protection, Mitigation, Response, and/or Recovery]";
    public const string CoreCapabilities = "[List the capabilities being exercised]";
    public const string Objectives = "[List exercise objectives]";

    public const string ThreatOrHazard =
        "[List the threat or hazard (e.g. natural/hurricane, technological/radiological release)]";

    public const string ScenarioOverview =
        "[Insert a brief overview of the exercise scenario, including scenario impacts (2-3 sentences)]";

    public const string SponsorOrganization =
        "[Insert the name of the sponsor organization, as well as any grant programs being utilized, if applicable]";

    public const string ParticipantSummary =
        "[Insert a brief summary of the total number of participants and participation level (i.e., Federal, State, "
        + "local, Tribal, non-governmental organizations (NGOs), and/or international agencies). Consider including "
        + "the full list of participating agencies in Appendix B. Delete Appendix B if not required.]";

    public const string PointOfContact =
        "[Insert the name, title, agency, address, phone number, and email address of the primary exercise POC "
        + "(e.g., exercise director or exercise sponsor)]";

    // ---- Table 1: Summary of Core Capability Performance (objective → capability + rating) ----

    public const string ObjectiveSlot1 = "[Objective 1]";
    public const string ObjectiveSlot2 = "[Objective 2]";
    public const string ObjectiveSlot3 = "[Objective 3]";
    public const string ObjectiveSlot4 = "[Objective 4]";
    public const string CapabilitySlot = "[Capability]";

    // ---- Analysis of Capabilities narrative (evaluator prose — declared, left as guidance) ----

    public const string CapabilityNarrative1 = "[Capability 1]";
    public const string CapabilityNarrative2 = "[Capability 2]";
    public const string FullOrPartial = "[full or partial]";
    public const string ObservationStatement = "[Observation statement]";

    public const string ObservationStatementDetailed =
        "[Observation statement. This should clearly state the problem or gap; it should not include a recommendation "
        + "or corrective action, as those will be documented in the Improvement Plan.]";

    public const string RelevantReferences = "[List any relevant plans, policies, procedures, regulations, or laws.]";

    public const string RootCauseAnalysis =
        "[Provide a root cause analysis or summary of why the full capability level was not achieved.]";

    // ---- Improvement Plan matrix (filled from findings + corrective actions) ----

    public const string CapabilityName = "[Capability Name]";
    public const string AreaForImprovement = "[Area for Improvement]";
    public const string CorrectiveAction1 = "[Corrective Action 1]";
    public const string CorrectiveAction2 = "[Corrective Action 2]";
    public const string OrganizationOrJurisdiction = "[Organization or Jurisdiction]";
    public const string DateOfExercise = "[date of exercise]";

    // ---- Appendix B: participating organizations ----

    public const string FederalParticipant = "[Federal Participant]";
    public const string StateParticipant = "[State Participant]";
    public const string JurisdictionA = "[Jurisdiction A]";
    public const string JurisdictionAParticipant = "[Jurisdiction A Participant]";
    public const string JurisdictionB = "[Jurisdiction B]";
    public const string JurisdictionBParticipant = "[Jurisdiction B Participant]";
}
