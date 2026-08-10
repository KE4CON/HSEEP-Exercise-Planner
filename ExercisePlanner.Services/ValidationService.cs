using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

public sealed class ValidationService
{
    public IReadOnlyList<string> Validate(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        return ExerciseValidation.Validate(exercise);
    }
}
