using ExercisePlanner.Domain;

namespace ExercisePlanner.Services.Tests;

/// <summary>The reusable people library store: a forgiving, local JSON round-trip.</summary>
public class PeopleLibraryStoreTests : IDisposable
{
    private readonly string _path = Path.Combine(
        Path.GetTempPath(), "hseep-people-" + Guid.NewGuid().ToString("N"), "people-library.json");

    public void Dispose()
    {
        var directory = Path.GetDirectoryName(_path);
        if (directory is not null && Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void A_missing_library_reads_as_empty()
    {
        var store = new PeopleLibraryStore(_path);
        Assert.Empty(store.Load());
    }

    [Fact]
    public void Saved_people_round_trip_and_come_back_sorted_by_name()
    {
        var store = new PeopleLibraryStore(_path);

        store.Save(
        [
            new LibraryPerson { Name = "Sam Okafor", Email = "sam@example.org" },
            new LibraryPerson { Name = "Alex Rivera", Title = "Coordinator", OrganizationName = "MCEMA" }
        ]);

        var loaded = store.Load();

        Assert.Equal(2, loaded.Count);
        Assert.Equal("Alex Rivera", loaded[0].Name);   // sorted
        Assert.Equal("Sam Okafor", loaded[1].Name);
        Assert.Equal("Coordinator", loaded[0].Title);
        Assert.Equal("MCEMA", loaded[0].OrganizationName);
        Assert.Equal("sam@example.org", loaded[1].Email);
    }

    [Fact]
    public void Saving_replaces_the_previous_contents()
    {
        var store = new PeopleLibraryStore(_path);
        store.Save([new LibraryPerson { Name = "First Person" }]);
        store.Save([new LibraryPerson { Name = "Second Person" }]);

        var loaded = store.Load();

        Assert.Single(loaded);
        Assert.Equal("Second Person", loaded[0].Name);
    }

    [Fact]
    public void A_corrupt_library_reads_as_empty_rather_than_throwing()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, "{ this is not valid json");

        var store = new PeopleLibraryStore(_path);
        Assert.Empty(store.Load());
    }
}
