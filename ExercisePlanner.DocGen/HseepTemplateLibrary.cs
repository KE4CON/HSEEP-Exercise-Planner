using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Where each HSEEP document's template lives inside the FEMA template library, as the files ship
/// from PrepToolkit.
/// </summary>
/// <remarks>
/// The paths are FEMA's own file names, kept verbatim rather than renamed, so that swapping in a
/// newer revision of the library is a copy rather than a rename exercise (PLAN §8, template drift).
/// See <c>templates/hseep-2020/README.md</c> for provenance.
/// </remarks>
public static class HseepTemplateLibrary
{
    private const string DesignAndDevelopment = "Design and Development";

    private static readonly Dictionary<HseepDocumentType, string> Paths = new()
    {
        [HseepDocumentType.SituationManual] =
            $"{DesignAndDevelopment}/Situation Manual_Design and Development_HSEEP Template_2020_508.docx",

        [HseepDocumentType.ExercisePlan] =
            $"{DesignAndDevelopment}/Exercise Plan_Design and Development_HSEEP Template_2020_508.docx",

        [HseepDocumentType.ControllerEvaluatorHandbook] =
            $"{DesignAndDevelopment}/Controller Evaluator Handbook_Design and Development_HSEEP Template_2020_508.docx",

        [HseepDocumentType.ExtentOfPlayAgreement] =
            $"{DesignAndDevelopment}/Extent of Play Agreement_Design and Development_HSEEP Template_2020_508.docx",

        [HseepDocumentType.FacilitatorGuide] =
            $"{DesignAndDevelopment}/Facilitator Guide_Design and Development_HSEEP Template_2020_508.docx",

        [HseepDocumentType.ParticipantFeedbackForm] =
            "Conduct/Participant Feedback Form_Conduct_HSEEP Template_2020_508.docx",

        [HseepDocumentType.AfterActionReportImprovementPlan] =
            "Improvement Planning/After Action Report_Improvement Plan_Improvement Planning_HSEEP Template_2020_508.docx",

        // The MSEL ships only as a legacy binary .xls, which DocumentFormat.OpenXml cannot open.
        // Deliberately absent until that is decided — see templates/hseep-2020/README.md.
        // [HseepDocumentType.MasterScenarioEventsList] = ...

        // EEGs are one template per capability per mission area, not a single file, so they are
        // resolved separately rather than through this table.
    };

    /// <summary>The library-relative path of the template, or <c>null</c> if there isn't one.</summary>
    public static string? PathFor(HseepDocumentType documentType)
        => Paths.TryGetValue(documentType, out var path) ? path : null;

    /// <summary>The document types this library can currently generate from a single template.</summary>
    public static IReadOnlyCollection<HseepDocumentType> AvailableDocumentTypes => Paths.Keys;
}
