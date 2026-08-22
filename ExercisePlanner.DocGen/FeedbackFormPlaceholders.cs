namespace ExercisePlanner.DocGen;

/// <summary>
/// The literal placeholder strings in FEMA's Participant Feedback Form template.
/// </summary>
/// <remarks>
/// The feedback form is filled in <em>by the participant</em> during and after the exercise, so almost
/// every field is deliberately left blank for them — strengths, areas for improvement, training
/// attended, free-text comments. We pre-fill only the identity header (which exercise, whose) so the
/// participant does not have to. The rest are declared for the completeness test but kept as FEMA's
/// prompts (D9).
/// </remarks>
public static class FeedbackFormPlaceholders
{
    public const string ExerciseName = "[Exercise Name]";
    public const string SponsorOrganizationBanner = "[Sponsor Organization]";
    public const string JurisdictionOrOrganization = "[jurisdiction/organization]";

    // Participant-completed fields — left as prompts for the person filling the form.
    public const string ListStrengths = "[List strengths]";
    public const string ObjectiveForExercise = "[List objective for this exercise]";
    public const string ListAreasForImprovement = "[List areas for improvement]";
    public const string CapabilityForExercise = "[List capability for this exercise]";
    public const string TrainingCourse = "[Insert training course offered]";
    public const string FreeText = "[Free text]";
}
