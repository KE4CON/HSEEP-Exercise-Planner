using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Base for a wizard step. Each step edits the shared <see cref="ExerciseDraft"/>.</summary>
public abstract class StepViewModel(ExerciseDraft draft) : ViewModelBase
{
    /// <summary>The exercise being authored — shared across every step.</summary>
    public ExerciseDraft Draft { get; } = draft;

    /// <summary>Short step name for the navigation list.</summary>
    public abstract string Title { get; }

    /// <summary>One-line description of what the step is for.</summary>
    public abstract string Description { get; }
}
