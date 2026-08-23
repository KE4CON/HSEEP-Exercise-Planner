using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.Services;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>
/// Step — the after-action findings and the Improvement Plan corrective actions tracked to closure.
/// </summary>
public sealed partial class FindingsViewModel : StepViewModel
{
    private readonly ImprovementService _improvement = new();

    [ObservableProperty] private FindingDraft? _selectedFinding;
    [ObservableProperty] private CorrectiveActionDraft? _selectedAction;
    [ObservableProperty] private string _trackerSummary = string.Empty;

    public FindingsViewModel(ExerciseDraft draft, CoreCapabilityCatalog catalog) : base(draft)
    {
        Capabilities = [.. catalog.Capabilities.Select(c => new CapabilityRef(
            c.Id, c.PlainLanguageName == c.Name ? c.Name : $"{c.PlainLanguageName} — {c.Name}"))];

        SelectedFinding = Draft.Findings.FirstOrDefault();
        SelectedAction = Draft.CorrectiveActions.FirstOrDefault();
        UpdateTrackerSummary();
    }

    public override string Title => "Findings & Improvement Plan";

    public override string Description =>
        "After the exercise: capture what worked and what to improve, then turn each area for "
        + "improvement into a corrective action with an owner and a due date. These are tracked to "
        + "closure across exercises.";

    /// <summary>The capability picker choices (plain-language and formal).</summary>
    public IReadOnlyList<CapabilityRef> Capabilities { get; }

    [RelayCommand]
    private void AddFinding()
    {
        var finding = new FindingDraft { Description = "New finding" };
        Draft.Findings.Add(finding);
        SelectedFinding = finding;
    }

    [RelayCommand]
    private void RemoveFinding(FindingDraft? finding)
    {
        if (finding is not null)
        {
            Draft.Findings.Remove(finding);
            SelectedFinding = Draft.Findings.FirstOrDefault();
        }
    }

    [RelayCommand]
    private void AddCorrectiveAction()
    {
        var action = new CorrectiveActionDraft
        {
            Description = "New corrective action",
            FindingId = SelectedFinding?.Id ?? Draft.Findings.FirstOrDefault()?.Id ?? Guid.Empty
        };
        Draft.CorrectiveActions.Add(action);
        SelectedAction = action;
        UpdateTrackerSummary();
    }

    [RelayCommand]
    private void RemoveCorrectiveAction(CorrectiveActionDraft? action)
    {
        if (action is not null)
        {
            Draft.CorrectiveActions.Remove(action);
            SelectedAction = Draft.CorrectiveActions.FirstOrDefault();
            UpdateTrackerSummary();
        }
    }

    [RelayCommand]
    private void RefreshTracker() => UpdateTrackerSummary();

    private void UpdateTrackerSummary()
    {
        if (Draft.CorrectiveActions.Count == 0)
        {
            TrackerSummary = "No corrective actions yet.";
            return;
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        var summary = _improvement.Summarize(Draft.CorrectiveActions.Select(a => a.ToAction()), today);

        TrackerSummary =
            $"{summary.Total} action(s): {summary.Open} open, {summary.Completed} completed, "
            + $"{summary.Cancelled} cancelled — {summary.Overdue} overdue.";
    }
}
