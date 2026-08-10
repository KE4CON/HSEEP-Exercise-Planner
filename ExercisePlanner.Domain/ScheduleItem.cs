namespace ExercisePlanner.Domain;

/// <summary>
/// One line of the exercise agenda — registration, a briefing, a module, a break, the hotwash.
/// </summary>
/// <remarks>
/// The agenda appears in the SitMan's schedule appendix and, later, in the ExPlan and C/E Handbook.
/// An item that runs a module references it by <see cref="ModuleId"/> rather than repeating its
/// title, so renaming a module renames it everywhere.
/// </remarks>
public sealed record ScheduleItem
{
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Which day, for a multi-day exercise. Falls back to the exercise start date.</summary>
    public DateOnly? Date { get; init; }

    public TimeOnly? StartTime { get; init; }

    public TimeOnly? EndTime { get; init; }

    /// <summary>
    /// What happens — "Registration", "Player Brief", "Hotwash". Left empty for an item that simply
    /// runs a module, since the module supplies the title.
    /// </summary>
    public string? Activity { get; init; }

    /// <summary>References a <see cref="ScenarioModule"/> when this slot runs one.</summary>
    public Guid? ModuleId { get; init; }
}
