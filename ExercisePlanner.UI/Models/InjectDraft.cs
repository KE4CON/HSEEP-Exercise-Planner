using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Models;

/// <summary>A bindable MSEL inject.</summary>
/// <remarks>
/// Scenario time is edited as whole minutes from the start of play (StartEx) — friendlier than a
/// <see cref="TimeSpan"/> in a form, and it round-trips to the domain's offset. The critical-task link
/// is preserved from the loaded inject: the wizard does not yet author capability targets and tasks,
/// so it is kept rather than dropped.
/// </remarks>
public sealed partial class InjectDraft : ObservableObject
{
    [ObservableProperty] private int _scenarioMinutes;
    [ObservableProperty] private string _synopsis = string.Empty;
    [ObservableProperty] private string? _controllerInstructions;
    [ObservableProperty] private Guid? _responsibleControllerId;
    [ObservableProperty] private string? _intendedRecipient;
    [ObservableProperty] private string? _expectedResponse;
    [ObservableProperty] private Guid? _objectiveId;
    [ObservableProperty] private string? _notes;

    public Guid Id { get; private init; } = Guid.NewGuid();

    private Guid? _criticalTaskId;

    public static InjectDraft FromInject(Inject inject) => new()
    {
        Id = inject.Id,
        ScenarioMinutes = (int)Math.Round(inject.ScenarioTime.TotalMinutes),
        Synopsis = inject.Synopsis,
        ControllerInstructions = inject.ControllerInstructions,
        ResponsibleControllerId = inject.ResponsibleControllerId,
        IntendedRecipient = inject.IntendedRecipient,
        ExpectedResponse = inject.ExpectedResponse,
        ObjectiveId = inject.ObjectiveId,
        Notes = inject.Notes,
        _criticalTaskId = inject.CriticalTaskId
    };

    public Inject ToInject() => new()
    {
        Id = Id,
        ScenarioTime = TimeSpan.FromMinutes(Math.Max(0, ScenarioMinutes)),
        Synopsis = string.IsNullOrWhiteSpace(Synopsis) ? "(inject)" : Synopsis.Trim(),
        ControllerInstructions = Trim(ControllerInstructions),
        ResponsibleControllerId = ResponsibleControllerId,
        IntendedRecipient = Trim(IntendedRecipient),
        ExpectedResponse = Trim(ExpectedResponse),
        ObjectiveId = ObjectiveId,
        CriticalTaskId = _criticalTaskId,
        Notes = Trim(Notes)
    };

    private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
