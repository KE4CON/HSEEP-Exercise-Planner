namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's Facilitator Guide template.
/// </summary>
/// <remarks>
/// The Facilitator Guide is a script for running a discussion-based exercise's slide deck. We fill the
/// exercise overview and the objectives table from the model; the slide-by-slide content — themes,
/// scenario events, per-slide discussion questions, and the many slide-number markers — is the
/// facilitator's to adapt alongside the deck, so those are declared for the completeness test but left
/// as FEMA's prompts (D9).
/// </remarks>
public static class FacilitatorGuidePlaceholders
{
    // ---- Identity / header ----

    public const string JurisdictionOrOrganization = "[Jurisdiction/Organization]";
    public const string ExerciseTitle = "[Exercise Title]";
    public const string InsertExerciseTitle = "[Insert Exercise Title]";
    public const string SponsorOrganizationBanner = "[Sponsor Organization]";

    // ---- Template author notes (boilerplate) ----

    public const string TemplateNote =
        "[This sample template is designed to assist the user in developing a tabletop exercise facilitator guide. "
        + "The template is meant only as a basic guide and may not apply equally to all systems.]";

    public const string HighlightNote =
        "[Content bracketed and highlighted in yellow represents content that will need to be updated based on the "
        + "scope of the exercise.]";

    public const string ReminderNote =
        "[As a reminder, any changes made to the Conduct Slide Deck or Situation Manual must also be reflected "
        + "within this Facilitator Guide.]";

    // ---- Exercise Overview ----

    public const string FormalExerciseName =
        "[Insert the formal name of exercise, which should match the name in the document header]";

    public const string ExerciseDates = "[Indicate the start and end dates of the exercise]";
    public const string ExerciseType = "[exercise type]";
    public const string ExerciseDuration = "[exercise duration]";
    public const string ExerciseLocation = "[exercise location]";
    public const string ExerciseParameters = "[exercise parameters]";
    public const string MissionAreas = "[Prevention, Protection, Mitigation, Response, and/or Recovery]";
    public const string CoreCapabilities = "[List the core capabilities being exercised]";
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

    // ---- Objectives table ----

    public const string InsertObjective = "[Insert objectives]";
    public const string InsertAlignedCapability = "[Insert capability aligned to objective]";

    // ---- Agenda / cover singles we can fill ----

    public const string InsertDate = "[Insert Date]";
    public const string InsertLocation = "[Insert Location]";

    // ---- Slide-deck content (facilitator adapts alongside the deck — declared, left as prompts) ----

    public const string Time = "[Time]";
    public const string Title = "[Title]";
    public const string InsertTime = "[Insert time]";
    public const string InsertTopicOrFirstPhase = "[Insert Topic or First Phase]";
    public const string Organization = "[organization]";
    public const string Organizations = "[organizations]";
    public const string InsertOrganizations = "[insert organizations]";
    public const string SeniorRankingParticipant = "[insert senior ranking participant]";
    public const string InsertCapabilities = "[insert capabilities]";
    public const string CityState = "[City, State]";
    public const string DescriptionOfIncident = "[description of incident]";
    public const string MissionAreasList = "[Prevention, Protection, Mitigation, Response, Recovery]";
    public const string InsertDuration = "[insert duration]";
    public const string InsertExercise = "[insert exercise]";
    public const string Hash = "[#]";
    public const string InsertThreatHazardDescription = "[insert threat/hazard description]";
    public const string InsertObjectiveName = "[Insert Objective Name]";
    public const string InsertObjectiveDescription = "[Insert objective description]";
    public const string InsertAlignedCapabilitySingular = "[Insert aligned capability]";
    public const string InsertAlignedCapabilityPlural = "[Insert aligned capability(s)]";
    public const string FocusArea = "[focus area]";
    public const string TitleSlide = "[Title Slide]";
    public const string InsertThemeTitle = "[Insert theme title]";
    public const string KeyIssues = "[Key Issues]";
    public const string WeekDayMonthDayYear = "[Week day, Month Day, Year]";
    public const string WeekdayMonthDayYear = "[Weekday, Month Day, Year]";
    public const string InsertScenarioEvents = "[Insert scenario events]";
    public const string InsertExerciseObjectiveName = "[Insert Exercise Objective Name]";
    public const string InsertDiscussionQuestion = "[Insert discussion question]";
    public const string InsertNotes = "[Insert notes, such as follow-up questions and/or background information]";

    // Slide-number markers.
    public const string Slide1 = "[1]";
    public const string Slide2 = "[2]";
    public const string Slide3 = "[3]";
    public const string Slide4 = "[4]";
    public const string Slide5 = "[5]";
    public const string Slide6 = "[6]";
    public const string Slide7 = "[7]";
    public const string Slide8 = "[8]";
    public const string Slide9 = "[9]";
    public const string Slide10 = "[10]";
    public const string Slide11 = "[11]";
    public const string Slide12 = "[12]";
    public const string Slide13 = "[13]";
    public const string Slide14 = "[14]";
    public const string Slide15 = "[15]";
    public const string Slide16 = "[16]";
    public const string Slide17 = "[17]";
    public const string Slide18 = "[18]";
    public const string Slide19 = "[19]";
    public const string Slide20 = "[20]";
}
