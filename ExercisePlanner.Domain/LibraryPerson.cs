namespace ExercisePlanner.Domain;

/// <summary>
/// A person in the planner's reusable people library — the cross-exercise address book they draw from
/// when staffing a new exercise.
/// </summary>
/// <remarks>
/// Deliberately holds only the durable facts about a person (who they are and how to reach them), not
/// the exercise-specific assignment (role, position, venue) — those are set when the person is added to
/// a particular exercise. Keeping the library separate from any one exercise is what lets it persist
/// across them, while each exercise file stays self-contained (a person is copied in, not referenced).
/// </remarks>
public sealed record LibraryPerson
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public required string Name { get; init; }

    public string? Title { get; init; }

    public string? OrganizationName { get; init; }

    public string? Email { get; init; }

    public string? Phone { get; init; }
}
