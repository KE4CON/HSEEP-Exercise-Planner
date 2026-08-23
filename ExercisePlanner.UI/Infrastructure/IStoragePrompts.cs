namespace ExercisePlanner.UI.Infrastructure;

/// <summary>
/// The file and folder prompts the app needs, abstracted so the view models can stay free of Avalonia
/// storage types (and be reasoned about without a window).
/// </summary>
public interface IStoragePrompts
{
    /// <summary>Asks for an exercise file to open; returns its path, or <c>null</c> if cancelled.</summary>
    Task<string?> OpenExercisePathAsync();

    /// <summary>Asks where to save an exercise; returns the chosen path, or <c>null</c> if cancelled.</summary>
    Task<string?> SaveExercisePathAsync(string suggestedFileName);

    /// <summary>Asks for a folder to write generated documents into; <c>null</c> if cancelled.</summary>
    Task<string?> PickFolderAsync();
}
