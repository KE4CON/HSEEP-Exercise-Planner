namespace ExercisePlanner.Domain;

/// <summary>
/// One of the 32 Core Capabilities of the National Preparedness Goal. This is catalog (seed) data —
/// the exercise itself never copies these fields, it references <see cref="Id"/>.
/// </summary>
public sealed record CoreCapability
{
    /// <summary>Stable slug identifier. See <see cref="CoreCapabilityIds"/>.</summary>
    public required string Id { get; init; }

    /// <summary>The official National Preparedness Goal name.</summary>
    public required string Name { get; init; }

    /// <summary>
    /// A short plain-language name shown before the formal one, so a newcomer never has to decode
    /// doctrine vocabulary to pick a capability (F11, F18).
    /// </summary>
    public required string PlainLanguageName { get; init; }

    /// <summary>One or two sentences explaining what the capability covers, in plain language.</summary>
    public required string Description { get; init; }

    /// <summary>
    /// The mission areas this capability belongs to. The three cross-cutting capabilities
    /// (Planning, Public Information and Warning, Operational Coordination) belong to all five.
    /// </summary>
    public EquatableList<MissionArea> MissionAreas { get; init; } = [];
}
