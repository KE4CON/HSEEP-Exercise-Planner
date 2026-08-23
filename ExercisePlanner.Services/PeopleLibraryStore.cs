using System.Text.Json;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>
/// Persists the reusable people library as one local JSON file the planner owns — offline, no account,
/// shared across all their exercises.
/// </summary>
/// <remarks>
/// This is a small convenience store, so it is synchronous and forgiving: a missing file reads as an
/// empty library rather than an error, and saving creates the folder if needed and writes atomically
/// (temp file + move) so an interrupted save can't corrupt the library.
/// </remarks>
public sealed class PeopleLibraryStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string _path;

    public PeopleLibraryStore(string? path = null) => _path = path ?? DefaultPath();

    /// <summary>The default library location under the user's application-data folder.</summary>
    public static string DefaultPath() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "HSEEP Exercise Planner",
        "people-library.json");

    /// <summary>The people in the library, sorted by name. Empty if there is no library yet.</summary>
    public IReadOnlyList<LibraryPerson> Load()
    {
        if (!File.Exists(_path))
        {
            return [];
        }

        try
        {
            using var stream = File.OpenRead(_path);
            var people = JsonSerializer.Deserialize<List<LibraryPerson>>(stream, SerializerOptions);
            return people is null
                ? []
                : [.. people.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase)];
        }
        catch (JsonException)
        {
            // A corrupt library should not crash the app; treat it as empty and let the next save heal it.
            return [];
        }
    }

    /// <summary>Replaces the library with <paramref name="people"/>.</summary>
    public void Save(IEnumerable<LibraryPerson> people)
    {
        ArgumentNullException.ThrowIfNull(people);

        var directory = Path.GetDirectoryName(_path);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var ordered = people.OrderBy(p => p.Name, StringComparer.OrdinalIgnoreCase).ToList();

        var temporaryPath = _path + ".saving";
        File.WriteAllText(temporaryPath, JsonSerializer.Serialize(ordered, SerializerOptions));
        File.Move(temporaryPath, _path, overwrite: true);
    }
}
