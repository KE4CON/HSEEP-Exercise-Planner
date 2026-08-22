using ExercisePlanner.Domain;

namespace ExercisePlanner.Services.Tests;

/// <summary>
/// The judgement layer of validation (P4): SMART-objective advice and coverage warnings. These are
/// guidance, never blockers — so every issue is a warning, and a well-formed exercise raises none.
/// </summary>
public class ValidationServiceTests
{
    private static readonly ValidationService Service = new();

    private static Exercise Minimal(params ExerciseObjective[] objectives) => new()
    {
        Name = "Test Exercise",
        Type = ExerciseType.TabletopExercise,
        Objectives = [.. objectives]
    };

    private static bool Has(IEnumerable<ValidationIssue> issues, string code)
        => issues.Any(i => i.Code == code);

    [Fact]
    public void A_well_formed_exercise_raises_no_quality_warnings()
    {
        var review = Service.Review(SampleExercise.FullyPopulated());

        Assert.Empty(review);
    }

    [Fact]
    public void Every_quality_issue_is_a_warning_never_an_error()
    {
        // Deliberately weak exercise so several checks fire; none may be an error.
        var review = Service.Review(Minimal(new ExerciseObjective { Statement = "Improve comms" }));

        Assert.NotEmpty(review);
        Assert.All(review, issue => Assert.Equal(ValidationSeverity.Warning, issue.Severity));
    }

    [Fact]
    public void An_exercise_with_no_objectives_is_flagged()
    {
        var review = Service.Review(Minimal());

        Assert.True(Has(review, QualityValidationCodes.NoObjectives));
    }

    [Fact]
    public void An_objective_with_no_capability_is_flagged()
    {
        var review = Service.Review(Minimal(new ExerciseObjective
        {
            Statement = "Within 30 minutes, all agencies will confirm communications with the EOC."
        }));

        Assert.True(Has(review, QualityValidationCodes.ObjectiveNoCapability));
    }

    [Fact]
    public void A_non_measurable_objective_is_flagged()
    {
        var review = Service.Review(Minimal(new ExerciseObjective
        {
            Statement = "The radio room will improve its coordination with participating agencies."
        }));

        Assert.True(Has(review, QualityValidationCodes.ObjectiveNotMeasurable));
    }

    [Fact]
    public void A_non_time_bound_objective_is_flagged()
    {
        var review = Service.Review(Minimal(new ExerciseObjective
        {
            Statement = "The radio room will contact all 12 participating agencies during the exercise."
        }));

        // "12" and "all" make it measurable, but there is no deadline or duration.
        Assert.False(Has(review, QualityValidationCodes.ObjectiveNotMeasurable));
        Assert.True(Has(review, QualityValidationCodes.ObjectiveNotTimeBound));
    }

    [Fact]
    public void A_very_short_objective_is_flagged_as_vague()
    {
        var review = Service.Review(Minimal(new ExerciseObjective { Statement = "Improve comms" }));

        Assert.True(Has(review, QualityValidationCodes.ObjectiveTooVague));
    }

    [Fact]
    public void A_strong_SMART_objective_mapped_to_a_capability_raises_nothing()
    {
        var exercise = Minimal(new ExerciseObjective
        {
            Statement = "By the end of the exercise, the radio room will establish backup communications "
                + "with all participating agencies within 30 minutes of the outage.",
            CoreCapabilityIds = [CoreCapabilityIds.OperationalCommunications]
        }) with
        {
            Capabilities =
            [
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.OperationalCommunications }
            ]
        };

        Assert.Empty(Service.Review(exercise));
    }

    [Fact]
    public void A_capability_no_objective_points_at_is_flagged()
    {
        var exercise = Minimal(new ExerciseObjective
        {
            Statement = "By the end of the exercise, warn the public within 15 minutes of the decision.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        }) with
        {
            Capabilities =
            [
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning },
                // Carried by the exercise, but no objective points at it.
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.OperationalCommunications }
            ]
        };

        Assert.True(Has(Service.Review(exercise), QualityValidationCodes.CapabilityNoObjective));
    }

    [Fact]
    public void A_capability_no_inject_exercises_is_flagged_only_when_there_are_injects()
    {
        var objective = new ExerciseObjective
        {
            Statement = "Within 30 minutes, all agencies confirm backup communications with the EOC.",
            CoreCapabilityIds = [CoreCapabilityIds.OperationalCommunications]
        };

        var withoutInjects = Minimal(objective) with
        {
            Capabilities =
            [
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.OperationalCommunications }
            ]
        };

        // No injects at all — the coverage check stays quiet rather than flagging every capability.
        Assert.False(Has(Service.Review(withoutInjects), QualityValidationCodes.CapabilityNotExercised));

        // Add an inject that drives a *different* objective/capability, leaving comms uncovered.
        var otherObjective = new ExerciseObjective
        {
            Statement = "Warn the public within 15 minutes of the decision to warn everyone affected.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        };

        var withInjects = Minimal(objective, otherObjective) with
        {
            Capabilities =
            [
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.OperationalCommunications },
                new ExerciseCapability { CoreCapabilityId = CoreCapabilityIds.PublicInformationAndWarning }
            ],
            Injects =
            [
                new Inject { ScenarioTime = TimeSpan.Zero, Synopsis = "Boil order.", ObjectiveId = otherObjective.Id }
            ]
        };

        var review = Service.Review(withInjects);
        Assert.True(Has(review, QualityValidationCodes.CapabilityNotExercised));

        // The message should name the uncovered capability, not the covered one.
        var flagged = review.Single(i => i.Code == QualityValidationCodes.CapabilityNotExercised);
        Assert.Contains("Operational Communications", flagged.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Validate_combines_structural_errors_with_quality_warnings()
    {
        // An unnamed exercise is a structural error; the missing objectives are a quality warning.
        var exercise = new Exercise { Name = "  ", Type = ExerciseType.TabletopExercise };

        var all = Service.Validate(exercise);

        Assert.Contains(all, i => i.Code == ValidationCodes.NameRequired && i.Severity == ValidationSeverity.Error);
        Assert.Contains(all, i => i.Code == QualityValidationCodes.NoObjectives && i.Severity == ValidationSeverity.Warning);
    }
}
