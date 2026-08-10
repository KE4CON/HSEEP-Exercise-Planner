using System.Text.Json;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>Loads and saves exercises as local files.</summary>
public interface IExerciseStore
{
    /// <summary>Saves <paramref name="exercise"/> to <paramref name="path"/>, replacing what is there.</summary>
    Task SaveAsync(Exercise exercise, string path, CancellationToken cancellationToken = default);

    /// <summary>Loads the exercise stored at <paramref name="path"/>.</summary>
    /// <exception cref="ExerciseFileException">The file is not a readable exercise file.</exception>
    Task<Exercise> LoadAsync(string path, CancellationToken cancellationToken = default);
}

/// <summary>
/// The offline-first exercise store: one exercise, one local file the planner owns. No account, no
/// backend, no network.
/// </summary>
/// <remarks>
/// Saving is deliberately unconditional — an exercise that does not yet validate is still the
/// planner's work and must be saveable. Validation reports; it does not gate.
/// </remarks>
public sealed class ExerciseStore : IExerciseStore
{
    public async Task SaveAsync(Exercise exercise, string path, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var file = new ExerciseFile { Exercise = exercise };

        // Write to a sibling temp file and move it into place, so an interrupted save can never
        // leave the planner with a half-written exercise where their work used to be.
        var temporaryPath = path + ".saving";

        try
        {
            await using (var stream = File.Create(temporaryPath))
            {
                await JsonSerializer
                    .SerializeAsync(stream, file, ExerciseFileFormat.SerializerOptions, cancellationToken)
                    .ConfigureAwait(false);
            }

            File.Move(temporaryPath, path, overwrite: true);
        }
        catch
        {
            TryDeleteTemporaryFile(temporaryPath);
            throw;
        }
    }

    public async Task<Exercise> LoadAsync(string path, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"There is no exercise file at '{path}'.", path);
        }

        ExerciseFile? file;

        await using (var stream = File.OpenRead(path))
        {
            try
            {
                file = await JsonSerializer
                    .DeserializeAsync<ExerciseFile>(stream, ExerciseFileFormat.SerializerOptions, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (JsonException ex)
            {
                throw new ExerciseFileException($"'{path}' is not a readable exercise file.", ex);
            }
        }

        if (file is null)
        {
            throw new ExerciseFileException($"'{path}' is empty.");
        }

        if (file.SchemaVersion > ExerciseFileFormat.CurrentSchemaVersion)
        {
            throw new ExerciseFileException(
                $"'{path}' was saved by a newer version of the app (file format {file.SchemaVersion}, " +
                $"this version reads up to {ExerciseFileFormat.CurrentSchemaVersion}). Update the app to open it.");
        }

        return file.Exercise;
    }

    private static void TryDeleteTemporaryFile(string temporaryPath)
    {
        try
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }
        }
        catch (IOException)
        {
            // The save already failed and is being reported; a leftover .saving file is not worth
            // masking that error with a second one.
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
