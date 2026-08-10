namespace ExercisePlanner.Domain;

public enum ValidationSeverity
{
    /// <summary>Worth telling the planner about; does not make the model incoherent.</summary>
    Warning,

    /// <summary>The model contradicts itself — a dangling reference or an impossible value.</summary>
    Error
}

/// <summary>One problem found in an exercise.</summary>
/// <param name="Severity">How serious it is.</param>
/// <param name="Code">A stable code from <see cref="ValidationCodes"/>, for tests and UI mapping.</param>
/// <param name="Message">Plain-language description of the problem.</param>
/// <param name="Path">Where it is, e.g. <c>Objectives[2].Statement</c>.</param>
public sealed record ValidationIssue(
    ValidationSeverity Severity,
    string Code,
    string Message,
    string? Path = null);

/// <summary>Stable identifiers for the structural checks, so nothing matches on message text.</summary>
public static class ValidationCodes
{
    public const string NameRequired = "exercise.name.required";
    public const string EndDateBeforeStartDate = "exercise.dates.end-before-start";
    public const string CustomHandlingTextRequired = "exercise.handling.custom-text-required";
    public const string ObjectiveStatementRequired = "objective.statement.required";
    public const string UnknownCoreCapability = "reference.core-capability.unknown";
    public const string DuplicateCoreCapability = "capability.duplicate";
    public const string UnknownOrganization = "reference.organization.unknown";
    public const string UnknownObjective = "reference.objective.unknown";
    public const string UnknownCriticalTask = "reference.critical-task.unknown";
    public const string UnknownParticipant = "reference.participant.unknown";
    public const string UnknownFinding = "reference.finding.unknown";
    public const string UnknownFunctionalGroup = "reference.functional-group.unknown";
    public const string UnknownModule = "reference.module.unknown";
    public const string CompletedActionMissingDate = "corrective-action.completed.missing-date";
}

/// <summary>
/// Structural and referential validation of an <see cref="Exercise"/> — the checks that are pure
/// facts about the model: required text, sane dates, and every cross-reference resolving to
/// something that exists.
/// </summary>
/// <remarks>
/// Judgement-based checks (is an objective really SMART? is a capability exercised by any inject?)
/// are deliberately <em>not</em> here — they are advice rather than invariants and live in the
/// services layer's validation service.
/// </remarks>
public static class ExerciseValidator
{
    public static IReadOnlyList<ValidationIssue> Validate(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var issues = new List<ValidationIssue>();

        ValidateMetadata(exercise, issues);
        ValidateObjectives(exercise, issues);
        ValidateCapabilities(exercise, issues);
        ValidateParticipants(exercise, issues);
        ValidateScenario(exercise, issues);
        ValidateSchedule(exercise, issues);
        ValidateInjects(exercise, issues);
        ValidateEvaluation(exercise, issues);
        ValidateImprovementPlan(exercise, issues);

        return issues;
    }

    /// <summary>True when the exercise has no <see cref="ValidationSeverity.Error"/> issues.</summary>
    public static bool IsCoherent(Exercise exercise)
        => !Validate(exercise).Any(i => i.Severity == ValidationSeverity.Error);

    private static void ValidateMetadata(Exercise exercise, List<ValidationIssue> issues)
    {
        if (string.IsNullOrWhiteSpace(exercise.Name))
        {
            issues.Add(new ValidationIssue(
                ValidationSeverity.Error,
                ValidationCodes.NameRequired,
                "The exercise needs a name.",
                nameof(Exercise.Name)));
        }

        if (exercise.StartDate is { } start && exercise.EndDate is { } end && end < start)
        {
            issues.Add(new ValidationIssue(
                ValidationSeverity.Error,
                ValidationCodes.EndDateBeforeStartDate,
                "The end date is before the start date.",
                nameof(Exercise.EndDate)));
        }

        if (exercise.Handling == HandlingMarking.Custom &&
            string.IsNullOrWhiteSpace(exercise.CustomHandlingText))
        {
            issues.Add(new ValidationIssue(
                ValidationSeverity.Error,
                ValidationCodes.CustomHandlingTextRequired,
                "A custom handling marking needs the wording to place on the documents.",
                nameof(Exercise.CustomHandlingText)));
        }
    }

