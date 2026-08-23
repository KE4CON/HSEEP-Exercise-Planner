namespace ExercisePlanner.UI.Infrastructure;

/// <summary>
/// Finds the committed FEMA template library on disk.
/// </summary>
/// <remarks>
/// In development the app runs from <c>bin/Debug</c>, so it walks up to the solution folder and uses
/// <c>templates/hseep-2020</c>. A packaged build should copy that folder next to the executable; this
/// looks there first. Returns <c>null</c> if the library cannot be found, so the caller can disable
/// generation with a clear message rather than crashing.
/// </remarks>
public static class TemplateLibraryLocator
{
    public static string? Locate()
    {
        var beside = Path.Combine(AppContext.BaseDirectory, "templates", "hseep-2020");
        if (Directory.Exists(beside))
        {
            return beside;
        }

        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null)
        {
            if (directory.GetFiles("ExercisePlanner.slnx").Length > 0)
            {
                var inSolution = Path.Combine(directory.FullName, "templates", "hseep-2020");
                return Directory.Exists(inSolution) ? inSolution : null;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
