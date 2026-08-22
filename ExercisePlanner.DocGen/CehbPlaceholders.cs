namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's Controller/Evaluator (C/E) Handbook template.
/// </summary>
/// <remarks>
/// <para>
/// The C/E Handbook is the largest template in the set — it carries the exercise overview the other
/// documents share, plus the whole of the control and evaluation apparatus: control-staff
/// instructions, the SimCell, safety, MSEL handling, and the controller/evaluator directories. As
/// elsewhere these constants are verbatim quotes from the 2020 template, declared so the mapping can
/// be tested for completeness in both directions.
/// </para>
/// <para>
/// Most of the control-procedure prose is FEMA's own standing boilerplate (assumptions, SimCell colour
/// codes, safety and briefing procedures, the sample multi-day agenda). We declare it so the
/// completeness test passes but deliberately do not fill it — it is guidance the control staff keep or
/// edit by hand (D9). The controller/evaluator/SimCell <em>directories</em>, by contrast, are filled
/// from the roster; the position-by-position assignment matrix is left for the future C/E-assignment
/// feature (PLAN P5), which needs data the model does not yet carry.
/// </para>
/// </remarks>
public static class CehbPlaceholders
{
    // ---- Cover page, header and footer ----

    public const string ExerciseName = "[Exercise Name]";
    public const string CoverDate = "[Date]";
    public const string SponsorOrganizationBanner = "[Sponsor Organization]";
    public const string ProtectiveMarking = "[PROTECTIVE MARKING, AS APPROPRIATE]";

    public const string CosinNote =
        "[For exercises with complex scale or scope, the Control Staff Instructions (COSIN) and Evaluation Plan "
        + "(EvalPlan) can be used in place of the C/E Handbook.]";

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

    // ---- General Information ----

    public const string ScheduleCrossReference = "[The full exercise schedule can be found in Appendix B]";
    public const string Location = "[Location]";
    public const string ObjectivesTableCrossReference = "[Table 2]";

    // ---- Objectives table ----

    public const string InsertObjective = "[Insert objectives]";
    public const string InsertAlignedCapability = "[Insert capability aligned to objective]";

    // ---- Scenario (for control/evaluation awareness) ----

    public const string ScenarioDescription =
        "[Insert the scenario description necessary for Controller and Evaluator awareness, including scenario impacts]";

    public const string GroundTruthCrossReference = "[Appendix C/the Ground Truth]";

    // ---- Assumptions / control-staff instructions (boilerplate) ----

    public const string AdditionalAssumptionsNote = "[Additional assumptions as needed]";
    public const string SimulatedNote = "[simulated]";
    public const string CommunicationMethodsNote = "[radio, cellular phone, etc.]";
    public const string ControllerCommunicationsNetwork = "[the controller communications network]";
    public const string ThisIsAnExercisePhrase = "[“This is an exercise”]";
    public const string ExerciseRepeatedPhrase = "[“Exercise. Exercise. Exercise.”]";
    public const string KeyCommunicationTimes = "[key communication times]";
    public const string AppendixDReference = "[D]";
    public const string RealWorldEmergencyPhrasePeriod = "[“real-world emergency.”]";
    public const string DeleteSectionNote = "[delete section if not applicable]";

    public const string WeaponsPolicyNote =
        "[Please see the Weapons Safety Policy document for a detailed description of the weapons policy.]";

    public const string JurisdictionVenueOrOrganization = "[jurisdiction, venue, or organization]";
    public const string VenueSpecificGuidelines = "[Insert any organization- or venue-specific guidelines or protocols.]";

    public const string FoodAndBeverageNote =
        "[Insert information regarding food and beverage availability, procedures, and schedule. Include restrictions, "
        + "if any, for food/beverage use in the venue]";

    public const string AttendeesMustNote = "[Attendees must]";
    public const string SafetyContactNote = "[Name, email, phone as applicable]";
    public const string PhotoCameraPolicyNote = "[Insert photo and camera policy if applicable]";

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

