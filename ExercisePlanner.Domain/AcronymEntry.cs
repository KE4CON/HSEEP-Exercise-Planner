namespace ExercisePlanner.Domain;

/// <summary>An entry in a document's acronym appendix.</summary>
public sealed record AcronymEntry
{
    public required string Acronym { get; init; }

    public required string Term { get; init; }
}

/// <summary>
/// Builds the acronym list for a document from the exercise itself, so the planner does not retype
/// abbreviations they have already entered.
/// </summary>
/// <remarks>
/// Derived entries come from the organizations' own acronyms and the exercise type's doctrine
/// abbreviation. Anything the planner has written in <see cref="Exercise.Acronyms"/> wins over a
/// derived entry with the same acronym, so the automatic list is a starting point rather than a
/// straitjacket. FEMA's own templates already pre-fill the generic HSEEP terms (HSEEP, SitMan, TTX),
/// so there is no glossary to bundle here.
/// </remarks>
public static class ExerciseAcronyms
{
    /// <summary>The acronym list for <paramref name="exercise"/>, sorted and de-duplicated.</summary>
    public static IReadOnlyList<AcronymEntry> For(Exercise exercise)
    {
        ArgumentNullException.ThrowIfNull(exercise);

        var byAcronym = new Dictionary<string, AcronymEntry>(StringComparer.OrdinalIgnoreCase);

        foreach (var organization in exercise.Organizations)
        {
            if (!string.IsNullOrWhiteSpace(organization.Acronym))
            {
                byAcronym.TryAdd(
                    organization.Acronym,
                    new AcronymEntry { Acronym = organization.Acronym, Term = organization.Name });
            }
        }

        if (exercise.Type.DoctrineAbbreviation() is { } abbreviation)
        {
            byAcronym.TryAdd(
                abbreviation,
                new AcronymEntry { Acronym = abbreviation, Term = exercise.Type.DoctrineName() });
        }

        // The planner's own entries take precedence over anything derived.
        foreach (var entry in exercise.Acronyms)
        {
            byAcronym[entry.Acronym] = entry;
        }

        return [.. byAcronym.Values.OrderBy(e => e.Acronym, StringComparer.OrdinalIgnoreCase)];
    }
}
