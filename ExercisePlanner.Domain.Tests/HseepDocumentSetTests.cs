namespace ExercisePlanner.Domain.Tests;

/// <summary>
/// The document matrix from <c>docs/reference/HSEEP_Research_and_Requirements.pdf</c> §7, asserted
/// row by row. If FEMA guidance or our reading of it changes, these tests are the record of what
/// the app currently believes.
/// </summary>
public class HseepDocumentSetTests
{
    private static readonly ExerciseType[] DiscussionBased =
    [
        ExerciseType.Seminar,
        ExerciseType.Workshop,
        ExerciseType.TabletopExercise,
        ExerciseType.Game
    ];

    private static readonly ExerciseType[] OperationsBased =
    [
        ExerciseType.Drill,
        ExerciseType.FunctionalExercise,
        ExerciseType.FullScaleExercise
    ];

    [Fact]
    public void SitMan_is_core_for_tabletops_and_games_and_unused_operations_based()
    {
        Assert.Equal(
            DocumentRequirement.Required,
            HseepDocumentSet.RequirementFor(HseepDocumentType.SituationManual, ExerciseType.TabletopExercise));
        Assert.Equal(
            DocumentRequirement.Required,
            HseepDocumentSet.RequirementFor(HseepDocumentType.SituationManual, ExerciseType.Game));

        Assert.Equal(
            DocumentRequirement.Optional,
            HseepDocumentSet.RequirementFor(HseepDocumentType.SituationManual, ExerciseType.Seminar));
        Assert.Equal(
            DocumentRequirement.Optional,
            HseepDocumentSet.RequirementFor(HseepDocumentType.SituationManual, ExerciseType.Workshop));

        foreach (var type in OperationsBased)
        {
            Assert.Equal(
                DocumentRequirement.NotApplicable,
                HseepDocumentSet.RequirementFor(HseepDocumentType.SituationManual, type));
        }
    }

    [Fact]
    public void ExPlan_is_core_operations_based_and_optional_discussion_based()
    {
        foreach (var type in OperationsBased)
        {
            Assert.Equal(
                DocumentRequirement.Required,
                HseepDocumentSet.RequirementFor(HseepDocumentType.ExercisePlan, type));
        }

        foreach (var type in DiscussionBased)
        {
            Assert.Equal(
                DocumentRequirement.Optional,
                HseepDocumentSet.RequirementFor(HseepDocumentType.ExercisePlan, type));
        }
    }

    [Fact]
    public void CE_Handbook_is_required_operations_based_and_complex_only_discussion_based()
    {
        foreach (var type in OperationsBased)
        {
            Assert.Equal(
                DocumentRequirement.Required,
                HseepDocumentSet.RequirementFor(HseepDocumentType.ControllerEvaluatorHandbook, type));
        }

        foreach (var type in DiscussionBased)
        {
            Assert.Equal(
                DocumentRequirement.RequiredWhenComplex,
                HseepDocumentSet.RequirementFor(HseepDocumentType.ControllerEvaluatorHandbook, type));

            Assert.True(HseepDocumentSet.IsRequired(
                HseepDocumentType.ControllerEvaluatorHandbook, type, isComplex: true));
            Assert.False(HseepDocumentSet.IsRequired(
                HseepDocumentType.ControllerEvaluatorHandbook, type, isComplex: false));
        }
    }

    [Theory]
    [InlineData(HseepDocumentType.MasterScenarioEventsList)]
    [InlineData(HseepDocumentType.ExerciseEvaluationGuides)]
    public void MSEL_and_EEGs_are_required_operations_based_and_complex_scenario_driven_discussion_based(
        HseepDocumentType document)
    {
        foreach (var type in OperationsBased)
        {
            Assert.Equal(DocumentRequirement.Required, HseepDocumentSet.RequirementFor(document, type));
        }

        // "Complex TTX" in the research matrix, extended to the equally scenario-driven Game (D7).
        Assert.Equal(
            DocumentRequirement.RequiredWhenComplex,
            HseepDocumentSet.RequirementFor(document, ExerciseType.TabletopExercise));
        Assert.Equal(
            DocumentRequirement.RequiredWhenComplex,
            HseepDocumentSet.RequirementFor(document, ExerciseType.Game));

        // A seminar or workshop has no injects to sequence.
        Assert.Equal(
            DocumentRequirement.NotApplicable,
            HseepDocumentSet.RequirementFor(document, ExerciseType.Seminar));
        Assert.Equal(
            DocumentRequirement.NotApplicable,
            HseepDocumentSet.RequirementFor(document, ExerciseType.Workshop));
    }

    [Fact]
    public void Extent_of_play_agreement_is_operations_based_only()
    {
        foreach (var type in OperationsBased)
        {
            Assert.Equal(
                DocumentRequirement.Required,
                HseepDocumentSet.RequirementFor(HseepDocumentType.ExtentOfPlayAgreement, type));
        }

        foreach (var type in DiscussionBased)
        {
            Assert.Equal(
                DocumentRequirement.NotApplicable,
                HseepDocumentSet.RequirementFor(HseepDocumentType.ExtentOfPlayAgreement, type));
        }
    }