    private static void ValidateObjectives(Exercise exercise, List<ValidationIssue> issues)
    {
        var exercisedCapabilityIds = exercise.Capabilities
            .Select(c => c.CoreCapabilityId)
            .ToHashSet(StringComparer.Ordinal);

        for (var i = 0; i < exercise.Objectives.Count; i++)
        {
            var objective = exercise.Objectives[i];

            if (string.IsNullOrWhiteSpace(objective.Statement))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.ObjectiveStatementRequired,
                    "This objective is empty.",
                    $"Objectives[{i}].Statement"));
            }

            for (var c = 0; c < objective.CoreCapabilityIds.Count; c++)
            {
                var capabilityId = objective.CoreCapabilityIds[c];
                if (!exercisedCapabilityIds.Contains(capabilityId))
                {
                    issues.Add(new ValidationIssue(
                        ValidationSeverity.Error,
                        ValidationCodes.UnknownCoreCapability,
                        $"This objective points at core capability '{capabilityId}', which the exercise does not include.",
                        $"Objectives[{i}].CoreCapabilityIds[{c}]"));
                }
            }
        }
    }

    private static void ValidateCapabilities(Exercise exercise, List<ValidationIssue> issues)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);

        for (var i = 0; i < exercise.Capabilities.Count; i++)
        {
            var capabilityId = exercise.Capabilities[i].CoreCapabilityId;

            if (!seen.Add(capabilityId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.DuplicateCoreCapability,
                    $"Core capability '{capabilityId}' is listed more than once; its targets should be merged.",
                    $"Capabilities[{i}]"));
            }
        }
    }

    private static void ValidateParticipants(Exercise exercise, List<ValidationIssue> issues)
    {
        var organizationIds = exercise.Organizations.Select(o => o.Id).ToHashSet();

        for (var i = 0; i < exercise.Participants.Count; i++)
        {
            var participant = exercise.Participants[i];

            if (participant.OrganizationId is { } organizationId && !organizationIds.Contains(organizationId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownOrganization,
                    $"{participant.Name} is assigned to an organization that is not on the exercise.",
                    $"Participants[{i}].OrganizationId"));
            }
        }
    }

    private static void ValidateScenario(Exercise exercise, List<ValidationIssue> issues)
    {
        var objectiveIds = exercise.Objectives.Select(o => o.Id).ToHashSet();
        var functionalGroupIds = exercise.FunctionalGroups.Select(g => g.Id).ToHashSet();

        for (var m = 0; m < exercise.Scenario.Modules.Count; m++)
        {
            var module = exercise.Scenario.Modules[m];

            for (var o = 0; o < module.ObjectiveIds.Count; o++)
            {
                if (!objectiveIds.Contains(module.ObjectiveIds[o]))
                {
                    issues.Add(new ValidationIssue(
                        ValidationSeverity.Error,
                        ValidationCodes.UnknownObjective,
                        $"Module '{module.Title}' points at an objective that no longer exists.",
                        $"Scenario.Modules[{m}].ObjectiveIds[{o}]"));
                }
            }

            for (var d = 0; d < module.Discussions.Count; d++)
            {
                var discussion = module.Discussions[d];

                if (discussion.FunctionalGroupId is { } groupId && !functionalGroupIds.Contains(groupId))
                {
                    issues.Add(new ValidationIssue(
                        ValidationSeverity.Error,
                        ValidationCodes.UnknownFunctionalGroup,
                        $"Module '{module.Title}' has questions for a functional group that no longer exists.",
                        $"Scenario.Modules[{m}].Discussions[{d}].FunctionalGroupId"));
                }
            }
        }
    }

    private static void ValidateSchedule(Exercise exercise, List<ValidationIssue> issues)
    {
        var moduleIds = exercise.Scenario.Modules.Select(m => m.Id).ToHashSet();

        for (var s = 0; s < exercise.Schedule.Count; s++)
        {
            var item = exercise.Schedule[s];

            if (item.ModuleId is { } moduleId && !moduleIds.Contains(moduleId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownModule,
                    "A schedule item points at a module that no longer exists.",
                    $"Schedule[{s}].ModuleId"));
            }

            if (item.StartTime is { } startTime && item.EndTime is { } endTime && endTime < startTime)
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.EndDateBeforeStartDate,
                    "A schedule item ends before it starts.",
                    $"Schedule[{s}].EndTime"));
            }
        }
    }

    private static void ValidateInjects(Exercise exercise, List<ValidationIssue> issues)
    {
        var objectiveIds = exercise.Objectives.Select(o => o.Id).ToHashSet();
        var participantIds = exercise.Participants.Select(p => p.Id).ToHashSet();

        for (var i = 0; i < exercise.Injects.Count; i++)
        {
            var inject = exercise.Injects[i];

            if (inject.ObjectiveId is { } objectiveId && !objectiveIds.Contains(objectiveId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownObjective,
                    "This inject points at an objective that no longer exists.",
                    $"Injects[{i}].ObjectiveId"));
            }

            if (inject.CriticalTaskId is { } criticalTaskId && exercise.FindCriticalTask(criticalTaskId) is null)
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownCriticalTask,
                    "This inject points at a critical task that no longer exists.",
                    $"Injects[{i}].CriticalTaskId"));
            }

            if (inject.ResponsibleControllerId is { } controllerId && !participantIds.Contains(controllerId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownParticipant,
                    "This inject names a controller who is not on the roster.",
                    $"Injects[{i}].ResponsibleControllerId"));
            }
        }
    }

    private static void ValidateEvaluation(Exercise exercise, List<ValidationIssue> issues)
    {
        var objectiveIds = exercise.Objectives.Select(o => o.Id).ToHashSet();
        var participantIds = exercise.Participants.Select(p => p.Id).ToHashSet();
        var exercisedCapabilityIds = exercise.Capabilities
            .Select(c => c.CoreCapabilityId)
            .ToHashSet(StringComparer.Ordinal);

        for (var g = 0; g < exercise.EvaluationGuides.Count; g++)
        {
            var guide = exercise.EvaluationGuides[g];

            if (!objectiveIds.Contains(guide.ObjectiveId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownObjective,
                    "This evaluation guide points at an objective that no longer exists.",
                    $"EvaluationGuides[{g}].ObjectiveId"));
            }

            if (!exercisedCapabilityIds.Contains(guide.CoreCapabilityId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownCoreCapability,
                    $"This evaluation guide points at core capability '{guide.CoreCapabilityId}', which the exercise does not include.",
                    $"EvaluationGuides[{g}].CoreCapabilityId"));
            }

            if (guide.EvaluatorId is { } evaluatorId && !participantIds.Contains(evaluatorId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownParticipant,
                    "This evaluation guide names an evaluator who is not on the roster.",
                    $"EvaluationGuides[{g}].EvaluatorId"));
            }

            for (var o = 0; o < guide.Observations.Count; o++)
            {
                if (exercise.FindCriticalTask(guide.Observations[o].CriticalTaskId) is null)
                {
                    issues.Add(new ValidationIssue(
                        ValidationSeverity.Error,
                        ValidationCodes.UnknownCriticalTask,
                        "This observation points at a critical task that no longer exists.",
                        $"EvaluationGuides[{g}].Observations[{o}].CriticalTaskId"));
                }
            }
        }
    }

    private static void ValidateImprovementPlan(Exercise exercise, List<ValidationIssue> issues)
    {
        var objectiveIds = exercise.Objectives.Select(o => o.Id).ToHashSet();
        var findingIds = exercise.Findings.Select(f => f.Id).ToHashSet();
        var organizationIds = exercise.Organizations.Select(o => o.Id).ToHashSet();
        var exercisedCapabilityIds = exercise.Capabilities
            .Select(c => c.CoreCapabilityId)
            .ToHashSet(StringComparer.Ordinal);

        for (var f = 0; f < exercise.Findings.Count; f++)
        {
            var finding = exercise.Findings[f];

            if (finding.ObjectiveId is { } objectiveId && !objectiveIds.Contains(objectiveId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownObjective,
                    "This finding points at an objective that no longer exists.",
                    $"Findings[{f}].ObjectiveId"));
            }

            if (finding.CoreCapabilityId is { } capabilityId && !exercisedCapabilityIds.Contains(capabilityId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownCoreCapability,
                    $"This finding points at core capability '{capabilityId}', which the exercise does not include.",
                    $"Findings[{f}].CoreCapabilityId"));
            }
        }

        for (var a = 0; a < exercise.CorrectiveActions.Count; a++)
        {
            var action = exercise.CorrectiveActions[a];

            if (!findingIds.Contains(action.FindingId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownFinding,
                    "This corrective action points at a finding that no longer exists.",
                    $"CorrectiveActions[{a}].FindingId"));
            }

            if (action.ResponsibleOrganizationId is { } organizationId && !organizationIds.Contains(organizationId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Error,
                    ValidationCodes.UnknownOrganization,
                    "This corrective action is owned by an organization that is not on the exercise.",
                    $"CorrectiveActions[{a}].ResponsibleOrganizationId"));
            }

            if (action.Status == CorrectiveActionStatus.Completed && action.CompletedOn is null)
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Warning,
                    ValidationCodes.CompletedActionMissingDate,
                    "This corrective action is marked complete but has no completion date.",
                    $"CorrectiveActions[{a}].CompletedOn"));
            }
        }
    }
}
