namespace ExercisePlanner.UI.Infrastructure;

/// <summary>A do-nothing prompts implementation, used by the design-time view model.</summary>
public sealed class NullStoragePrompts : IStoragePrompts
{
    public Task<string?> OpenExercisePathAsync() => Task.FromResult<string?>(null);

    public Task<string?> SaveExercisePathAsync(string suggestedFileName) => Task.FromResult<string?>(null);

    public Task<string?> PickFolderAsync() => Task.FromResult<string?>(null);
}
