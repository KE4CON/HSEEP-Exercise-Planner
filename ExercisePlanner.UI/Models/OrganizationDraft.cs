using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Models;

/// <summary>A bindable participating organization.</summary>
public sealed partial class OrganizationDraft : ObservableObject
{
    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private string? _acronym;
    [ObservableProperty] private OrganizationLevel _level = OrganizationLevel.Unspecified;
    [ObservableProperty] private string? _jurisdiction;

    public Guid Id { get; private init; } = Guid.NewGuid();

    /// <summary>All organization levels, for the level picker.</summary>
    public static IReadOnlyList<OrganizationLevel> AllLevels { get; } = Enum.GetValues<OrganizationLevel>();

    public static OrganizationDraft FromOrganization(ParticipatingOrganization organization) => new()
    {
        Id = organization.Id,
        Name = organization.Name,
        Acronym = organization.Acronym,
        Level = organization.Level,
        Jurisdiction = organization.Jurisdiction
    };

    public ParticipatingOrganization ToOrganization() => new()
    {
        Id = Id,
        Name = Name.Trim(),
        Acronym = string.IsNullOrWhiteSpace(Acronym) ? null : Acronym.Trim(),
        Level = Level,
        Jurisdiction = string.IsNullOrWhiteSpace(Jurisdiction) ? null : Jurisdiction.Trim()
    };
}
