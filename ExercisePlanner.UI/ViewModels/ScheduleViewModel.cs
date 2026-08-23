using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step — the exercise agenda, which fills the schedule appendix of several documents.</summary>
public sealed partial class ScheduleViewModel : StepViewModel
{
    [ObservableProperty] private ScheduleItemDraft? _selectedItem;

    public ScheduleViewModel(ExerciseDraft draft) : base(draft)
        => SelectedItem = Draft.Schedule.FirstOrDefault();

    public override string Title => "Schedule";

    public override string Description =>
        "The running order for the day — registration, briefings, modules, breaks, the hotwash. An item "
        + "can run a module (it takes the module's title) or name its own activity.";

    [RelayCommand]
    private void AddItem()
    {
        var item = new ScheduleItemDraft { Activity = "New agenda item" };
        Draft.Schedule.Add(item);
        SelectedItem = item;
    }

    [RelayCommand]
    private void RemoveItem(ScheduleItemDraft? item)
    {
        if (item is not null)
        {
            Draft.Schedule.Remove(item);
            SelectedItem = Draft.Schedule.FirstOrDefault();
        }
    }
}
