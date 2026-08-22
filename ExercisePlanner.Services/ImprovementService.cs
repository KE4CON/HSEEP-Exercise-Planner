using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>A corrective action seen together with the exercise it came from.</summary>
/// <remarks>
/// Corrective actions outlive the exercise that produced them (they are tracked to closure across
/// exercises), so a cross-exercise view has to carry where each one came from.
/// </remarks>
public sealed record TrackedCorrectiveAction(
    Guid ExerciseId,
    string ExerciseName,
    Finding? Finding,
    CorrectiveAction Action);

/// <summary>A count of corrective actions by state, for a dashboard or a status line.</summary>
public sealed record ImprovementSummary(
    int Total,
    int NotStarted,
    int InProgress,
    int Completed,
    int Cancelled,
    int Open,
    int Overdue);

/// <summary>
/// Tracks Improvement Plan corrective actions through their lifecycle and reports on them — including
/// across exercises, since an action outlives the exercise that raised it.
/// </summary>
/// <remarks>
/// Corrective actions are immutable domain records, so the lifecycle operations return a new action
/// (and <see cref="Apply"/> returns a new exercise with it swapped in) rather than mutating in place.
/// Only sensible transitions are allowed; an impossible one throws rather than silently corrupting the
/// tracker. "Overdue" is always evaluated against a caller-supplied date, never the wall clock, so the
/// logic stays testable and deterministic.
/// </remarks>
public sealed class ImprovementService
{
    private static readonly IReadOnlyDictionary<CorrectiveActionStatus, HashSet<CorrectiveActionStatus>> Allowed =
        new Dictionary<CorrectiveActionStatus, HashSet<CorrectiveActionStatus>>
        {
            [CorrectiveActionStatus.NotStarted] =
                [CorrectiveActionStatus.InProgress, CorrectiveActionStatus.Completed, CorrectiveActionStatus.Cancelled],
            [CorrectiveActionStatus.InProgress] =
                [CorrectiveActionStatus.NotStarted, CorrectiveActionStatus.Completed, CorrectiveActionStatus.Cancelled],
            [CorrectiveActionStatus.Completed] =
                [CorrectiveActionStatus.NotStarted, CorrectiveActionStatus.InProgress],
            [CorrectiveActionStatus.Cancelled] =
                [CorrectiveActionStatus.NotStarted, CorrectiveActionStatus.InProgress]
        };

    // ---- Lifecycle ----

    /// <summary>Moves an action to <see cref="CorrectiveActionStatus.InProgress"/>.</summary>
    public CorrectiveAction Start(CorrectiveAction action)
        => Transition(action, CorrectiveActionStatus.InProgress, completedOn: null);

    /// <summary>
    /// Completes an action, recording when. A completed action always has a completion date, so the
    /// AAR/IP and the tracker never show "done" with no date (see the D9 validation warning).
    /// </summary>
    public CorrectiveAction Complete(CorrectiveAction action, DateOnly completedOn)
        => Transition(action, CorrectiveActionStatus.Completed, completedOn);

    /// <summary>Cancels an action — closed without being completed.</summary>
    public CorrectiveAction Cancel(CorrectiveAction action)
        => Transition(action, CorrectiveActionStatus.Cancelled, completedOn: null);

    /// <summary>Reopens a completed or cancelled action back to <see cref="CorrectiveActionStatus.NotStarted"/>.</summary>
    public CorrectiveAction Reopen(CorrectiveAction action)
        => Transition(action, CorrectiveActionStatus.NotStarted, completedOn: null);

    /// <summary>
    /// Applies a status change, enforcing the allowed transitions and keeping the completion date
    /// consistent with the status.
    /// </summary>
    public CorrectiveAction Transition(CorrectiveAction action, CorrectiveActionStatus to, DateOnly? completedOn)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (action.Status == to)
        {
            // A no-op status change still reconciles the completion date for Completed.
            return to == CorrectiveActionStatus.Completed
                ? action with { CompletedOn = completedOn ?? action.CompletedOn }
                : action;
        }

        if (!Allowed.TryGetValue(action.Status, out var targets) || !targets.Contains(to))
        {
            throw new InvalidOperationException(
                $"A corrective action cannot move from {action.Status} to {to}.");
        }

