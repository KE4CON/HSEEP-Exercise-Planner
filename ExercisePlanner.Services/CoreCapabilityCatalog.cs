using System.Collections.Frozen;
using System.Reflection;
using System.Text.Json;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>
/// The seeded catalog of the 32 Core Capabilities of the National Preparedness Goal.
/// </summary>
/// <remarks>
/// The catalog is bundled as an embedded resource, so it is available offline with no file paths to
/// get wrong and nothing for a user to accidentally delete. It is read-only reference data: an
/// exercise stores capability <em>ids</em> and looks the rest up here.
/// </remarks>
public sealed class CoreCapabilityCatalog
{
    private const string ResourceName = "ExercisePlanner.Services.Catalog.core-capabilities.json";

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReadCommentHandling = JsonCommentHandling.Skip,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    private static readonly Lazy<CoreCapabilityCatalog> LazyDefault = new(Load, isThreadSafe: true);

    private readonly FrozenDictionary<string, CoreCapability> _byId;

    private CoreCapabilityCatalog(IReadOnlyList<CoreCapability> capabilities)
    {
        Capabilities = capabilities;
        _byId = capabilities.ToFrozenDictionary(c => c.Id, StringComparer.Ordinal);
    }

    /// <summary>The shared catalog instance. Immutable, so it is safe to share.</summary>
    public static CoreCapabilityCatalog Default => LazyDefault.Value;

    /// <summary>All 32 capabilities, in catalog order.</summary>
    public IReadOnlyList<CoreCapability> Capabilities { get; }

    /// <summary>The capability with this id, or <c>null</c> if there is no such capability.</summary>
    public CoreCapability? Find(string id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return _byId.TryGetValue(id, out var capability) ? capability : null;
    }

    /// <summary>The capability with this id.</summary>
    /// <exception cref="KeyNotFoundException">There is no capability with that id.</exception>
    public CoreCapability Get(string id)
        => Find(id) ?? throw new KeyNotFoundException($"'{id}' is not a core capability id.");

    /// <summary>True when <paramref name="id"/> names a real core capability.</summary>
    public bool Contains(string id)
    {
        ArgumentNullException.ThrowIfNull(id);
        return _byId.ContainsKey(id);
    }

    /// <summary>
    /// The capabilities in a mission area. The three cross-cutting capabilities appear in every one.
    /// </summary>
    public IReadOnlyList<CoreCapability> InMissionArea(MissionArea missionArea)
        => [.. Capabilities.Where(c => c.MissionAreas.Contains(missionArea))];

    private static CoreCapabilityCatalog Load()
    {
        var assembly = Assembly.GetExecutingAssembly();

        using var stream = assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException(
                $"The core capability catalog resource '{ResourceName}' is missing from {assembly.GetName().Name}. " +
                "It should be embedded by the .csproj.");

        var capabilities = JsonSerializer.Deserialize<List<CoreCapability>>(stream, SerializerOptions)
            ?? throw new InvalidOperationException("The core capability catalog is empty or malformed.");

        return new CoreCapabilityCatalog(capabilities);
    }
}
