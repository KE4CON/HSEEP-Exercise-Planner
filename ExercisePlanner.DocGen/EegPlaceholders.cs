namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's Exercise Evaluation Guide (EEG) templates. The 48 EEG
/// templates share the same placeholder set, so one class covers them all.
/// </summary>
/// <remarks>
/// The EEG is the evaluator's data-collection form for one capability. We fill the identity header,
/// the exercise objective, and the capability's targets and critical tasks (from the exercise's own
/// capability definitions) — both in the page-1 definition section and the rating table. The rating
/// fields, the source references, the venue and the evaluator's own details are the evaluator's to
/// complete during the exercise, so they are declared but left as FEMA's prompts (D9).
/// </remarks>
public static class EegPlaceholders
{
    // ---- Identity header ----

    public const string ExerciseName = "[Insert Exercise Name]";
    public const string ExerciseDate = "[Insert Exercise Date]";
    public const string JurisdictionOrOrganization = "[Insert Jurisdiction or Organization]";
    public const string VenueName = "[Insert Venue Name]";
    public const string ExerciseObjective = "[Insert exercise objective]";

    // ---- Page 1: target definitions (generic prompts, filled positionally per target block) ----

    public const string CustomizedTarget = "[Insert customized target based on plans and assessments]";
    public const string CriticalTaskFirst = "[Insert task from frameworks, plans, or Standard Operating Procedures (SOPs)]";
    public const string CriticalTask = "[Insert task from frameworks, plans, or SOPs]";
    public const string SourceReference = "[Insert name of plan, policy, procedure, or reference]";

    // ---- Rating table: numbered references back to page 1 ----

    public const string RatingTarget1 = "[Insert Organizational Capability Target 1 from page 1]";
    public const string RatingTasks1 = "[Insert Organizational Capability Target 1 Critical Tasks from page 1]";
    public const string RatingTarget2 = "[Insert Organizational Capability Target 2 from page 1]";
    public const string RatingTasks2 = "[Insert Organizational Capability Target 2 Critical Tasks from page 1]";
    public const string RatingTarget3 = "[Insert Organizational Capability Target 3 from page 1]";

    // FEMA's own typo: the third row's tasks reference reads "from page", not "from page 1".
    public const string RatingTasks3 = "[Insert Organizational Capability Target 3 Critical Tasks from page]";

    public const string ObservationNotes = "[Observation notes and explanation of rating]";
    public const string TargetRating = "[Target rating]";
    public const string TotalRating = "[Enter Total Rating here]";

    // ---- Evaluator information (the evaluator fills these) ----

    public const string EvaluatorField = "[Insert]";

    // ---- Cover / footer ----

    public const string ExerciseNameBanner = "[Exercise Name]";
    public const string SponsorOrganizationBanner = "[Sponsor Organization]";
    public const string ProtectiveMarking = "[PROTECTIVE MARKING, AS APPROPRIATE]";
}
