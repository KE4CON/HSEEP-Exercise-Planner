using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step — the Master Scenario Events List: the timed injects that drive play.</summary>
public sealed partial class InjectsViewModel : StepViewModel
{
    [ObservableProperty] private InjectDraft? _selectedInject;

    public InjectsViewModel(ExerciseDraft draft) : base(draft)
        => SelectedInject = Draft.Injects.FirstOrDefault();

    public override string Title => "MSEL (injects)";

    public override string Description =>
        "The scripted events delivered during play, in scenario-time order. Each inject can name the "
        + "controller who delivers it and the objective it exercises.";

    [RelayCommand]
    private void AddInject()
    {
        var next = Draft.Injects.Count == 0 ? 0 : Draft.Injects.Max(i => i.ScenarioMinutes) + 5;
        var inject = new InjectDraft { ScenarioMinutes = next, Synopsis = "New inject" };
        Draft.Injects.Add(inject);
        SelectedInject = inject;
    }

    [RelayCommand]
    private void RemoveInject(InjectDraft? inject)
    {
        if (inject is not null)
        {
            Draft.Injects.Remove(inject);
            SelectedInject = Draft.Injects.FirstOrDefault();
        }
    }
}
