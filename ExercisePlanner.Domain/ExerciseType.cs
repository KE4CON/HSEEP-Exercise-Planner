namespace ExercisePlanner.Domain;

/// <summary>
/// The seven HSEEP exercise types, ordered simple → complex within each family.
/// Per decision F13 this is changeable at any time without starting over, so nothing in the model
/// may be discarded when it changes.
/// </summary>
public enum ExerciseType
{
    Seminar,
    Workshop,
    TabletopExercise,
    Game,
    Drill,
    FunctionalExercise,
    FullScaleExercise
}

/// <summary>
/// The two HSEEP exercise families. Discussion-based exercises discuss and develop plans;
/// operations-based exercises validate execution. The family drives which documents are required.
/// </summary>
public enum ExerciseDeliveryFamily
{
    DiscussionBased,
    OperationsBased
}

public static class ExerciseTypes
{
    /// <summary>Every exercise type, in doctrine order (simple → complex).</summary>
    public static IReadOnlyList<ExerciseType> All { get; } =
    [
        ExerciseType.Seminar,
        ExerciseType.Workshop,
        ExerciseType.TabletopExercise,
        ExerciseType.Game,
        ExerciseType.Drill,
        ExerciseType.FunctionalExercise,
        ExerciseType.FullScaleExercise
    ];

    public static ExerciseDeliveryFamily Family(this ExerciseType type) => type switch
    {
        ExerciseType.Seminar or
        ExerciseType.Workshop or
        ExerciseType.TabletopExercise or
        ExerciseType.Game => ExerciseDeliveryFamily.DiscussionBased,

        ExerciseType.Drill or
        ExerciseType.FunctionalExercise or
        ExerciseType.FullScaleExercise => ExerciseDeliveryFamily.OperationsBased,

        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown exercise type.")
    };

    public static bool IsDiscussionBased(this ExerciseType type)
        => type.Family() == ExerciseDeliveryFamily.DiscussionBased;

    public static bool IsOperationsBased(this ExerciseType type)
        => type.Family() == ExerciseDeliveryFamily.OperationsBased;

    /// <summary>
    /// The doctrine name, as it should appear in a generated document. This is HSEEP terminology,
    /// not user-interface copy — plain-language labels belong in the UI layer (see F14).
    /// </summary>
    public static string DoctrineName(this ExerciseType type) => type switch
    {
        ExerciseType.Seminar => "Seminar",
        ExerciseType.Workshop => "Workshop",
        ExerciseType.TabletopExercise => "Tabletop Exercise",
        ExerciseType.Game => "Game",
        ExerciseType.Drill => "Drill",
        ExerciseType.FunctionalExercise => "Functional Exercise",
        ExerciseType.FullScaleExercise => "Full-Scale Exercise",
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown exercise type.")
    };

    /// <summary>The doctrine abbreviation, where one exists (TTX, FE, FSE).</summary>
    public static string? DoctrineAbbreviation(this ExerciseType type) => type switch
    {
        ExerciseType.TabletopExercise => "TTX",
        ExerciseType.FunctionalExercise => "FE",
        ExerciseType.FullScaleExercise => "FSE",
        _ => null
    };
}
