using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.Services;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step 2 — the SMART objectives and the core capabilities each one exercises.</summary>
public sealed partial class ObjectivesViewModel : StepViewModel
{
    private readonly CoreCapabilityCatalog _catalog;

    [ObservableProperty] private ObjectiveDraft? _selectedObjective;

    public ObjectivesViewModel(ExerciseDraft draft, CoreCapabilityCatalog catalog) : base(draft)
    {
        _catalog = catalog;
        SelectedObjective = Draft.Objectives.FirstOrDefault();
    }

    public override string Title => "Objectives";

    public override string Description =>
        "Write each objective as one SMART sentence, then tick the core capabilities it exercises. "
        + "The app suggests nothing you must hunt for — pick from the list in plain language.";

    [RelayCommand]
    private void AddObjective()
    {
        var objective = ObjectiveDraft.Create(_catalog);
        Draft.Objectives.Add(objective);
        SelectedObjective = objective;
    }

    [RelayCommand]
    private void RemoveObjective(ObjectiveDraft? objective)
    {
        if (objective is not null)
        {
            Draft.Objectives.Remove(objective);
            SelectedObjective = Draft.Objectives.FirstOrDefault();
        }
    }
}
