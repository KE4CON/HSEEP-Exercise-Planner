using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;
using ExercisePlanner.Services;

namespace ExercisePlanner.UI.Models;

/// <summary>A bindable objective: its SMART statement and which core capabilities it exercises.</summary>
public sealed partial class ObjectiveDraft : ObservableObject
{
    [ObservableProperty] private string _statement = string.Empty;
    [ObservableProperty] private string? _notes;

    public Guid Id { get; private init; } = Guid.NewGuid();

    /// <summary>The 32 core capabilities as selectable choices for this objective.</summary>
    public ObservableCollection<CapabilityChoice> Capabilities { get; } = [];

    /// <summary>A one-line summary of the selected capabilities, for compact display.</summary>
    public string SelectedCapabilitiesSummary
    {
        get
        {
            var names = Capabilities.Where(c => c.Selected).Select(c => c.Name).ToList();
            return names.Count == 0 ? "No capability selected yet" : string.Join(", ", names);
        }
    }

    public static ObjectiveDraft Create(CoreCapabilityCatalog catalog)
    {
        var draft = new ObjectiveDraft();
        draft.PopulateCapabilities(catalog, []);
        return draft;
    }

    public static ObjectiveDraft FromObjective(ExerciseObjective objective, CoreCapabilityCatalog catalog)
    {
        var draft = new ObjectiveDraft
        {
            Id = objective.Id,
            Statement = objective.Statement,
            Notes = objective.Notes
        };
        draft.PopulateCapabilities(catalog, objective.CoreCapabilityIds);
        return draft;
    }

    public ExerciseObjective ToObjective() => new()
    {
        Id = Id,
        Statement = Statement.Trim(),
        Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim(),
        CoreCapabilityIds = [.. Capabilities.Where(c => c.Selected).Select(c => c.Id)]
    };

    private void PopulateCapabilities(CoreCapabilityCatalog catalog, IReadOnlyCollection<string> selectedIds)
    {
        foreach (var capability in catalog.Capabilities)
        {
            var choice = new CapabilityChoice(capability.Id, capability.Name, capability.PlainLanguageName)
            {
                Selected = selectedIds.Contains(capability.Id)
            };
            choice.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(CapabilityChoice.Selected))
                {
                    OnPropertyChanged(nameof(SelectedCapabilitiesSummary));
                }
            };
            Capabilities.Add(choice);
        }
    }
}

/// <summary>A selectable core capability (one of the 32), with its formal and plain-language names.</summary>
public sealed partial class CapabilityChoice(string id, string name, string plainLanguageName) : ObservableObject
{
    [ObservableProperty] private bool _selected;

    public string Id { get; } = id;

    public string Name { get; } = name;

    public string PlainLanguageName { get; } = plainLanguageName;

    /// <summary>"Plain name — Formal Name", so a newcomer never has to decode doctrine (F18).</summary>
    public string Display => PlainLanguageName == Name ? Name : $"{PlainLanguageName} — {Name}";
}
