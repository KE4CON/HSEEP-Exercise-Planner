namespace ExercisePlanner.Domain;

public static class ExerciseValidation
{
    public static IReadOnlyList<string> Validate(Exercise exercise)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(exercise.Name))
        {
            errors.Add("Exercise name is required.");
        }

        if (string.IsNullOrWhiteSpace(exercise.ExerciseType))
        {
            errors.Add("Exercise type is required.");
        }

        if (exercise.StartDate > exercise.EndDate)
        {
            errors.Add("Exercise start date must be on or before the end date.");
        }

        if (exercise.Objectives.Count == 0)
        {
            errors.Add("At least one objective is required.");
        }

        foreach (var objective in exercise.Objectives)
        {
            if (string.IsNullOrWhiteSpace(objective.Title))
            {
                errors.Add("Each objective must have a title.");
            }

            if (objective.CoreCapabilities.Count == 0)
            {
                errors.Add($"Objective '{objective.Title}' must map to at least one core capability.");
            }
        }

        return errors;
    }
}
