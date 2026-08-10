namespace ExercisePlanner.Domain.Tests;

public class CoreCapabilityIdsTests
{
    [Fact]
    public void There_are_thirty_two_distinct_core_capability_ids()
    {
        Assert.Equal(CoreCapabilityIds.Count, CoreCapabilityIds.All.Count);
        Assert.Equal(32, CoreCapabilityIds.Count);
        Assert.Equal(CoreCapabilityIds.All.Count, CoreCapabilityIds.All.Distinct().Count());
    }

    [Fact]
    public void Every_id_is_a_lowercase_slug()
    {
        foreach (var id in CoreCapabilityIds.All)
        {
            Assert.False(string.IsNullOrWhiteSpace(id));
            Assert.Equal(id.ToLowerInvariant(), id);
            Assert.DoesNotContain(' ', id);
        }
    }
}
