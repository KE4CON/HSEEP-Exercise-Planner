namespace ExercisePlanner.Domain.Tests;

public class ExerciseTests
{
    [Fact]
    public void An_exercise_needs_only_a_name_and_a_type_to_exist()
    {
        // A planner must be able to start before they know the dates, location, or scope (F10).
        var exercise = new Exercise
        {
            Name = "Winter Storm Tabletop",
            Type = ExerciseType.TabletopExercise
        };

        Assert.Null(exercise.StartDate);
        Assert.Null(exercise.EndDate);
        Assert.Empty(exercise.Objectives);
        Assert.Empty(exercise.Capabilities);
        Assert.NotEqual(Guid.Empty, exercise.Id);
        Assert.Empty(ExerciseValidator.Validate(exercise));
    }

    [Fact]
    public void Changing_the_exercise_type_keeps_every_piece_of_authored_work()
    {
        // F13: the type is changeable at any time and must never force a restart. A functional
        // exercise carries injects; switching it to a workshop (which generates no MSEL) must not
        // discard them, so switching back loses nothing.
        var original = new Exercise
        {
            Name = "County EOC Activation",
            Type = ExerciseType.FunctionalExercise,
            Purpose = "Practise activating the EOC after a tornado.",
            Objectives = [new ExerciseObjective { Statement = "Activate the EOC within 60 minutes." }],
            Injects = [new Inject { ScenarioTime = TimeSpan.FromMinutes(15), Synopsis = "Tornado touchdown reported." }]
        };

        var switched = original with { Type = ExerciseType.Workshop };

        Assert.Equal(ExerciseType.Workshop, switched.Type);
        Assert.Equal(original.Purpose, switched.Purpose);
        Assert.Equal(original.Objectives, switched.Objectives);
        Assert.Equal(original.Injects, switched.Injects);

        // The MSEL is simply not part of a workshop's document set...
        Assert.DoesNotContain(HseepDocumentType.MasterScenarioEventsList, switched.ApplicableDocuments());

        // ...but the injects are still there when the planner switches back.
        Assert.Equal(original, switched with { Type = ExerciseType.FunctionalExercise });
    }

    [Fact]
    public void Two_exercises_with_the_same_content_are_equal()
    {
        // Value semantics all the way down — collections included. This is what makes the
        // save/load round-trip assertable and what any future change-detection will rest on.
        var id = Guid.NewGuid();
        var objective = new ExerciseObjective { Statement = "Coordinate public information." };

        var first = new Exercise
        {
            Id = id,
            Name = "Shared",
            Type = ExerciseType.Seminar,
            Objectives = [objective],
            ProgramPriorities = ["Improve alert and warning."]
        };

        var second = new Exercise
        {
            Id = id,
            Name = "Shared",
            Type = ExerciseType.Seminar,
            Objectives = [objective],
            ProgramPriorities = ["Improve alert and warning."]
        };

        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, second with { ProgramPriorities = [] });
    }

    [Fact]
    public void A_critical_task_is_found_through_the_mapping_chain()
    {
        var task = new CriticalTask { Description = "Issue a warning through IPAWS." };

        var exercise = new Exercise
        {
            Name = "Alert and Warning Drill",
            Type = ExerciseType.Drill,
            Capabilities =
            [
                new ExerciseCapability
                {
                    CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning,
                    Targets =
                    [
                        new CapabilityTarget
                        {
                            Description = "Warn the affected public within 15 minutes.",
                            CriticalTasks = [task]
                        }
                    ]
                }
            ]
        };

        Assert.Equal(task, exercise.FindCriticalTask(task.Id));
        Assert.Null(exercise.FindCriticalTask(Guid.NewGuid()));
    }
}
