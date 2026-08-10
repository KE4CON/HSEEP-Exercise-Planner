namespace ExercisePlanner.Domain;

/// <summary>
/// The HSEEP document set. Which of these an exercise actually needs depends on its type — see
/// <see cref="HseepDocumentSet"/>.
/// </summary>
public enum HseepDocumentType
{
    /// <summary>Situation Manual — participant reference for discussion-based exercises.</summary>
    SituationManual,

    /// <summary>Exercise Plan — the "how it runs" document for players and observers.</summary>
    ExercisePlan,

    /// <summary>Controller/Evaluator Handbook — control and evaluation staff only (COSIN + EvalPlan).</summary>
    ControllerEvaluatorHandbook,

    /// <summary>Master Scenario Events List — the chronological list of injects that drives play.</summary>
    MasterScenarioEventsList,

    /// <summary>Exercise Evaluation Guides — evaluator data-collection tools, one chain per objective.</summary>
    ExerciseEvaluationGuides,

    /// <summary>Extent of Play Agreement.</summary>
    ExtentOfPlayAgreement,

    /// <summary>Facilitator guide / multimedia briefing deck.</summary>
    FacilitatorGuide,

    /// <summary>Participant feedback form and sign-in sheet.</summary>
    ParticipantFeedbackForm,

    /// <summary>After-Action Report / Improvement Plan — the capstone document.</summary>
    AfterActionReportImprovementPlan
}

/// <summary>How strongly a document is called for by a given exercise type.</summary>
public enum DocumentRequirement
{
    /// <summary>Not used for this exercise type.</summary>
    NotApplicable,

    /// <summary>Produced if the planner wants it.</summary>
    Optional,

    /// <summary>Required once the exercise is marked complex; otherwise optional.</summary>
    RequiredWhenComplex,

    /// <summary>Always required for this exercise type.</summary>
    Required
}

/// <summary>
/// The document matrix: which HSEEP documents each exercise type calls for.
/// </summary>
/// <remarks>
/// Source: <c>docs/reference/HSEEP_Research_and_Requirements.pdf</c> §7, "The required documents
/// &amp; forms". The matrix there is stated per family (discussion-based / operations-based) with
/// two type-specific notes, both reproduced here:
/// <list type="bullet">
///   <item>SitMan is "Core (TTX/Game)" — required for a tabletop or a game, optional for the
///   lighter seminar and workshop, and not used for operations-based exercises.</item>
///   <item>MSEL and EEGs are "Complex TTX" for discussion-based exercises.</item>
/// </list>
/// One deliberate extension beyond the source (decision D7): the MSEL/EEG rows are extended from
/// "complex TTX" to cover a complex <see cref="ExerciseType.Game"/> as well. A game is
/// scenario-driven in the same way a tabletop is, the SitMan row already groups the two, and EEGs
/// feed the AAR/IP — which every exercise type requires. A seminar and a workshop stay
/// <see cref="DocumentRequirement.NotApplicable"/>: they have no injects to sequence.
/// </remarks>
public static class HseepDocumentSet
{
    /// <summary>Every document type, in the order the research matrix lists them.</summary>
    public static IReadOnlyList<HseepDocumentType> All { get; } =
    [
        HseepDocumentType.SituationManual,
        HseepDocumentType.ExercisePlan,
        HseepDocumentType.ControllerEvaluatorHandbook,
        HseepDocumentType.MasterScenarioEventsList,
        HseepDocumentType.ExerciseEvaluationGuides,
        HseepDocumentType.ExtentOfPlayAgreement,
        HseepDocumentType.FacilitatorGuide,
        HseepDocumentType.ParticipantFeedbackForm,
        HseepDocumentType.AfterActionReportImprovementPlan
    ];

    /// <summary>How strongly <paramref name="document"/> is called for by <paramref name="type"/>.</summary>
    public static DocumentRequirement RequirementFor(HseepDocumentType document, ExerciseType type)
    {
        var operationsBased = type.IsOperationsBased();

        return document switch
        {
            // "Core (TTX/Game)" for discussion-based; not used operations-based.
            HseepDocumentType.SituationManual when operationsBased => DocumentRequirement.NotApplicable,
            HseepDocumentType.SituationManual => type is ExerciseType.TabletopExercise or ExerciseType.Game
                ? DocumentRequirement.Required
                : DocumentRequirement.Optional,

            HseepDocumentType.ExercisePlan => operationsBased
                ? DocumentRequirement.Required
                : DocumentRequirement.Optional,

            HseepDocumentType.ControllerEvaluatorHandbook => operationsBased
                ? DocumentRequirement.Required
                : DocumentRequirement.RequiredWhenComplex,

            // "Complex TTX" — see the remarks on Game.
            HseepDocumentType.MasterScenarioEventsList or
            HseepDocumentType.ExerciseEvaluationGuides when operationsBased => DocumentRequirement.Required,
            HseepDocumentType.MasterScenarioEventsList or
            HseepDocumentType.ExerciseEvaluationGuides =>
                type is ExerciseType.TabletopExercise or ExerciseType.Game
                    ? DocumentRequirement.RequiredWhenComplex
                    : DocumentRequirement.NotApplicable,

            HseepDocumentType.ExtentOfPlayAgreement => operationsBased
                ? DocumentRequirement.Required
                : DocumentRequirement.NotApplicable,

            HseepDocumentType.FacilitatorGuide => operationsBased
                ? DocumentRequirement.Optional
                : DocumentRequirement.Required,

            HseepDocumentType.ParticipantFeedbackForm or
            HseepDocumentType.AfterActionReportImprovementPlan => DocumentRequirement.Required,

            _ => throw new ArgumentOutOfRangeException(nameof(document), document, "Unknown document type.")
        };
    }

    /// <summary>
    /// True when the document must be produced for an exercise of this type and complexity.
    /// </summary>
    public static bool IsRequired(HseepDocumentType document, ExerciseType type, bool isComplex)
        => RequirementFor(document, type) switch
        {
            DocumentRequirement.Required => true,
            DocumentRequirement.RequiredWhenComplex => isComplex,
            _ => false
        };

    /// <summary>
    /// True when the document may be produced at all — required, conditionally required, or optional.
    /// Anything else is not part of this exercise type's document set.
    /// </summary>
    public static bool IsApplicable(HseepDocumentType document, ExerciseType type)
        => RequirementFor(document, type) != DocumentRequirement.NotApplicable;

    /// <summary>The documents that must be produced for this exercise type and complexity.</summary>
    public static IReadOnlyList<HseepDocumentType> RequiredFor(ExerciseType type, bool isComplex)
        => [.. All.Where(d => IsRequired(d, type, isComplex))];

    /// <summary>Every document this exercise type can produce, required or optional.</summary>
    public static IReadOnlyList<HseepDocumentType> ApplicableTo(ExerciseType type)
        => [.. All.Where(d => IsApplicable(d, type))];
}
