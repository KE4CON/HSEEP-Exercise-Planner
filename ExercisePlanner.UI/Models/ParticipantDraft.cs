using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Models;

/// <summary>A bindable roster member.</summary>
public sealed partial class ParticipantDraft : ObservableObject
{
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private ParticipantRole _role = ParticipantRole.Player;
    [ObservableProperty] private string? _title;
    [ObservableProperty] private string? _exercisePosition;
    [ObservableProperty] private string? _assignedVenue;
    [ObservableProperty] private string? _email;
    [ObservableProperty] private string? _phone;
    [ObservableProperty] private Guid? _organizationId;

    public Guid Id { get; private init; } = Guid.NewGuid();

    /// <summary>All participant roles, for the role picker.</summary>
    public static IReadOnlyList<ParticipantRole> AllRoles { get; } = Enum.GetValues<ParticipantRole>();

    public static ParticipantDraft FromParticipant(Participant participant) => new()
    {
        Id = participant.Id,
        Name = participant.Name,
        Role = participant.Role,
        Title = participant.Title,
        ExercisePosition = participant.ExercisePosition,
        AssignedVenue = participant.AssignedVenue,
        Email = participant.Email,
        Phone = participant.Phone,
        OrganizationId = participant.OrganizationId
    };

    public Participant ToParticipant() => new()
    {
        Id = Id,
        Name = Name.Trim(),
        Role = Role,
        Title = Trim(Title),
        ExercisePosition = Trim(ExercisePosition),
        AssignedVenue = Trim(AssignedVenue),
        Email = Trim(Email),
        Phone = Trim(Phone),
        OrganizationId = OrganizationId
    };

    private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
