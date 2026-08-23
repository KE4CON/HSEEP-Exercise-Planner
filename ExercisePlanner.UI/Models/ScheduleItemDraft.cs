using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Models;

/// <summary>A bindable agenda line.</summary>
/// <remarks>
/// Times are edited as free text ("8:30 AM", "13:00") and parsed leniently, which is friendlier than a
/// time spinner for a quick agenda. An item either runs a module (then it takes the module's title) or
/// names its own activity.
/// </remarks>
public sealed partial class ScheduleItemDraft : ObservableObject
{
    [ObservableProperty] private string? _startTimeText;
    [ObservableProperty] private string? _endTimeText;
    [ObservableProperty] private string? _activity;
    [ObservableProperty] private Guid? _moduleId;

    public Guid Id { get; private init; } = Guid.NewGuid();

    private DateOnly? _date;

    public static ScheduleItemDraft FromItem(ScheduleItem item) => new()
    {
        Id = item.Id,
        StartTimeText = FormatTime(item.StartTime),
        EndTimeText = FormatTime(item.EndTime),
        Activity = item.Activity,
        ModuleId = item.ModuleId,
        _date = item.Date
    };

    public ScheduleItem ToItem() => new()
    {
        Id = Id,
        Date = _date,
        StartTime = ParseTime(StartTimeText),
        EndTime = ParseTime(EndTimeText),
        Activity = string.IsNullOrWhiteSpace(Activity) ? null : Activity.Trim(),
        ModuleId = ModuleId
    };

    private static string? FormatTime(TimeOnly? time)
        => time is { } t ? t.ToString("h:mm tt", CultureInfo.InvariantCulture) : null;

    private static TimeOnly? ParseTime(string? text)
        => TimeOnly.TryParse(text, CultureInfo.InvariantCulture, out var time) ? time : null;
}
