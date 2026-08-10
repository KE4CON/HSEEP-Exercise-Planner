using ExercisePlanner.Domain;
using ExercisePlanner.Services;

namespace ExercisePlanner.Services.Tests;

public class CoreCapabilityCatalogTests
{
    private static readonly CoreCapabilityCatalog Catalog = CoreCapabilityCatalog.Default;

    [Fact]
    public void The_catalog_holds_all_thirty_two_core_capabilities()
    {
        Assert.Equal(CoreCapabilityIds.Count, Catalog.Capabilities.Count);
    }

    [Fact]
    public void The_catalog_and_the_id_constants_agree_exactly()
    {
        // The constants are keys into the catalog. If either side drifts, this is the guard.
        var catalogIds = Catalog.Capabilities.Select(c => c.Id).ToHashSet(StringComparer.Ordinal);
        var constantIds = CoreCapabilityIds.All.ToHashSet(StringComparer.Ordinal);

        Assert.Empty(catalogIds.Except(constantIds));
        Assert.Empty(constantIds.Except(catalogIds));
    }

    [Fact]
    public void Every_capability_id_is_unique()
    {
        Assert.Equal(
            Catalog.Capabilities.Count,
            Catalog.Capabilities.Select(c => c.Id).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Every_capability_carries_the_text_the_picker_needs()
    {
        foreach (var capability in Catalog.Capabilities)
        {
            Assert.False(string.IsNullOrWhiteSpace(capability.Name), capability.Id);
            Assert.False(string.IsNullOrWhiteSpace(capability.PlainLanguageName), capability.Id);
            Assert.False(string.IsNullOrWhiteSpace(capability.Description), capability.Id);
            Assert.NotEmpty(capability.MissionAreas);
        }
    }

    [Theory]
    [InlineData(CoreCapabilityIds.Planning)]
    [InlineData(CoreCapabilityIds.PublicInformationAndWarning)]
    [InlineData(CoreCapabilityIds.OperationalCoordination)]
    public void The_three_cross_cutting_capabilities_belong_to_all_five_mission_areas(string id)
    {
        var capability = Catalog.Get(id);

        Assert.Equal(Enum.GetValues<MissionArea>().Length, capability.MissionAreas.Count);
        foreach (var missionArea in Enum.GetValues<MissionArea>())
        {
            Assert.Contains(missionArea, capability.MissionAreas);
        }
    }

    [Fact]
    public void Infrastructure_systems_spans_response_and_recovery()
    {
        var capability = Catalog.Get(CoreCapabilityIds.InfrastructureSystems);

        Assert.Contains(MissionArea.Response, capability.MissionAreas);
        Assert.Contains(MissionArea.Recovery, capability.MissionAreas);
        Assert.Equal(2, capability.MissionAreas.Count);
    }

    [Theory]
    [InlineData(MissionArea.Prevention, 7)]
    [InlineData(MissionArea.Protection, 11)]
    [InlineData(MissionArea.Mitigation, 7)]
    [InlineData(MissionArea.Response, 15)]
    [InlineData(MissionArea.Recovery, 8)]
    public void Each_mission_area_holds_the_expected_number_of_capabilities(MissionArea missionArea, int expected)
    {
        // The National Preparedness Goal breakdown: 7 / 11 / 7 / 15 / 8, with the three
        // cross-cutting capabilities counted in every area and 32 distinct capabilities overall.
        Assert.Equal(expected, Catalog.InMissionArea(missionArea).Count);
    }

    [Fact]
    public void Every_capability_appears_in_at_least_one_mission_area_listing()
    {
        var listed = Enum.GetValues<MissionArea>()
            .SelectMany(Catalog.InMissionArea)
            .Select(c => c.Id)
            .ToHashSet(StringComparer.Ordinal);

        Assert.Equal(CoreCapabilityIds.Count, listed.Count);
    }

    [Fact]
    public void A_known_capability_is_found_by_id()
    {
        var capability = Catalog.Get(CoreCapabilityIds.OperationalCommunications);

        Assert.Equal("Operational Communications", capability.Name);
        Assert.True(Catalog.Contains(CoreCapabilityIds.OperationalCommunications));
    }

    [Fact]
    public void An_unknown_id_is_reported_rather_than_silently_ignored()
    {
        Assert.Null(Catalog.Find("not-a-capability"));
        Assert.False(Catalog.Contains("not-a-capability"));
        Assert.Throws<KeyNotFoundException>(() => Catalog.Get("not-a-capability"));
    }

    [Fact]
    public void The_catalog_is_loaded_once_and_shared()
    {
        Assert.Same(CoreCapabilityCatalog.Default, CoreCapabilityCatalog.Default);
    }
}
