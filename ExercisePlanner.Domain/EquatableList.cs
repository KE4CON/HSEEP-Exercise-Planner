namespace ExercisePlanner.Domain;

/// <summary>
/// A list with value (structural) equality.
/// </summary>
/// <remarks>
/// Records get value semantics for free, but a <see cref="List{T}"/> member compares by reference,
/// which would silently break the save → load → equal persistence round-trip and any future
/// change-detection built on record equality. Using this type for every collection on a domain
/// record keeps the whole model genuinely value-comparable.
/// </remarks>
public sealed class EquatableList<T> : List<T>, IEquatable<EquatableList<T>>
{
    public EquatableList()
    {
    }

    public EquatableList(IEnumerable<T> collection) : base(collection)
    {
    }

    public bool Equals(EquatableList<T>? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (Count != other.Count)
        {
            return false;
        }

        for (var i = 0; i < Count; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(this[i], other[i]))
            {
                return false;
            }
        }

        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as EquatableList<T>);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var item in this)
        {
            hash.Add(item);
        }

        return hash.ToHashCode();
    }
}
