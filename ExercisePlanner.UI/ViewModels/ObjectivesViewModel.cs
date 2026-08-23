using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.Services;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step 2 — the SMART objectives and the core capabilities each one exercises.</summary>
public sealed partial class ObjectivesViewModel : StepViewModel
{
    private readonly CoreCapabilityCatalog _catalog;
    private readonly CapabilitySuggester _suggester;

    [ObservableProperty] private ObjectiveDraft? _selectedObjective;

    public ObjectivesViewModel(ExerciseDraft draft, CoreCapabilityCatalog catalog) : base(draft)
    {
        _catalog = catalog;
        _suggester = new CapabilitySuggester(catalog);
        SelectedObjective = Draft.Objectives.FirstOrDefault();
        UpdateSuggestions();
    }

    public override string Title => "Objectives";

    public override string Description =>
        "Write each objective as one SMART sentence, then tick the core capabilities it exercises. "
        + "Don't hunt the list — write the objective and use the suggestions.";

    /// <summary>Capabilities suggested from the selected objective's wording (F18).</summary>
    public ObservableCollection<CapabilityRef> Suggestions { get; } = [];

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

    /// <summary>Recomputes suggestions from the selected objective's current statement.</summary>
    [RelayCommand]
    private void SuggestCapabilities() => UpdateSuggestions();

    /// <summary>Ticks a suggested capability on the selected objective.</summary>
    [RelayCommand]
    private void ApplySuggestion(CapabilityRef? suggestion)
    {
        if (suggestion is null || SelectedObjective is null)
        {
            return;
        }

        var choice = SelectedObjective.Capabilities.FirstOrDefault(c => c.Id == suggestion.Id);
        if (choice is not null)
        {
            choice.Selected = true;
        }

        Suggestions.Remove(suggestion);
    }

    partial void OnSelectedObjectiveChanged(ObjectiveDraft? value) => UpdateSuggestions();

    private void UpdateSuggestions()
    {
        Suggestions.Clear();
        if (SelectedObjective is null)
        {
            return;
        }

        foreach (var capability in _suggester.Suggest(SelectedObjective.Statement))
        {
            // Only suggest what isn't already ticked.
            var alreadySelected = SelectedObjective.Capabilities
                .Any(c => c.Id == capability.Id && c.Selected);

            if (!alreadySelected)
            {
                Suggestions.Add(new CapabilityRef(capability.Id, capability.PlainLanguageName));
            }
        }
    }
}
