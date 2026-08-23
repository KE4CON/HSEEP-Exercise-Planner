using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.Domain;
using ExercisePlanner.Services;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step 3 — the participating organizations and the roster of people.</summary>
public sealed partial class OrganizationsViewModel : StepViewModel
{
    private readonly PeopleLibraryStore _library;

    [ObservableProperty] private OrganizationDraft? _selectedOrganization;
    [ObservableProperty] private ParticipantDraft? _selectedParticipant;

    public OrganizationsViewModel(ExerciseDraft draft, PeopleLibraryStore library) : base(draft)
    {
        _library = library;
        SelectedOrganization = Draft.Organizations.FirstOrDefault();
        SelectedParticipant = Draft.Participants.FirstOrDefault();
        ReloadLibrary();
    }

    public override string Title => "Organizations & People";

    public override string Description =>
        "List the organizations taking part and the people on the roster. Roles and positions here feed "
        + "the participant lists and the controller/evaluator assignments in the generated documents. "
        + "Save people to your library to reuse them in future exercises.";

    /// <summary>The reusable people library — the address book shared across exercises.</summary>
    public ObservableCollection<LibraryPerson> Library { get; } = [];

    [RelayCommand]
    private void AddOrganization()
    {
        var organization = new OrganizationDraft { Name = "New organization" };
        Draft.Organizations.Add(organization);
        SelectedOrganization = organization;
    }

    [RelayCommand]
    private void RemoveOrganization(OrganizationDraft? organization)
    {
        if (organization is not null)
        {
            Draft.Organizations.Remove(organization);
            SelectedOrganization = Draft.Organizations.FirstOrDefault();
        }
    }

    [RelayCommand]
    private void AddParticipant()
    {
        var participant = new ParticipantDraft { Name = "New person" };
        Draft.Participants.Add(participant);
        SelectedParticipant = participant;
    }

    [RelayCommand]
    private void RemoveParticipant(ParticipantDraft? participant)
    {
        if (participant is not null)
        {
            Draft.Participants.Remove(participant);
            SelectedParticipant = Draft.Participants.FirstOrDefault();
        }
    }

    // ---- People library ----

    /// <summary>Adds a library person to this exercise's roster (copied in, not referenced).</summary>
    [RelayCommand]
    private void AddFromLibrary(LibraryPerson? person)
    {
        if (person is null)
        {
            return;
        }

        var participant = new ParticipantDraft
        {
            Name = person.Name,
            Title = person.Title,
            Email = person.Email,
            Phone = person.Phone,
            OrganizationId = MatchOrganization(person.OrganizationName)
        };

        Draft.Participants.Add(participant);
        SelectedParticipant = participant;
    }

    /// <summary>Saves the selected roster member to the reusable library.</summary>
    [RelayCommand]
    private void SaveToLibrary(ParticipantDraft? participant)
    {
        if (participant is null || string.IsNullOrWhiteSpace(participant.Name))
        {
            return;
        }

        var person = new LibraryPerson
        {
            Name = participant.Name.Trim(),
            Title = participant.Title,
            OrganizationName = OrganizationNameOf(participant.OrganizationId),
            Email = participant.Email,
            Phone = participant.Phone
        };

        var people = _library.Load().ToList();

        // Replace an existing entry for the same person (by name + email) rather than duplicating.
        people.RemoveAll(p =>
            string.Equals(p.Name, person.Name, StringComparison.OrdinalIgnoreCase) &&
            string.Equals(p.Email ?? string.Empty, person.Email ?? string.Empty, StringComparison.OrdinalIgnoreCase));
        people.Add(person);

        _library.Save(people);
        ReloadLibrary();
    }

    [RelayCommand]
    private void RemoveFromLibrary(LibraryPerson? person)
    {
        if (person is null)
        {
            return;
        }

        var people = _library.Load().Where(p => p.Id != person.Id).ToList();
        _library.Save(people);
        ReloadLibrary();
    }

    private void ReloadLibrary()
    {
        Library.Clear();
        foreach (var person in _library.Load())
        {
            Library.Add(person);
        }
    }

    private Guid? MatchOrganization(string? organizationName)
    {
        if (string.IsNullOrWhiteSpace(organizationName))
        {
            return null;
        }

        return Draft.Organizations
            .FirstOrDefault(o => string.Equals(o.Name, organizationName, StringComparison.OrdinalIgnoreCase))?.Id;
    }

    private string? OrganizationNameOf(Guid? organizationId)
        => organizationId is { } id
            ? Draft.Organizations.FirstOrDefault(o => o.Id == id)?.Name
            : null;
}
