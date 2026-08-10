namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's Situation Manual template.
/// </summary>
/// <remarks>
/// <para>
/// These are verbatim quotes from the 2020 SitMan template, brackets included, because the template
/// offers nothing more stable to key on — no content controls, no field names, just prose. They are
/// named constants rather than inline literals so a template revision that rewords a prompt shows up
/// as one edit here, and so the mapping can be tested for completeness.
/// </para>
/// <para>
/// Note the near-duplicates: <see cref="DiscussionQuestions"/> and
/// <see cref="DiscussionQuestionsWithPeriod"/> differ only by a trailing full stop, and the template
/// uses both. That is FEMA's inconsistency, not ours, and it is why matching must be on exact
/// literals rather than a normalised form that would silently merge them.
/// </para>
/// </remarks>
public static class SitManPlaceholders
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
    public const string MissionAreas = "[i.e., National Preparedness Goal mission area]";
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

    // ---- General Information ----

    public const string NumberOfModules = "[insert number of modules]";
    public const string FocusArea = "[focus area]";

    // ---- Repeating regions (not yet filled — these need row/section cloning, not substitution) ----

    public const string InsertObjective = "[Insert objective]";
    public const string InsertAlignedCapability = "[Insert capability aligned to each objective]";
    public const string ModuleName = "[Module name]";
    public const string ModuleNameWithExample = "[Module name, e.g. Incident Notification]";
    public const string FunctionalGroup = "[Functional group]";
    public const string FunctionalGroupWithExample = "[Functional group, e.g. Law Enforcement]";

    // FEMA capitalises these differently in headings than in body text. Matching is exact, so both
    // spellings have to be declared — treating them as one would leave three module headings and
    // six question subheadings unfilled.
    public const string ModuleNameHeading = "[Module Name]";
    public const string FunctionalGroupHeading = "[Functional Group]";
    public const string MonthDayYear = "[Month, Day, Year]";
    public const string Time = "[Time]";
    public const string ScheduleDate = "[Insert Date]";
    public const string ScheduleModuleTitle = "[Title]";

    public const string ScenarioEventDetails =
        "[Provide scenario event details, including any relevant locations and persons/groups involved in the scenario.]";

    public const string KeyIssue = "[Summarize the key scenario events provided in this module.]";
    public const string DiscussionQuestions = "[Provide suggested discussion questions]";
    public const string DiscussionQuestionsWithPeriod = "[Provide suggested discussion questions.]";

    public const string FirstDiscussionQuestion =
        "[List suggested discussion questions. Questions should be developed by the Exercise Planning Team with input "
        + "from the Evaluators. Questions should be structured to help Evaluators collect data on the capability "
        + "targets and critical tasks in the EEGs.]";

    public const string FederalParticipant = "[Federal Participant]";
    public const string StateParticipant = "[State Participant]";
    public const string JurisdictionA = "[Jurisdiction A]";
    public const string JurisdictionAParticipant = "[Jurisdiction A Participant]";
    public const string JurisdictionB = "[Jurisdiction B]";
    public const string JurisdictionBParticipant = "[Jurisdiction B Participant]";
    public const string Acronym = "[Acronym]";
    public const string Term = "[Term]";

    public const string RelevantPlans =
        "[Insert excerpts from relevant plans, policies, or procedures to be tested during the exercise.]";
}
