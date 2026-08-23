using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace ExercisePlanner.UI.Infrastructure;

/// <summary>
/// The Avalonia implementation of <see cref="IStoragePrompts"/>, driving the platform file/folder
/// pickers from the top-level window.
/// </summary>
public sealed class AvaloniaStoragePrompts(TopLevel topLevel) : IStoragePrompts
{
    private static readonly FilePickerFileType ExerciseFileType = new("HSEEP exercise")
    {
        Patterns = ["*.hseep"]
    };

    private readonly TopLevel _topLevel = topLevel;

    public async Task<string?> OpenExercisePathAsync()
    {
        var files = await _topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open exercise",
            AllowMultiple = false,
            FileTypeFilter = [ExerciseFileType]
        });

        return files.Count > 0 ? files[0].TryGetLocalPath() : null;
    }

    public async Task<string?> SaveExercisePathAsync(string suggestedFileName)
    {
        var file = await _topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Save exercise",
            SuggestedFileName = suggestedFileName,
            DefaultExtension = "hseep",
            FileTypeChoices = [ExerciseFileType]
        });

        return file?.TryGetLocalPath();
    }

    public async Task<string?> PickFolderAsync()
    {
        var folders = await _topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Choose a folder for the generated documents",
            AllowMultiple = false
        });

        return folders.Count > 0 ? folders[0].TryGetLocalPath() : null;
    }
}
