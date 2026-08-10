namespace ExercisePlanner.Domain.Tests;

/// <summary>
/// Asserts <see cref="EquatableList{T}.Equals(EquatableList{T})"/> directly rather than through
/// <c>Assert.Equal</c>, which would compare element-wise on its own and prove nothing about the
/// type's own equality.
/// </summary>
public class EquatableListTests
{
    [Fact]
    public void Lists_with_the_same_items_in_the_same_order_are_equal()
    {
        EquatableList<string> first = ["a", "b"];
        EquatableList<string> second = ["a", "b"];

        Assert.True(first.Equals(second));
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Order_matters()
    {
        EquatableList<string> list = ["a", "b"];
        EquatableList<string> reversed = ["b", "a"];

        Assert.False(list.Equals(reversed));
    }

    [Fact]
    public void Length_matters()
    {
        EquatableList<string> list = ["a", "b"];
        EquatableList<string> shorter = ["a"];
        EquatableList<string> longer = ["a", "b", "c"];

        Assert.False(list.Equals(shorter));
        Assert.False(list.Equals(longer));
    }

    [Fact]
    public void An_empty_list_is_not_equal_to_null()
    {
        EquatableList<string> list = [];

        Assert.False(list.Equals(null));
        Assert.False(list.Equals((object?)null));
    }

    [Fact]
    public void Nested_records_compare_by_value()
    {
        EquatableList<CriticalTask> first = [new CriticalTask { Id = Guid.Empty, Description = "Task" }];
        EquatableList<CriticalTask> second = [new CriticalTask { Id = Guid.Empty, Description = "Task" }];

        Assert.True(first.Equals(second));
    }

    [Fact]
    public void A_record_holding_a_list_compares_by_value_not_by_reference()
    {
        // This is the whole reason the type exists: with a plain List<T> these two would differ.
        var first = new ExerciseObjective
        {
            Id = Guid.Empty,
            Statement = "Coordinate public information.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        };

        var second = new ExerciseObjective
        {
            Id = Guid.Empty,
            Statement = "Coordinate public information.",
            CoreCapabilityIds = [CoreCapabilityIds.PublicInformationAndWarning]
        };

        Assert.Equal(first, second);
        Assert.NotSame(first.CoreCapabilityIds, second.CoreCapabilityIds);
    }
}
