using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Maps a (mission area, core capability) pair to its Exercise Evaluation Guide template in the FEMA
/// library.
/// </summary>
/// <remarks>
/// The EEGs are the one part of the library that is not a single file per document type: there is one
/// guide per capability <em>per mission area</em> (48 in all), and FEMA's file names abbreviate the
/// capability names inconsistently — "Operational Communication" (no s), "Fatality Management Systems"
/// (the catalog says "Services"), "Onscene". So the mapping is stated explicitly here rather than
/// derived by matching names, and each entry was verified against the shipped files. Keys use the
/// capability ids from <see cref="CoreCapabilityIds"/>.
/// </remarks>
public static class EegTemplateLibrary
{
    private const string Root = "Exercise Evaluation Guides";

    private static readonly Dictionary<(MissionArea, string), string> Paths = new()
    {
        [(MissionArea.Mitigation, "community-resilience")] =
            $"{Root}/Mitigation/Mitigation_Community Resilience_HSEEP Template_2020_508.docx",
        [(MissionArea.Mitigation, "long-term-vulnerability-reduction")] =
            $"{Root}/Mitigation/Mitigation_LongTerm Vulnerability Reduction_HSEEP Template_2020_508.docx",
        [(MissionArea.Mitigation, "operational-coordination")] =
            $"{Root}/Mitigation/Mitigation_Operational Coordination_HSEEP Template_2020_508.docx",
        [(MissionArea.Mitigation, "planning")] =
            $"{Root}/Mitigation/Mitigation_Planning_HSEEP Template_2020_508.docx",
        [(MissionArea.Mitigation, "public-information-and-warning")] =
            $"{Root}/Mitigation/Mitigation_Public Information_Warning_HSEEP Template_2020_508.docx",
        [(MissionArea.Mitigation, "risk-and-disaster-resilience-assessment")] =
            $"{Root}/Mitigation/Mitigation_Risk_Disaster Resilience Assessment_HSEEP Template_2020_508.docx",
        [(MissionArea.Mitigation, "threats-and-hazards-identification")] =
            $"{Root}/Mitigation/Mitigation_Threats_Hazards Identification_HSEEP Template_2020_508.docx",
        [(MissionArea.Prevention, "forensics-and-attribution")] =
            $"{Root}/Prevention/Prevention_Forensics_Attribution_HSEEP Template_2020_508.docx",
        [(MissionArea.Prevention, "intelligence-and-information-sharing")] =
            $"{Root}/Prevention/Prevention_Intelligence_Information Sharing_HSEEP Template_2020_508.docx",
        [(MissionArea.Prevention, "interdiction-and-disruption")] =
            $"{Root}/Prevention/Prevention_Interdiction_Disruption_HSEEP Template_2020_508.docx",
        [(MissionArea.Prevention, "operational-coordination")] =
            $"{Root}/Prevention/Prevention_Operational Coordination_HSEEP Template_2020_508.docx",
        [(MissionArea.Prevention, "planning")] =
            $"{Root}/Prevention/Prevention_Planning_HSEEP Template_2020_508.docx",
        [(MissionArea.Prevention, "public-information-and-warning")] =
            $"{Root}/Prevention/Prevention_Public Information_Warning_HSEEP Template_2020_508.docx",
        [(MissionArea.Prevention, "screening-search-and-detection")] =
            $"{Root}/Prevention/Prevention_Screening_Search_Detection_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "access-control-and-identity-verification")] =
            $"{Root}/Protection/Protection_Access_Control_Identity Verification_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "cybersecurity")] =
            $"{Root}/Protection/Protection_Cybersecurity_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "intelligence-and-information-sharing")] =
            $"{Root}/Protection/Protection_Intelligence_Information Sharing_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "interdiction-and-disruption")] =
            $"{Root}/Protection/Protection_Interdiction_Disruption_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "operational-coordination")] =
            $"{Root}/Protection/Protection_Operational Coordination_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "physical-protective-measures")] =
            $"{Root}/Protection/Protection_Physical Protective Measures_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "planning")] =
            $"{Root}/Protection/Protection_Planning_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "public-information-and-warning")] =
            $"{Root}/Protection/Protection_Public Information_Warning_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "risk-management-for-protection-programs-and-activities")] =
            $"{Root}/Protection/Protection_Risk Management_Protection Programs_Activities_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "screening-search-and-detection")] =
            $"{Root}/Protection/Protection_Screening_Search_Detection_HSEEP Template_2020_508.docx",
        [(MissionArea.Protection, "supply-chain-integrity-and-security")] =
            $"{Root}/Protection/Protection_Supply Chain Integrity_Security_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "economic-recovery")] =
            $"{Root}/Recovery/Recovery_Economic Recovery_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "health-and-social-services")] =
            $"{Root}/Recovery/Recovery_Health_Social Services_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "housing")] =
            $"{Root}/Recovery/Recovery_Housing_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "infrastructure-systems")] =
            $"{Root}/Recovery/Recovery_Infrastructure Systems_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "natural-and-cultural-resources")] =
            $"{Root}/Recovery/Recovery_Natural_Cultural Resources_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "operational-coordination")] =
            $"{Root}/Recovery/Recovery_Operational Coordination_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "planning")] =
            $"{Root}/Recovery/Recovery_Planning_HSEEP Template_2020_508.docx",
        [(MissionArea.Recovery, "public-information-and-warning")] =
            $"{Root}/Recovery/Recovery_Public Information_Warning_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "critical-transportation")] =
            $"{Root}/Response/Response_Critical Transportation_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "environmental-response-health-and-safety")] =
            $"{Root}/Response/Response_Environmental Response_Health_Safety_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "fatality-management-services")] =
            $"{Root}/Response/Response_Fatality Management Systems_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "fire-management-and-suppression")] =
            $"{Root}/Response/Response_Fire Management_Suppression_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "infrastructure-systems")] =
            $"{Root}/Response/Response_Infrastructure Systems_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "logistics-and-supply-chain-management")] =
            $"{Root}/Response/Response_Logistics_Supply Chain Management_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "mass-care-services")] =
            $"{Root}/Response/Response_Mass Care Services_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "mass-search-and-rescue-operations")] =
            $"{Root}/Response/Response_Mass Search_Rescue Operations_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "on-scene-security-protection-and-law-enforcement")] =
            $"{Root}/Response/Response_Onscene Security_Protection_Law Enforcement_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "operational-communications")] =
            $"{Root}/Response/Response_Operational Communication_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "operational-coordination")] =
            $"{Root}/Response/Response_Operational Coordination_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "planning")] =
            $"{Root}/Response/Response_Planning_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "public-health-healthcare-and-emergency-medical-services")] =
            $"{Root}/Response/Response_Public Health_Healthcare_Emergency Medical Services_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "public-information-and-warning")] =
            $"{Root}/Response/Response_Public Information_Warning_HSEEP Template_2020_508.docx",
        [(MissionArea.Response, "situational-assessment")] =
            $"{Root}/Response/Response_Situational Assessment_HSEEP Template_2020_508.docx"
    };

