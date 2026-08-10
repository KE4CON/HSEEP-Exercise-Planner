using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Supplies the official HSEEP template for a document type.
/// </summary>
/// <remarks>
/// All template access goes through this interface so generation can be tested against fixtures
/// without touching the real template library.
/// </remarks>
public interface ITemplateSource
{
    /// <summary>
    /// Opens a readable stream over the template for <paramref name="documentType"/>. The caller
    /// owns the stream.
    /// </summary>
    /// <exception cref="TemplateNotFoundException">No template is available for that type.</exception>
    Stream OpenTemplate(HseepDocumentType documentType);

    /// <summary>True when a template for <paramref name="documentType"/> is available.</summary>
    bool HasTemplate(HseepDocumentType documentType);
}

/// <summary>Thrown when a required template is missing from the library.</summary>
public sealed class TemplateNotFoundException : Exception
{
    public TemplateNotFoundException(string message) : base(message)
    {
    }

    public TemplateNotFoundException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
