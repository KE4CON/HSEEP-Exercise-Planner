using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>Produces one HSEEP document from an exercise by filling the official template.</summary>
public interface IDocumentGenerator
{
    /// <summary>Which HSEEP document this generator produces.</summary>
    HseepDocumentType DocumentType { get; }

    /// <summary>
    /// Generates the document and writes it to <paramref name="output"/>.
    /// </summary>
    Task GenerateAsync(Exercise exercise, Stream output, CancellationToken cancellationToken = default);
}

/// <summary>
/// Resolves a core capability id to its official name.
/// </summary>
/// <remarks>
/// The seeded capability catalog lives in the services layer, which sits <em>above</em> DocGen — so
/// DocGen states what it needs as an interface and lets the caller supply it, rather than reaching
/// upwards for the catalog and inverting the layering.
/// </remarks>
public interface ICapabilityNameLookup
{
    /// <summary>The official name for a capability id, or <c>null</c> if the id is unknown.</summary>
    string? NameFor(string coreCapabilityId);
}
