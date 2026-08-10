using System.Text.Json;
using ExercisePlanner.Domain;
using ExercisePlanner.Services;

namespace ExercisePlanner.Services.Tests;

public sealed class ExerciseStoreTests : IDisposable
{
    private readonly string _directory =
        Path.Combine(Path.GetTempPath(), "hseep-exercise-store-tests", Guid.NewGuid().ToString("N"));

    private readonly ExerciseStore _store = new();

    private string PathFor(string name) => Path.Combine(_directory, name + ExerciseFileFormat.FileExtension);

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public async Task A_saved_exercise_loads_back_identical()
    {
        // The single most important guarantee in the app: the planner's file is their work,
        // unchanged. Record value semantics make this a real equality check, field for field.
        var original = SampleExercise.FullyPopulated();
        var path = PathFor("round-trip");

        await _store.SaveAsync(original, path);
        var loaded = await _store.LoadAsync(path);

        Assert.Equal(original, loaded);
    }

    [Fact]
    public async Task The_round_tripped_exercise_is_still_internally_consistent()
    {
        var path = PathFor("still-valid");

        await _store.SaveAsync(SampleExercise.FullyPopulated(), path);
        var loaded = await _store.LoadAsync(path);

        Assert.DoesNotContain(
            ExerciseValidator.Validate(loaded),
            i => i.Severity == ValidationSeverity.Error);
    }

    [Fact]
    public async Task An_exercise_with_nothing_but_a_name_and_type_round_trips()
    {
        var original = new Exercise { Name = "Barely started", Type = ExerciseType.Seminar };
        var path = PathFor("minimal");

        await _store.SaveAsync(original, path);

        Assert.Equal(original, await _store.LoadAsync(path));
    }

    [Fact]
    public async Task Saving_creates_the_directory_if_it_is_not_there_yet()
    {
        var path = Path.Combine(_directory, "nested", "deeper", "new" + ExerciseFileFormat.FileExtension);

        await _store.SaveAsync(SampleExercise.FullyPopulated(), path);

        Assert.True(File.Exists(path));
    }

    [Fact]
    public async Task Saving_over_an_existing_file_replaces_it_and_leaves_no_temporary_file_behind()
    {
        var path = PathFor("overwrite");

        await _store.SaveAsync(new Exercise { Name = "First", Type = ExerciseType.Seminar }, path);
        await _store.SaveAsync(new Exercise { Name = "Second", Type = ExerciseType.Workshop }, path);

        var loaded = await _store.LoadAsync(path);

        Assert.Equal("Second", loaded.Name);
        Assert.Equal(ExerciseType.Workshop, loaded.Type);
        Assert.Empty(Directory.GetFiles(_directory, "*.saving"));
    }

    [Fact]
    public async Task An_exercise_that_does_not_validate_can_still_be_saved()
    {
        // Work in progress is still the planner's work. Validation reports; it never blocks a save.
        var incoherent = new Exercise
        {
            Name = "Half finished",
            Type = ExerciseType.TabletopExercise,
            StartDate = new DateOnly(2026, 5, 10),
            EndDate = new DateOnly(2026, 5, 1)
        };
        var path = PathFor("incoherent");

        await _store.SaveAsync(incoherent, path);

        Assert.Equal(incoherent, await _store.LoadAsync(path));
        Assert.False(ExerciseValidator.IsCoherent(incoherent));
    }

    [Fact]
    public async Task Enums_and_dates_are_written_as_readable_text()
    {
        // An exercise file is one the planner owns and can open in any editor — and writing enum
        // names rather than numbers is what stops a future enum reorder silently changing old files.
        var path = PathFor("readable");
        await _store.SaveAsync(SampleExercise.FullyPopulated(), path);

        var json = await File.ReadAllTextAsync(path);

        Assert.Contains("\"FunctionalExercise\"", json);
        Assert.Contains("\"ForOfficialUseOnly\"", json);
        Assert.Contains("\"2026-09-12\"", json);
        Assert.Contains("\"schemaVersion\": 1", json);
    }

    [Fact]
    public async Task Loading_a_file_that_is_not_there_says_so()
    {
        await Assert.ThrowsAsync<FileNotFoundException>(
            () => _store.LoadAsync(PathFor("never-saved")));
    }

    [Fact]
    public async Task Loading_something_that_is_not_an_exercise_file_fails_loudly()
    {
        var path = PathFor("garbage");
        Directory.CreateDirectory(_directory);
        await File.WriteAllTextAsync(path, "this is not JSON at all");

        var exception = await Assert.ThrowsAsync<ExerciseFileException>(() => _store.LoadAsync(path));

        Assert.IsType<JsonException>(exception.InnerException);
    }

    [Fact]
    public async Task A_file_from_a_newer_version_of_the_app_is_refused_with_an_explanation()
    {
        var path = PathFor("from-the-future");
        Directory.CreateDirectory(_directory);
        await File.WriteAllTextAsync(
            path,
            """
            {
              "schemaVersion": 9999,
              "exercise": { "name": "Future", "type": "Seminar" }
            }
            """);

        var exception = await Assert.ThrowsAsync<ExerciseFileException>(() => _store.LoadAsync(path));

        Assert.Contains("newer version", exception.Message);
    }

    [Fact]
    public async Task A_cancelled_save_does_not_leave_a_partial_file_where_the_exercise_was()
    {
        var path = PathFor("cancelled");
        await _store.SaveAsync(new Exercise { Name = "Good copy", Type = ExerciseType.Seminar }, path);

        using var cancelled = new CancellationTokenSource();
        await cancelled.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _store.SaveAsync(SampleExercise.FullyPopulated(), path, cancelled.Token));

        // The previous save is intact and no temporary file is left lying around.
        Assert.Equal("Good copy", (await _store.LoadAsync(path)).Name);
        Assert.Empty(Directory.GetFiles(_directory, "*.saving"));
    }
}