    [Fact]
    public void Facilitator_guide_is_required_discussion_based_and_optional_operations_based()
    {
        foreach (var type in DiscussionBased)
        {
            Assert.Equal(
                DocumentRequirement.Required,
                HseepDocumentSet.RequirementFor(HseepDocumentType.FacilitatorGuide, type));
        }

        foreach (var type in OperationsBased)
        {
            Assert.Equal(
                DocumentRequirement.Optional,
                HseepDocumentSet.RequirementFor(HseepDocumentType.FacilitatorGuide, type));
        }
    }

    [Theory]
    [InlineData(HseepDocumentType.ParticipantFeedbackForm)]
    [InlineData(HseepDocumentType.AfterActionReportImprovementPlan)]
    public void Feedback_form_and_AAR_IP_are_required_for_every_exercise_type(HseepDocumentType document)
    {
        foreach (var type in ExerciseTypes.All)
        {
            Assert.Equal(DocumentRequirement.Required, HseepDocumentSet.RequirementFor(document, type));
            Assert.True(HseepDocumentSet.IsRequired(document, type, isComplex: false));
        }
    }

    [Fact]
    public void A_simple_tabletop_needs_the_discussion_based_core_and_not_the_operations_documents()
    {
        var required = HseepDocumentSet.RequiredFor(ExerciseType.TabletopExercise, isComplex: false);

        Assert.Contains(HseepDocumentType.SituationManual, required);
        Assert.Contains(HseepDocumentType.FacilitatorGuide, required);
        Assert.Contains(HseepDocumentType.ParticipantFeedbackForm, required);
        Assert.Contains(HseepDocumentType.AfterActionReportImprovementPlan, required);

        Assert.DoesNotContain(HseepDocumentType.ExercisePlan, required);
        Assert.DoesNotContain(HseepDocumentType.ControllerEvaluatorHandbook, required);
        Assert.DoesNotContain(HseepDocumentType.MasterScenarioEventsList, required);
        Assert.DoesNotContain(HseepDocumentType.ExtentOfPlayAgreement, required);
    }

    [Fact]
    public void Marking_a_tabletop_complex_adds_the_control_and_evaluation_documents()
    {
        var simple = HseepDocumentSet.RequiredFor(ExerciseType.TabletopExercise, isComplex: false);
        var complex = HseepDocumentSet.RequiredFor(ExerciseType.TabletopExercise, isComplex: true);

        Assert.Equal(
            new[]
            {
                HseepDocumentType.ControllerEvaluatorHandbook,
                HseepDocumentType.MasterScenarioEventsList,
                HseepDocumentType.ExerciseEvaluationGuides
            },
            complex.Except(simple).ToArray());
    }

    [Fact]
    public void A_full_scale_exercise_needs_the_whole_operations_based_set()
    {
        var required = HseepDocumentSet.RequiredFor(ExerciseType.FullScaleExercise, isComplex: false);

        Assert.Equal(
            new[]
            {
                HseepDocumentType.ExercisePlan,
                HseepDocumentType.ControllerEvaluatorHandbook,
                HseepDocumentType.MasterScenarioEventsList,
                HseepDocumentType.ExerciseEvaluationGuides,
                HseepDocumentType.ExtentOfPlayAgreement,
                HseepDocumentType.ParticipantFeedbackForm,
                HseepDocumentType.AfterActionReportImprovementPlan
            },
            required.ToArray());
    }

    [Fact]
    public void Required_documents_are_always_a_subset_of_applicable_documents()
    {
        foreach (var type in ExerciseTypes.All)
        {
            foreach (var isComplex in new[] { false, true })
            {
                var applicable = HseepDocumentSet.ApplicableTo(type);
                foreach (var document in HseepDocumentSet.RequiredFor(type, isComplex))
                {
                    Assert.Contains(document, applicable);
                }
            }
        }
    }

    [Fact]
    public void Every_document_type_has_a_requirement_for_every_exercise_type()
    {
        Assert.Equal(Enum.GetValues<HseepDocumentType>().Length, HseepDocumentSet.All.Count);

        foreach (var document in HseepDocumentSet.All)
        {
            foreach (var type in ExerciseTypes.All)
            {
                Assert.True(Enum.IsDefined(HseepDocumentSet.RequirementFor(document, type)));
            }
        }
    }

    [Fact]
    public void An_exercise_reports_its_own_document_set()
    {
        var exercise = new Exercise
        {
            Name = "Cascading Outage",
            Type = ExerciseType.FunctionalExercise
        };

        Assert.Equal(ExerciseDeliveryFamily.OperationsBased, exercise.DeliveryFamily);
        Assert.Equal(
            HseepDocumentSet.RequiredFor(ExerciseType.FunctionalExercise, isComplex: false),
            exercise.RequiredDocuments());
        Assert.Equal(
            HseepDocumentSet.ApplicableTo(ExerciseType.FunctionalExercise),
            exercise.ApplicableDocuments());
    }
}
