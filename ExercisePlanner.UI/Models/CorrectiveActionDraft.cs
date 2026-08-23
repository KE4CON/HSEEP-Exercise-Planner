using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Models;

/// <summary>A bindable Improvement Plan corrective action.</summary>
public sealed partial class CorrectiveActionDraft : ObservableObject
{
    [ObservableProperty] private Guid _findingId;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private Guid? _responsibleOrganizationId;
    [ObservableProperty] private string? _pointOfContact;
    [ObservableProperty] private DateTimeOffset? _dueDate;
    [ObservableProperty] private CorrectiveActionStatus _status = CorrectiveActionStatus.NotStarted;
    [ObservableProperty] private DateTimeOffset? _completedOn;
    [ObservableProperty] private string? _notes;

    public Guid Id { get; private init; } = Guid.NewGuid();

    public static IReadOnlyList<CorrectiveActionStatus> AllStatuses { get; } =
        Enum.GetValues<CorrectiveActionStatus>();

    public static CorrectiveActionDraft FromAction(CorrectiveAction action) => new()
    {
        Id = action.Id,
        FindingId = action.FindingId,
        Description = action.Description,
        ResponsibleOrganizationId = action.ResponsibleOrganizationId,
        PointOfContact = action.PointOfContact,
        DueDate = ToOffset(action.DueDate),
        Status = action.Status,
        CompletedOn = ToOffset(action.CompletedOn),
        Notes = action.Notes
    };

    public CorrectiveAction ToAction() => new()
    {
        Id = Id,
        FindingId = FindingId,
        Description = string.IsNullOrWhiteSpace(Description) ? "(corrective action)" : Description.Trim(),
        ResponsibleOrganizationId = ResponsibleOrganizationId,
        PointOfContact = Trim(PointOfContact),
        DueDate = ToDateOnly(DueDate),
        Status = Status,
        CompletedOn = ToDateOnly(CompletedOn),
        Notes = Trim(Notes)
    };

    private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static DateOnly? ToDateOnly(DateTimeOffset? value)
        => value is { } v ? DateOnly.FromDateTime(v.Date) : null;

    private static DateTimeOffset? ToOffset(DateOnly? value)
        => value is { } v ? new DateTimeOffset(v.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) : null;
}
