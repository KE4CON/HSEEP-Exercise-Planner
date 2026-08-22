using ExercisePlanner.Domain;

namespace ExercisePlanner.Services.Tests;

/// <summary>
/// The Improvement Plan corrective-action tracker: lifecycle transitions and reporting, including the
/// persist-across-exercises register.
/// </summary>
public class ImprovementServiceTests
{
    private static readonly ImprovementService Service = new();
    private static readonly DateOnly Today = new(2026, 10, 1);

    private static CorrectiveAction Action(
        CorrectiveActionStatus status = CorrectiveActionStatus.NotStarted,
        DateOnly? dueDate = null,
        DateOnly? completedOn = null)
        => new()
        {
            FindingId = Guid.NewGuid(),
            Description = "Test corrective action.",
            Status = status,
            DueDate = dueDate,
            CompletedOn = completedOn
        };

    // ---- Lifecycle ----

    [Fact]
    public void Starting_moves_a_not_started_action_to_in_progress()
    {
        var started = Service.Start(Action());
        Assert.Equal(CorrectiveActionStatus.InProgress, started.Status);
    }

    [Fact]
    public void Completing_sets_the_status_and_the_completion_date()
    {
        var completed = Service.Complete(Action(CorrectiveActionStatus.InProgress), Today);

        Assert.Equal(CorrectiveActionStatus.Completed, completed.Status);
        Assert.Equal(Today, completed.CompletedOn);
    }

    [Fact]
    public void Reopening_a_completed_action_clears_the_completion_date()
    {
        var completed = Service.Complete(Action(), Today);
        var reopened = Service.Reopen(completed);

        Assert.Equal(CorrectiveActionStatus.NotStarted, reopened.Status);
        Assert.Null(reopened.CompletedOn);
    }

    [Fact]
    public void Cancelling_closes_an_action_without_a_completion_date()
    {
        var cancelled = Service.Cancel(Action(CorrectiveActionStatus.InProgress));

        Assert.Equal(CorrectiveActionStatus.Cancelled, cancelled.Status);
        Assert.Null(cancelled.CompletedOn);
    }

    [Fact]
    public void An_impossible_transition_throws()
    {
        // A cancelled action must be reopened before it can be completed again.
        var cancelled = Action(CorrectiveActionStatus.Cancelled);

        Assert.Throws<InvalidOperationException>(() => Service.Complete(cancelled, Today));
    }

    [Fact]
    public void Completing_an_already_completed_action_keeps_it_completed()
    {
        var completed = Service.Complete(Action(), Today);
        var again = Service.Transition(completed, CorrectiveActionStatus.Completed, new DateOnly(2026, 11, 1));

        Assert.Equal(CorrectiveActionStatus.Completed, again.Status);
    }

    [Fact]
    public void Apply_swaps_the_action_on_the_exercise_and_leaves_the_rest_alone()
    {
        var exercise = SampleExercise.FullyPopulated();
        var target = exercise.CorrectiveActions.First(a => a.Status != CorrectiveActionStatus.Completed);

        var updated = Service.Apply(exercise, target.Id, a => Service.Complete(a, Today));

        var changed = updated.CorrectiveActions.Single(a => a.Id == target.Id);
        Assert.Equal(CorrectiveActionStatus.Completed, changed.Status);
        Assert.Equal(exercise.CorrectiveActions.Count, updated.CorrectiveActions.Count);

        // Original exercise is untouched (records are immutable).
        Assert.NotEqual(CorrectiveActionStatus.Completed,
            exercise.CorrectiveActions.Single(a => a.Id == target.Id).Status);
    }

    [Fact]
    public void Apply_throws_for_an_unknown_action_id()
    {
        var exercise = SampleExercise.FullyPopulated();
        Assert.Throws<InvalidOperationException>(
            () => Service.Apply(exercise, Guid.NewGuid(), a => a));
    }

    // ---- Classification & reporting ----

    [Fact]
    public void Open_actions_exclude_completed_and_cancelled()
    {
        CorrectiveAction[] actions =
        [
            Action(CorrectiveActionStatus.NotStarted),
            Action(CorrectiveActionStatus.InProgress),
            Action(CorrectiveActionStatus.Completed, completedOn: Today),
            Action(CorrectiveActionStatus.Cancelled)
        ];

        Assert.Equal(2, Service.Open(actions).Count);
    }

    [Fact]
    public void Overdue_is_an_open_action_past_its_due_date_as_of_the_given_day()
    {
        CorrectiveAction[] actions =
        [
            Action(CorrectiveActionStatus.InProgress, dueDate: new DateOnly(2026, 9, 1)),   // overdue
            Action(CorrectiveActionStatus.NotStarted, dueDate: new DateOnly(2026, 12, 1)),  // future
            Action(CorrectiveActionStatus.Completed, dueDate: new DateOnly(2026, 9, 1),     // done, not overdue
                completedOn: new DateOnly(2026, 8, 20)),
            Action(CorrectiveActionStatus.InProgress)                                       // no due date
        ];

        var overdue = Service.Overdue(actions, Today);

        Assert.Single(overdue);
        Assert.Equal(new DateOnly(2026, 9, 1), overdue[0].DueDate);
    }

    [Fact]
    public void The_summary_counts_actions_by_state()
    {
        CorrectiveAction[] actions =
        [
            Action(CorrectiveActionStatus.NotStarted, dueDate: new DateOnly(2026, 9, 1)),   // open + overdue
            Action(CorrectiveActionStatus.InProgress),                                      // open
            Action(CorrectiveActionStatus.Completed, completedOn: Today),
            Action(CorrectiveActionStatus.Cancelled)
        ];

        var summary = Service.Summarize(actions, Today);

        Assert.Equal(4, summary.Total);
        Assert.Equal(1, summary.NotStarted);
        Assert.Equal(1, summary.InProgress);
        Assert.Equal(1, summary.Completed);
        Assert.Equal(1, summary.Cancelled);
        Assert.Equal(2, summary.Open);
        Assert.Equal(1, summary.Overdue);
    }

    // ---- Cross-exercise tracking ----

    [Fact]
    public void Track_flattens_actions_across_exercises_with_their_source_and_finding()
    {
        var first = SampleExercise.FullyPopulated();
        var second = SampleExercise.FullyPopulated() with { Id = Guid.NewGuid(), Name = "Second Exercise" };

        var tracked = Service.Track([first, second]);

        Assert.Equal(first.CorrectiveActions.Count + second.CorrectiveActions.Count, tracked.Count);

        // Each tracked action names its source exercise and resolves the finding it answers.
        Assert.Contains(tracked, t => t.ExerciseName == "Cascading Outage 2026");
        Assert.Contains(tracked, t => t.ExerciseName == "Second Exercise");
        Assert.All(tracked, t => Assert.NotNull(t.Finding));
    }
}
