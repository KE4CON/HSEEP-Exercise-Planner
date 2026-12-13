namespace ExercisePlanner.DocGen.Tests;

/// <summary>
/// File names must be safe on Windows even when the program runs on Linux or macOS (whose own rules allow
/// ':' '?' '*' and friends). Found 2026-12-12 when CI first ran the suite on Linux.
/// </summary>
public class SafeFileNameTests
{
    [Theory]
    [InlineData("Tabletop: Winter Storm", "Tabletop_ Winter Storm")]
    [InlineData("What? <Who> \"Why\" a|b*c", "What_ _Who_ _Why_ a_b_c")]
    [InlineData("Region 1/Region 2\\Annex", "Region 1_Region 2_Annex")]
    [InlineData("  padded name  ", "padded name")]
    [InlineData("tab\there", "tab_here")]
    public void Clean_ReplacesEveryCharacterWindowsForbids_OnEverySystem(string input, string expected)
        => Assert.Equal(expected, SafeFileName.Clean(input));

    [Fact]
    public void Clean_LeavesOrdinaryNamesAlone()
        => Assert.Equal("Full-Scale Exercise 2027 (Draft) – v2.1", SafeFileName.Clean("Full-Scale Exercise 2027 (Draft) – v2.1"));
}