        return action with
        {
            Status = to,
            // Only a completed action carries a completion date; every other state clears it.
            CompletedOn = to == CorrectiveActionStatus.Completed ? completedOn : null
        };
    }

    /// <summary>
    /// Returns a copy of <paramref name="exercise"/> with the corrective action identified by
    /// <paramref name="actionId"/> replaced by the result of <paramref name="change"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">No corrective action has that id.</exception>
    public Exercise Apply(Exercise exercise, Guid actionId, Func<CorrectiveAction, CorrectiveAction> change)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(change);

        var index = -1;
        for (var i = 0; i < exercise.CorrectiveActions.Count; i++)
        {
            if (exercise.CorrectiveActions[i].Id == actionId)
            {
                index = i;
                break;
            }
        }

        if (index < 0)
        {
            throw new InvalidOperationException($"No corrective action with id {actionId} exists on this exercise.");
        }

        var updated = new EquatableList<CorrectiveAction>(exercise.CorrectiveActions)
        {
            [index] = change(exercise.CorrectiveActions[index])
        };

        return exercise with { CorrectiveActions = updated };
    }

    // ---- Classification ----

    /// <summary>True when the action is still to be done — not started or in progress.</summary>
    public bool IsOpen(CorrectiveAction action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return action.Status is CorrectiveActionStatus.NotStarted or CorrectiveActionStatus.InProgress;
    }

    /// <summary>True when the action is open and its due date is on or before <paramref name="asOf"/>.</summary>
    public bool IsOverdue(CorrectiveAction action, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(action);
        return IsOpen(action) && action.DueDate is { } due && due <= asOf;
    }

    // ---- Reporting (over one exercise or many, via a flattened collection) ----

    /// <summary>The open actions, in due-date order (undated last).</summary>
    public IReadOnlyList<CorrectiveAction> Open(IEnumerable<CorrectiveAction> actions)
    {
        ArgumentNullException.ThrowIfNull(actions);
        return [.. actions.Where(IsOpen).OrderBy(a => a.DueDate ?? DateOnly.MaxValue)];
    }

    /// <summary>The overdue actions as of <paramref name="asOf"/>, most overdue first.</summary>
    public IReadOnlyList<CorrectiveAction> Overdue(IEnumerable<CorrectiveAction> actions, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(actions);
        return [.. actions.Where(a => IsOverdue(a, asOf)).OrderBy(a => a.DueDate ?? DateOnly.MaxValue)];
    }

    /// <summary>Open actions due on or before <paramref name="through"/> (from <paramref name="asOf"/>).</summary>
    public IReadOnlyList<CorrectiveAction> DueThrough(
        IEnumerable<CorrectiveAction> actions,
        DateOnly through)
    {
        ArgumentNullException.ThrowIfNull(actions);
        return [.. actions.Where(a => IsOpen(a) && a.DueDate is { } due && due <= through)
            .OrderBy(a => a.DueDate ?? DateOnly.MaxValue)];
    }

    /// <summary>A count of the actions by state.</summary>
    public ImprovementSummary Summarize(IEnumerable<CorrectiveAction> actions, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(actions);

        var list = actions.ToList();

        return new ImprovementSummary(
            Total: list.Count,
            NotStarted: list.Count(a => a.Status == CorrectiveActionStatus.NotStarted),
            InProgress: list.Count(a => a.Status == CorrectiveActionStatus.InProgress),
            Completed: list.Count(a => a.Status == CorrectiveActionStatus.Completed),
            Cancelled: list.Count(a => a.Status == CorrectiveActionStatus.Cancelled),
            Open: list.Count(IsOpen),
            Overdue: list.Count(a => IsOverdue(a, asOf)));
    }

    // ---- Cross-exercise tracking ----

    /// <summary>
    /// Flattens the corrective actions of many exercises into one register, each tagged with its
    /// source exercise and the finding it answers — the persist-across-exercises view.
    /// </summary>
    public IReadOnlyList<TrackedCorrectiveAction> Track(IEnumerable<Exercise> exercises)
    {
        ArgumentNullException.ThrowIfNull(exercises);

        var tracked = new List<TrackedCorrectiveAction>();

        foreach (var exercise in exercises)
        {
            var findingsById = exercise.Findings.ToDictionary(f => f.Id);

            foreach (var action in exercise.CorrectiveActions)
            {
                findingsById.TryGetValue(action.FindingId, out var finding);
                tracked.Add(new TrackedCorrectiveAction(exercise.Id, exercise.Name, finding, action));
            }
        }

        return tracked;
    }
}
