namespace ExercisePlanner.Domain;

/// <summary>
/// Handling/sensitivity marking applied to generated documents. Scenario detail, the MSEL, and the
/// AAR/IP are the usual candidates. The app never auto-publishes or transmits anything; this only
/// controls the banner text placed on generated output.
/// </summary>
public enum HandlingMarking
{
    /// <summary>No marking banner.</summary>
    None,

    /// <summary>For Official Use Only — still widespread in the field.</summary>
    ForOfficialUseOnly,

    /// <summary>Controlled Unclassified Information — the current federal designation.</summary>
    ControlledUnclassifiedInformation,

    /// <summary>Organisation-specific wording supplied in <c>Exercise.CustomHandlingText</c>.</summary>
    Custom
}
