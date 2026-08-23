using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step — the discussion modules for a discussion-based exercise (drives the SitMan).</summary>
public sealed partial class ModulesViewModel : StepViewModel
{
    [ObservableProperty] private ModuleDraft? _selectedModule;

    public ModulesViewModel(ExerciseDraft draft) : base(draft)
        => SelectedModule = Draft.Modules.FirstOrDefault();

    public override string Title => "Scenario modules";

    public override string Description =>
        "For a tabletop or workshop, break play into modules. Each module raises key issues and asks "
        + "discussion questions — these become the SitMan's module sections. (Operations-based exercises "
        + "use the MSEL instead of modules.)";

    [RelayCommand]
    private void AddModule()
    {
        var module = ModuleDraft.Create();
        Draft.Modules.Add(module);
        SelectedModule = module;
    }

    [RelayCommand]
    private void RemoveModule(ModuleDraft? module)
    {
        if (module is not null)
        {
            Draft.Modules.Remove(module);
            SelectedModule = Draft.Modules.FirstOrDefault();
        }
    }
}
