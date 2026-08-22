using ExercisePlanner.Domain;

namespace ExercisePlanner.DocGen;

/// <summary>
/// Reads templates from a folder holding the FEMA library as it ships (see
/// <c>templates/hseep-2020/</c>).
/// </summary>
public sealed class FileSystemTemplateSource : ITemplateSource
{
    private readonly string _rootDirectory;

    public FileSystemTemplateSource(string rootDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rootDirectory);

        if (!Directory.Exists(rootDirectory))
        {
            throw new DirectoryNotFoundException($"The template library folder '{rootDirectory}' does not exist.");
        }

        _rootDirectory = rootDirectory;
    }

    public bool HasTemplate(HseepDocumentType documentType)
        => ResolvePath(documentType) is { } path && File.Exists(path);

    public Stream OpenTemplate(HseepDocumentType documentType)
    {
        var path = ResolvePath(documentType)
            ?? throw new TemplateNotFoundException(
                $"There is no HSEEP template mapped for {documentType}.");

        if (!File.Exists(path))
        {
            throw new TemplateNotFoundException(
                $"The {documentType} template is missing from the library: expected it at '{path}'.");
        }

        return File.OpenRead(path);
    }

    public bool HasTemplate(string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);
        return File.Exists(FullPath(relativePath));
    }

    public Stream OpenTemplate(string relativePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(relativePath);

        var path = FullPath(relativePath);
        if (!File.Exists(path))
        {
            throw new TemplateNotFoundException(
                $"The template is missing from the library: expected it at '{path}'.");
        }

        return File.OpenRead(path);
    }

    private string FullPath(string relativePath)
        => Path.Combine(_rootDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));

    private string? ResolvePath(HseepDocumentType documentType)
    {
        var relative = HseepTemplateLibrary.PathFor(documentType);
        return relative is null ? null : FullPath(relative);
    }
}
