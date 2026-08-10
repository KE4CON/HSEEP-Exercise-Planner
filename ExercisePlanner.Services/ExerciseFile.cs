using System.Text.Json;
using System.Text.Json.Serialization;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>
/// The on-disk envelope for a saved exercise: a schema version plus the exercise itself. The
/// version is what lets a future release open a file written by this one.
/// </summary>
public sealed record ExerciseFile
{
    public int SchemaVersion { get; init; } = ExerciseFileFormat.CurrentSchemaVersion;

    public required Exercise Exercise { get; init; }
}

/// <summary>Constants and serializer settings for the exercise file format.</summary>
public static class ExerciseFileFormat
{
    /// <summary>The schema version this build writes.</summary>
    public const int CurrentSchemaVersion = 1;

    /// <summary>The file extension for a saved exercise.</summary>
    public const string FileExtension = ".hseep";

    /// <summary>File-picker description to pair with <see cref="FileExtension"/>.</summary>
    public const string FileTypeDescription = "Exercise file";

    /// <summary>
    /// Serializer settings for exercise files.
    /// </summary>
    /// <remarks>
    /// Two choices here are deliberate and should not be changed casually, because both affect
    /// whether files written today still open tomorrow:
    /// <list type="bullet">
    ///   <item>Enums are written as names, not numbers — reordering an enum must never silently
    ///   change the meaning of a saved file.</item>
    ///   <item>Output is indented — an exercise is a file the planner owns, so it should be
    ///   readable and diffable in any text editor.</item>
    /// </list>
    /// </remarks>
    public static JsonSerializerOptions SerializerOptions { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };
}

/// <summary>Thrown when an exercise file cannot be read as one.</summary>
public sealed class ExerciseFileException : Exception
{
    public ExerciseFileException(string message) : base(message)
    {
    }

    public ExerciseFileException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
