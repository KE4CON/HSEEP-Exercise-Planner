using System.Text.RegularExpressions;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>
/// Stable codes for the judgement-based checks, so the UI and tests never match on message text.
/// </summary>
/// <remarks>
/// These are distinct from <see cref="ValidationCodes"/> (the domain's structural checks) — they name
/// advice, not invariants. Everything here is a <see cref="ValidationSeverity.Warning"/>: it never
/// blocks the planner, it teaches (F10/F11).
/// </remarks>
public static class QualityValidationCodes
{
    public const string NoObjectives = "objectives.none";
    public const string ObjectiveNoCapability = "objective.no-capability";
    public const string ObjectiveNotMeasurable = "objective.smart.not-measurable";
    public const string ObjectiveNotTimeBound = "objective.smart.not-time-bound";
    public const string ObjectiveTooVague = "objective.smart.too-vague";
    public const string CapabilityNoObjective = "capability.no-objective";
    public const string CapabilityNotExercised = "capability.not-exercised-by-inject";
}

/// <summary>
/// The judgement layer of validation: SMART-objective advice and coverage warnings across the mapping
/// chain. Pairs with the domain's <see cref="ExerciseValidator"/> (structure and references) — this
/// service adds the checks that are advice rather than invariants (D5).
/// </summary>
/// <remarks>
/// Everything this service raises is a warning. The product's north star is that a planner never feels
/// blocked or overwhelmed (F10) and is taught the doctrine as they go (F11), so coverage gaps and
/// weak objectives are surfaced as guidance, never as errors that stop them saving or generating.
/// </remarks>
public sealed class ValidationService
{
    // Measurability: a digit, a percentage, or a quantifier that implies a countable target.
    private static readonly Regex MeasurablePattern = new(
        @"\d|%|\b(percent|all|every|each|no more than|at least|fewer than|100%|zero)\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    // Time-bound: a deadline or a duration.
    private static readonly Regex TimeBoundPattern = new(
        @"\b(within|by the end|by end of|no later than|before the end|minute|minutes|hour|hours|"
        + @"day|days|week|weeks|by \d|january|february|march|april|may|june|july|august|september|"
        + @"october|november|december)\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private const int VagueWordThreshold = 6;

    private readonly CoreCapabilityCatalog _catalog;

    public ValidationService(CoreCapabilityCatalog? catalog = null)
        => _catalog = catalog ?? CoreCapabilityCatalog.Default;

    /// <summary>
    /// The full picture: the domain's structural and referential errors, followed by this service's
    /// judgement warnings. What the UI shows against the whole exercise.
    /// </summary>
    public IReadOnlyList<ValidationIssue> Validate(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        return [.. ExerciseValidator.Validate(exercise), .. Review(exercise)];
    }

    /// <summary>
    /// The judgement warnings only — SMART-objective advice and coverage gaps. Separated so the UI
    /// can present "quality" guidance distinctly from "this contradicts itself" errors.
    /// </summary>
    public IReadOnlyList<ValidationIssue> Review(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var issues = new List<ValidationIssue>();

        ReviewObjectives(exercise, issues);
        ReviewCoverage(exercise, issues);

        return issues;
    }

    private static void ReviewObjectives(Exercise exercise, List<ValidationIssue> issues)
    {
        if (exercise.Objectives.Count == 0)
        {
            issues.Add(new ValidationIssue(
                ValidationSeverity.Warning,
                QualityValidationCodes.NoObjectives,
                "This exercise has no objectives yet. Objectives are what everything else — capabilities, "
                + "scenario, evaluation — is built from.",
                nameof(Exercise.Objectives)));
            return;
        }

        for (var i = 0; i < exercise.Objectives.Count; i++)
        {
            var objective = exercise.Objectives[i];
            var statement = objective.Statement ?? string.Empty;

            // An empty statement is already a structural error; don't pile SMART advice on top.
            if (string.IsNullOrWhiteSpace(statement))
            {
                continue;
            }

            if (objective.CoreCapabilityIds.Count == 0)
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Warning,
                    QualityValidationCodes.ObjectiveNoCapability,
                    "This objective isn't linked to a core capability yet. Linking it is what lets the "
                    + "exercise be evaluated against doctrine.",
                    $"Objectives[{i}].CoreCapabilityIds"));
            }

            if (WordCount(statement) < VagueWordThreshold)
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Warning,
                    QualityValidationCodes.ObjectiveTooVague,
                    "This objective is very short — a specific objective usually names who does what. "
                    + "Consider spelling it out.",
                    $"Objectives[{i}].Statement"));
            }

            if (!MeasurablePattern.IsMatch(statement))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Warning,
                    QualityValidationCodes.ObjectiveNotMeasurable,
                    "This objective may not be measurable — consider adding a number or target so you "
                    + "can tell whether it was met (e.g. \"within 30 minutes\", \"all agencies\").",
                    $"Objectives[{i}].Statement"));
            }

            if (!TimeBoundPattern.IsMatch(statement))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Warning,
                    QualityValidationCodes.ObjectiveNotTimeBound,
                    "This objective may not be time-bound — consider saying by when it should happen "
                    + "(e.g. \"within 15 minutes of the decision\").",
                    $"Objectives[{i}].Statement"));
            }
        }
    }

    private void ReviewCoverage(Exercise exercise, List<ValidationIssue> issues)
    {
        var mappedCapabilityIds = exercise.Objectives
            .SelectMany(o => o.CoreCapabilityIds)
            .ToHashSet(StringComparer.Ordinal);

        // A capability the exercise carries but no objective points at: it will be exercised with no
        // objective to evaluate it against.
        for (var i = 0; i < exercise.Capabilities.Count; i++)
        {
            var capabilityId = exercise.Capabilities[i].CoreCapabilityId;

            if (!mappedCapabilityIds.Contains(capabilityId))
            {
                issues.Add(new ValidationIssue(
                    ValidationSeverity.Warning,
                    QualityValidationCodes.CapabilityNoObjective,
                    $"{CapabilityName(capabilityId)} is in the exercise but no objective points at it. "
                    + "Every capability should trace back to an objective.",
                    $"Capabilities[{i}]"));
            }
        }

        // A capability that no inject exercises — only meaningful once the MSEL has injects, or an
        // exercise with no injects would flag every capability as uncovered.
        if (exercise.Injects.Count > 0)
        {
            var exercisedByInject = ExercisedCapabilityIds(exercise);

            for (var i = 0; i < exercise.Capabilities.Count; i++)
            {
                var capabilityId = exercise.Capabilities[i].CoreCapabilityId;

                if (!exercisedByInject.Contains(capabilityId))
                {
                    issues.Add(new ValidationIssue(
                        ValidationSeverity.Warning,
                        QualityValidationCodes.CapabilityNotExercised,
                        $"{CapabilityName(capabilityId)} is never exercised by an inject in the MSEL. "
                        + "Consider adding an inject that drives it, or the exercise won't test it.",
                        $"Capabilities[{i}]"));
                }
            }
        }
    }

    /// <summary>The capability ids an inject drives — via its critical task or its objective.</summary>
    private static HashSet<string> ExercisedCapabilityIds(Exercise exercise)
    {
        var taskToCapability = new Dictionary<Guid, string>();
        foreach (var capability in exercise.Capabilities)
        {
            foreach (var target in capability.Targets)
            {
                foreach (var task in target.CriticalTasks)
                {
                    taskToCapability[task.Id] = capability.CoreCapabilityId;
                }
            }
        }

        var objectiveToCapabilities = exercise.Objectives
            .ToDictionary(o => o.Id, o => o.CoreCapabilityIds);

        var exercised = new HashSet<string>(StringComparer.Ordinal);

        foreach (var inject in exercise.Injects)
        {
            if (inject.CriticalTaskId is { } taskId && taskToCapability.TryGetValue(taskId, out var byTask))
            {
                exercised.Add(byTask);
            }

            if (inject.ObjectiveId is { } objectiveId &&
                objectiveToCapabilities.TryGetValue(objectiveId, out var byObjective))
            {
                foreach (var capabilityId in byObjective)
                {
                    exercised.Add(capabilityId);
                }
            }
        }

        return exercised;
    }

    private string CapabilityName(string capabilityId)
        => _catalog.Find(capabilityId)?.Name ?? capabilityId;

    private static int WordCount(string text)
        => text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
}
