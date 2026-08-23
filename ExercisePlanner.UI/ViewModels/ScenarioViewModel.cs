using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step 4 — the scenario: the participant-facing background and the control-staff ground truth.</summary>
public sealed class ScenarioViewModel(ExerciseDraft draft) : StepViewModel(draft)
{
    public override string Title => "Scenario";

    public override string Description =>
        "The background is safe for participant-facing documents (SitMan, ExPlan). The detailed ground "
        + "truth is for control and evaluation staff only (C/E Handbook, AAR) and never appears in a "
        + "player document.";
}
