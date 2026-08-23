using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step 3 — the participating organizations and the roster of people.</summary>
public sealed partial class OrganizationsViewModel : StepViewModel
{
    [ObservableProperty] private OrganizationDraft? _selectedOrganization;
    [ObservableProperty] private ParticipantDraft? _selectedParticipant;

    public OrganizationsViewModel(ExerciseDraft draft) : base(draft)
    {
        SelectedOrganization = Draft.Organizations.FirstOrDefault();
        SelectedParticipant = Draft.Participants.FirstOrDefault();
    }

    public override string Title => "Organizations & People";

    public override string Description =>
        "List the organizations taking part and the people on the roster. Roles and positions here feed "
        + "the participant lists and the controller/evaluator assignments in the generated documents.";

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
}
