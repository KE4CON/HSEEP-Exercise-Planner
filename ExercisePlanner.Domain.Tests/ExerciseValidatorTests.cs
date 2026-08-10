namespace ExercisePlanner.Domain.Tests;

public class ExerciseValidatorTests
{
    private static bool HasError(Exercise exercise, string code)
        => ExerciseValidator.Validate(exercise)
            .Any(i => i.Code == code && i.Severity == ValidationSeverity.Error);

    private static Exercise Coherent()
    {
        var organization = new ParticipatingOrganization { Name = "McHenry County EMA" };
        var controller = new Participant
        {
            Name = "Lead Controller",
            Role = ParticipantRole.Controller,
            OrganizationId = organization.Id
        };
        var task = new CriticalTask { Description = "Issue the warning through IPAWS." };
        var objective = new ExerciseObjective
        {
            Statement = "By the end of the exercise, the PIO will issue a public warning within 15 minutes.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        };
        var finding = new Finding
        {
            Kind = FindingKind.AreaForImprovement,
            Description = "The warning took 24 minutes.",
            ObjectiveId = objective.Id,
            CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning
        };

        return new Exercise
        {
            Name = "Winter Storm Tabletop",
            Type = ExerciseType.TabletopExercise,
            StartDate = new DateOnly(2026, 3, 1),
            EndDate = new DateOnly(2026, 3, 1),
            Organizations = [organization],
            Participants = [controller],
            Objectives = [objective],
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
            ],
            Injects =
            [
                new Inject
                {
                    ScenarioTime = TimeSpan.FromMinutes(30),
                    Synopsis = "Roads become impassable.",
                    ObjectiveId = objective.Id,
                    CriticalTaskId = task.Id,
                    ResponsibleControllerId = controller.Id
                }
            ],
            EvaluationGuides =
            [
                new EvaluationGuide
                {
                    ObjectiveId = objective.Id,
                    CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning,
                    Observations = [new EvaluationObservation { CriticalTaskId = task.Id }]
                }
            ],
            Findings = [finding],
            CorrectiveActions =
            [
                new CorrectiveAction
                {
                    FindingId = finding.Id,
                    Description = "Pre-script IPAWS messages for winter storms.",
                    ResponsibleOrganizationId = organization.Id,
                    DueDate = new DateOnly(2026, 6, 30)
                }
            ]
        };
    }

    [Fact]
    public void A_fully_wired_exercise_has_no_issues()
    {
        Assert.Empty(ExerciseValidator.Validate(Coherent()));
        Assert.True(ExerciseValidator.IsCoherent(Coherent()));
    }

    [Fact]
    public void A_blank_name_is_an_error()
    {
        Assert.True(HasError(Coherent() with { Name = "   " }, ValidationCodes.NameRequired));
    }

    [Fact]
    public void An_end_date_before_the_start_date_is_an_error()
    {
        var exercise = Coherent() with { EndDate = new DateOnly(2026, 2, 28) };

        Assert.True(HasError(exercise, ValidationCodes.EndDateBeforeStartDate));
    }

    [Fact]
    public void A_missing_date_is_not_an_error()
    {
        Assert.Empty(ExerciseValidator.Validate(Coherent() with { StartDate = null, EndDate = null }));
    }

    [Fact]
    public void A_custom_handling_marking_without_wording_is_an_error()
    {
        var exercise = Coherent() with { Handling = HandlingMarking.Custom };

        Assert.True(HasError(exercise, ValidationCodes.CustomHandlingTextRequired));

        Assert.False(HasError(
            exercise with { CustomHandlingText = "EXERCISE MATERIAL — DO NOT DISTRIBUTE" },
            ValidationCodes.CustomHandlingTextRequired));
    }

    [Fact]
    public void An_empty_objective_is_an_error()
    {
        var exercise = Coherent();
        var exerciseWithBlankObjective = exercise with
        {
            Objectives = [exercise.Objectives[0] with { Statement = " " }]
        };

        Assert.True(HasError(exerciseWithBlankObjective, ValidationCodes.ObjectiveStatementRequired));
    }

