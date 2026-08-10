namespace ExercisePlanner.Domain;

/// <summary>
/// The identifiers of the 32 Core Capabilities, so code and tests never spell one as a loose string
/// literal. The capability <em>data</em> (names, descriptions, mission areas) lives in the seeded
/// catalog; these are only the keys into it, and a catalog integrity test asserts the two agree
/// exactly in both directions.
/// </summary>
public static class CoreCapabilityIds
{
    // Cross-cutting — present in all five mission areas.
    public const string Planning = "planning";
    public const string PublicInformationAndWarning = "public-information-and-warning";
    public const string OperationalCoordination = "operational-coordination";

    // Prevention and Protection.
    public const string IntelligenceAndInformationSharing = "intelligence-and-information-sharing";
    public const string InterdictionAndDisruption = "interdiction-and-disruption";
    public const string ScreeningSearchAndDetection = "screening-search-and-detection";

    // Prevention.
    public const string ForensicsAndAttribution = "forensics-and-attribution";

    // Protection.
    public const string AccessControlAndIdentityVerification = "access-control-and-identity-verification";
    public const string Cybersecurity = "cybersecurity";
    public const string PhysicalProtectiveMeasures = "physical-protective-measures";
    public const string RiskManagementForProtectionProgramsAndActivities = "risk-management-for-protection-programs-and-activities";
    public const string SupplyChainIntegrityAndSecurity = "supply-chain-integrity-and-security";

    // Mitigation.
    public const string CommunityResilience = "community-resilience";
    public const string LongTermVulnerabilityReduction = "long-term-vulnerability-reduction";
    public const string RiskAndDisasterResilienceAssessment = "risk-and-disaster-resilience-assessment";
    public const string ThreatsAndHazardsIdentification = "threats-and-hazards-identification";

    // Response.
    public const string CriticalTransportation = "critical-transportation";
    public const string EnvironmentalResponseHealthAndSafety = "environmental-response-health-and-safety";
    public const string FatalityManagementServices = "fatality-management-services";
    public const string FireManagementAndSuppression = "fire-management-and-suppression";
    public const string LogisticsAndSupplyChainManagement = "logistics-and-supply-chain-management";
    public const string MassCareServices = "mass-care-services";
    public const string MassSearchAndRescueOperations = "mass-search-and-rescue-operations";
    public const string OnSceneSecurityProtectionAndLawEnforcement = "on-scene-security-protection-and-law-enforcement";
    public const string OperationalCommunications = "operational-communications";
    public const string PublicHealthHealthcareAndEmergencyMedicalServices = "public-health-healthcare-and-emergency-medical-services";
    public const string SituationalAssessment = "situational-assessment";

    // Response and Recovery.
    public const string InfrastructureSystems = "infrastructure-systems";

    // Recovery.
    public const string EconomicRecovery = "economic-recovery";
    public const string HealthAndSocialServices = "health-and-social-services";
    public const string Housing = "housing";
    public const string NaturalAndCulturalResources = "natural-and-cultural-resources";

    /// <summary>All 32 identifiers.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Planning,
        PublicInformationAndWarning,
        OperationalCoordination,
        IntelligenceAndInformationSharing,
        InterdictionAndDisruption,
        ScreeningSearchAndDetection,
        ForensicsAndAttribution,
        AccessControlAndIdentityVerification,
        Cybersecurity,
        PhysicalProtectiveMeasures,
        RiskManagementForProtectionProgramsAndActivities,
        SupplyChainIntegrityAndSecurity,
        CommunityResilience,
        LongTermVulnerabilityReduction,
        RiskAndDisasterResilienceAssessment,
        ThreatsAndHazardsIdentification,
        CriticalTransportation,
        EnvironmentalResponseHealthAndSafety,
        FatalityManagementServices,
        FireManagementAndSuppression,
        LogisticsAndSupplyChainManagement,
        MassCareServices,
        MassSearchAndRescueOperations,
        OnSceneSecurityProtectionAndLawEnforcement,
        OperationalCommunications,
        PublicHealthHealthcareAndEmergencyMedicalServices,
        SituationalAssessment,
        InfrastructureSystems,
        EconomicRecovery,
        HealthAndSocialServices,
        Housing,
        NaturalAndCulturalResources
    ];

    /// <summary>The number of core capabilities in the National Preparedness Goal.</summary>
    public const int Count = 32;
}
