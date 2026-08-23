using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step 1 — the exercise basics: name, type, dates, location, sponsor, handling.</summary>
public sealed class BasicsViewModel(ExerciseDraft draft) : StepViewModel(draft)
{
    public override string Title => "Basics";

    public override string Description =>
        "Name the exercise and set its type, dates, location and handling. You can change any of this later.";
}