    [Fact]
    public void An_objective_pointing_at_a_capability_the_exercise_does_not_include_is_an_error()
    {
        var exercise = Coherent();
        var broken = exercise with
        {
            Objectives = [exercise.Objectives[0] with { CoreCapabilityIds = [CoreCapabilityIds.Cybersecurity] }]
        };

        Assert.True(HasError(broken, ValidationCodes.UnknownCoreCapability));
    }

    [Fact]
    public void Listing_the_same_capability_twice_is_an_error()
    {
        var exercise = Coherent();
        var duplicated = exercise with
        {
            Capabilities = [exercise.Capabilities[0], exercise.Capabilities[0]]
        };

        Assert.True(HasError(duplicated, ValidationCodes.DuplicateCoreCapability));
    }

    [Fact]
    public void A_participant_in_an_organization_that_is_not_on_the_exercise_is_an_error()
    {
        var exercise = Coherent();
        var broken = exercise with
        {
            Participants = [exercise.Participants[0] with { OrganizationId = Guid.NewGuid() }]
        };

        Assert.True(HasError(broken, ValidationCodes.UnknownOrganization));
    }

    [Fact]
    public void Deleting_an_objective_that_an_inject_points_at_is_an_error()
    {
        var broken = Coherent() with { Objectives = [] };

        Assert.True(HasError(broken, ValidationCodes.UnknownObjective));
    }

    [Fact]
    public void Deleting_a_capability_orphans_the_critical_tasks_that_hang_from_it()
    {
        var broken = Coherent() with { Capabilities = [] };

        Assert.True(HasError(broken, ValidationCodes.UnknownCriticalTask));
    }

    [Fact]
    public void An_inject_naming_a_controller_who_is_not_on_the_roster_is_an_error()
    {
        var exercise = Coherent();
        var broken = exercise with
        {
            Injects = [exercise.Injects[0] with { ResponsibleControllerId = Guid.NewGuid() }]
        };

        Assert.True(HasError(broken, ValidationCodes.UnknownParticipant));
    }

    [Fact]
    public void A_scenario_module_pointing_at_a_deleted_objective_is_an_error()
    {
        var exercise = Coherent();
        var broken = exercise with
        {
            Scenario = new Scenario
            {
                Modules =
                [
                    new ScenarioModule
                    {
                        Title = "Module 1: Warning",
                        ObjectiveIds = [Guid.NewGuid()]
                    }
                ]
            }
        };

        Assert.True(HasError(broken, ValidationCodes.UnknownObjective));
    }

    [Fact]
    public void A_corrective_action_whose_finding_is_gone_is_an_error()
    {
        var broken = Coherent() with { Findings = [] };

        Assert.True(HasError(broken, ValidationCodes.UnknownFinding));
    }

    [Fact]
    public void A_completed_corrective_action_with_no_completion_date_is_a_warning_not_an_error()
    {
        var exercise = Coherent();
        var incomplete = exercise with
        {
            CorrectiveActions =
            [
                exercise.CorrectiveActions[0] with { Status = CorrectiveActionStatus.Completed }
            ]
        };

        var issues = ExerciseValidator.Validate(incomplete);

        Assert.Contains(issues, i =>
            i.Code == ValidationCodes.CompletedActionMissingDate &&
            i.Severity == ValidationSeverity.Warning);
        Assert.True(ExerciseValidator.IsCoherent(incomplete));
    }

    [Fact]
    public void Issues_say_where_the_problem_is()
    {
        var exercise = Coherent();
        var broken = exercise with
        {
            Objectives = [exercise.Objectives[0] with { Statement = "" }]
        };

        var issue = Assert.Single(
            ExerciseValidator.Validate(broken),
            i => i.Code == ValidationCodes.ObjectiveStatementRequired);

        Assert.Equal("Objectives[0].Statement", issue.Path);
    }
}
