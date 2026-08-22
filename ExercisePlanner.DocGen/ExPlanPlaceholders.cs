namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's Exercise Plan (ExPlan) template.
/// </summary>
/// <remarks>
/// <para>
/// As with the SitMan, these are verbatim quotes from the 2020 ExPlan template, brackets included,
/// because the template keys on nothing more stable than its own prose. They are named constants so a
/// template revision shows up as one edit here, and so the mapping can be tested for completeness in
/// both directions (every constant exists in the template; every template prompt has a constant).
/// </para>
/// <para>
/// Many prompts are FEMA's own standing boilerplate — the standard exercise assumptions, the SimCell
/// message colour codes, the venue/weather/map prompts of the scenario appendix. We declare them so
/// the completeness test passes, but deliberately do not fill them: they are guidance the planner
/// keeps or edits by hand, and overwriting them would destroy doctrine text (D9).
/// </para>
/// </remarks>
public static class ExPlanPlaceholders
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

    public const string SponsorOrganization =
        "[Insert the name of the sponsor organization, as well as any grant programs being utilized, if applicable]";

    public const string ParticipantSummary =
        "[Insert a brief summary of the total number of participants and participation level (i.e., Federal, State, "
        + "local, Tribal, non-governmental organizations (NGOs), and/or international agencies). Consider including "
        + "the full list of participating agencies in Appendix A.]";

    public const string DeleteAppendixANote = "[Delete Appendix A if not required.]";

    public const string PointOfContact =
        "[Insert the name, title, agency, address, phone number, and email address of the primary exercise POC "
        + "(e.g., exercise director or exercise sponsor)]";

    // ---- General Information: objectives table ----

    public const string InsertObjective = "[Insert objectives]";
    public const string InsertAlignedCapability = "[Insert capability aligned to objective]";

    // ---- Assumptions and artificialities (FEMA's standing boilerplate — declared, not filled) ----

    public const string DeleteBulletNote = "[Delete bullet if not applicable]";

    public const string AssumptionNoFault =
        "[The exercise is conducted in a no-fault learning environment wherein capabilities, plans, systems, and "
        + "processes will be evaluated.]";

    public const string AssumptionPlausible =
        "[The exercise scenario is plausible, and events occur as they are presented.]";

    public const string AssumptionSimulationDetail =
        "[Exercise simulation contains sufficient detail to allow players to react to information and situations as "
        + "they are presented as if the simulated incident were real.]";

    public const string AssumptionRealWorldPriority =
        "[Participating agencies may need to balance exercise play with real-world emergencies. Real-world "
        + "emergencies take priority.]";

    public const string AssumptionCommunicationLimited =
        "[Exercise communication and coordination is limited to participating exercise organizations, venues, and "
        + "the SimCell.]";

    public const string AssumptionCommunicationMethods =
        "[Only communication methods listed in the Communications Directory are available for players to use during "
        + "the exercise.]";

    // ---- Exercise conduct / control (boilerplate) ----

    // FEMA wraps these two in curly (typographic) quotation marks, U+201C and U+201D, so matching
    // must use those exact characters rather than plain ASCII quotes.
    public const string RealWorldEmergencyPhrasePeriod = "[“real-world emergency.”]";
    public const string RealWorldEmergencyPhrase = "[“real-world emergency”]";
    public const string ThisIsAnExercisePhrase = "[“This is an exercise.”]";

    public const string ControlCellOrSimCell = "[Control Cell or SimCell]";
    public const string ControlCellAndOrSimCell = "[Control Cell and/or SimCell]";
    public const string DeleteSectionNote = "[delete section if not applicable]";
    public const string JurisdictionVenueOrOrganization = "[jurisdiction, venue, or organization]";
    public const string VenueSpecificGuidelines = "[Insert any organization- or venue-specific guidelines or protocols.]";
    public const string PlaceholderX = "[X]";
    public const string ReadHandoutNote = "[Read your Exercise Information Handout if provided.]";
    public const string AdditionalSimulationsNote = "[Include any additional simulations to be used in the exercise.]";

    // SimCell message colour codes (boilerplate).
    public const string ColorWhite = "[White]";
    public const string ColorRed = "[Red]";
    public const string ColorGreen = "[Green]";
    public const string ColorBlue = "[Blue]";
    public const string ColorOrange = "[Orange]";
    public const string ColorGray = "[Gray]";
    public const string ColorPurple = "[Purple]";
    public const string ColorYellow = "[Yellow]";
    public const string ColorBlack = "[Black]";

    // ---- Exercise Directory (Name / Agency / Location / Phone / Email) ----

    public const string DirectoryName = "[Name]";
    public const string DirectoryAgency = "[Agency]";
    public const string DirectoryLocation = "[Location]";
    public const string DirectoryPhone = "[Phone]";
    public const string DirectoryEmail = "[Email]";

    // ---- Appendix A: participating organizations ----

    public const string FederalParticipant = "[Federal Participant]";
    public const string StateParticipant = "[State Participant]";
    public const string JurisdictionA = "[Jurisdiction A]";
    public const string JurisdictionAParticipant = "[Jurisdiction A Participant]";
    public const string JurisdictionB = "[Jurisdiction B]";
    public const string JurisdictionBParticipant = "[Jurisdiction B Participant]";

    public const string AppendicesNote =
        "[Note: Because this information is updated throughout the exercise planning process, appendices may be "
        + "developed as stand-alone documents rather than part of the ExPlan.]";

    // ---- Appendix: schedule ----

    public const string Time = "[Time]";

    // ---- Appendix: scenario (venue detail — boilerplate except the narrative) ----

    public const string MapTitle = "[Map Title]";
    public const string InsertMap = "[Insert map]";

    public const string DetailedScenario =
        "[Insert the detailed exercise scenario narrative or scenario ground truth, including scenario information "
        + "across all venues and functions. This should establish a common understanding of the scenario for all "
        + "controllers and evaluators.]";

    public const string Weather =
        "[Insert weather for the exercise day(s) including if it is real weather or simulated.]";

    public const string VenueName = "[Venue Name]";

    public const string VenueMajorEvents =
        "[Insert a list of major exercise events at each venue, including both simulated scenario events and "
        + "important expected player actions.]";

    public const string EventDescription = "[Insert event description.]";

    // ---- Appendix: acronyms ----

    public const string Acronym = "[Acronym]";
    public const string Term = "[Term]";
}
