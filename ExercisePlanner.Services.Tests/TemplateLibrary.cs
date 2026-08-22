namespace ExercisePlanner.Services.Tests;

/// <summary>Locates the committed FEMA template library for the document-service tests.</summary>
internal static class TemplateLibrary
{
    /// <summary>
    /// The committed template library, found by walking up from the test binaries to the folder that
    /// holds the solution — the same approach the DocGen tests use, so the 10 MB library is not copied
    /// into every test output folder.
    /// </summary>
    public static string Directory { get; } = FindLibraryDirectory();

    private static string FindLibraryDirectory()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            if (directory.GetFiles("ExercisePlanner.slnx").Length > 0)
            {
                return Path.Combine(directory.FullName, "templates", "hseep-2020");
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Could not find the solution root above '{AppContext.BaseDirectory}', so the FEMA template "
            + "library could not be located.");
    }
}