    public const string MasterControlCellNote = "[The Master Control Cell (MCC) will…]";
    public const string VenueControlCellNote = "[Each Venue Control Cell (VCC) will,,,]";
    public const string HotwashTimingNote = "[immediately following exercise activities each day and/or at the discretion of each site.]";
    public const string FunctionalAreasNote = "[functional areas]";
    public const string ObservedDuringDayNote = "[observed during that day]";
    public const string DateInlineNote = "[date]";
    public const string PlaceInlineNote = "[place]";
    public const string EditAsNeededNote = "[edit as needed or delete if not applicable]";
    public const string MselReportingProceduresNote = "[insert MSEL reporting procedures for site controllers]";
    public const string MselTrackingProceduresNote = "[Insert MSEL tracking procedures]";
    public const string MselInjectReleaseNote = "[Insert the MSEL inject release process]";
    public const string AdHocInjectNote = "[Insert Ad Hoc inject process]";
    public const string SimulationToolsHeading = "[Simulation Tools]";

    public const string SimulationToolsNote =
        "[Insert information about any simulation tools used by controllers and simulators during the exercise]";

    public const string WebEocHeading = "[WebEOC (Delete if not needed)]";
    public const string WebEocNote = "[Insert information about how WebEOC will be used for control and simulation]";
    public const string SimcellHeading = "[SIMCELL]";
    public const string ControlCellSimcell = "[Control Cell/SIMCELL]";
    public const string ControlCell = "[control cell]";
    public const string TheSimcell = "[the SIMCELL]";
    public const string OvernightSimulationNote = "[Insert guidance related to overnight and weekend simulation procedures]";
    public const string SimulatedResourceTrackingNote = "[Insert simulated resource tracking procedures as applicable]";
    public const string SeniorControllerOrControlCell = "[Senior Controller or Control Cell]";
    public const string ThisIsAnExercisePhrasePeriod = "[“This is an exercise.”]";
    public const string AppendixEReference = "[Appendix E]";
    public const string ProblemResolutionNote = "[Problem resolution procedures]";

    public const string DailyBriefingsNote =
        "[Insert information for any daily briefings control staff will be required to attend or conduct. Could also "
        + "include in Appendix B Exercise Schedule]";

    public const string NumberSign = "[#]";
    public const string MasterControlCellOrSimcell = "[Master Control Cell (MCC) or Simulation Cell (SIMCELL)]";
    public const string VenueControlCells = "[the Venue Control Cells (VCCs)]";
    public const string AppendixFReference = "[Appendix F]";

    public const string FeedbackFormsNote =
        "[Feedback forms will be available at the beginning of the exercise to allow players to capture information "
        + "throughout their individual play.]";

    public const string HardCopyElectronicNote = "[hard copy/electronic files]";
    public const string PlansPoliciesProceduresNote = "[List the plan, policies, and procedures being evaluated during the exercise]";
    public const string PerCapabilityNote = "[for each capability that he/she is assigned to evaluate]";
    public const string PocNote = "[POC]";
    public const string InsertNote = "[Insert]";

    // ---- Directories (Controller / SimCell / Evaluator) ----

    public const string DirectoryName = "[Name]";
    public const string DirectoryAgency = "[Agency]";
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
        + "developed as stand-alone documents rather than part of the C/E Handbook.]";

    // ---- Appendix B: schedule (FEMA sample multi-day agenda — boilerplate) ----

    public const string Time = "[Time]";

    // ---- Appendix C: scenario ----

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

    // ---- Assignment matrix (left for the future C/E-assignment feature, PLAN P5) ----

    public const string AssignmentSampleNote =
        "[Note: This is a sample list of controller and evaluator assignments. The positions should be modified based "
        + "on the type and scope of the exercise. For example, if the exercise will not include a Simulation Cell, "
        + "then a controller does not need to fulfill that function. Both controllers and evaluators may be assigned "
        + "to a second area if play has been completed in the first.]";

    public const string FunctionVenue = "[Function/venue]";
    public const string FunctionOrganization = "[Function/organization]";
    public const string MapTitle = "[Map Title]";
    public const string InsertMap = "[Insert map]";

    // ---- Appendix: acronyms ----

    public const string Acronym = "[Acronym]";
    public const string Term = "[Term]";
}