    /// <summary>The template path for a capability in a mission area, or <c>null</c> if there isn't one.</summary>
    public static string? PathFor(MissionArea missionArea, string coreCapabilityId)
        => Paths.TryGetValue((missionArea, coreCapabilityId), out var path) ? path : null;

    /// <summary>Every (mission area, capability) pair the library has an EEG for.</summary>
    public static IReadOnlyCollection<(MissionArea MissionArea, string CoreCapabilityId)> AvailablePairs
        => Paths.Keys;

    /// <summary>
    /// Chooses the mission area to evaluate <paramref name="coreCapabilityId"/> under: the first of the
    /// exercise's own mission areas that has a guide for it, falling back to any mission area that
    /// does. Returns <c>null</c> only if no EEG exists for the capability at all.
    /// </summary>
    public static MissionArea? ResolveMissionArea(
        string coreCapabilityId,
        IReadOnlyList<MissionArea> exerciseMissionAreas)
    {
        foreach (var missionArea in exerciseMissionAreas)
        {
            if (Paths.ContainsKey((missionArea, coreCapabilityId)))
            {
                return missionArea;
            }
        }

        foreach (var missionArea in Enum.GetValues<MissionArea>())
        {
            if (Paths.ContainsKey((missionArea, coreCapabilityId)))
            {
                return missionArea;
            }
        }

        return null;
    }
}
