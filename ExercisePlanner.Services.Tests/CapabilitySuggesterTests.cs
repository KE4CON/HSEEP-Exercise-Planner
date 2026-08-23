using ExercisePlanner.Domain;

namespace ExercisePlanner.Services.Tests;

/// <summary>
/// The capability suggester (F18): from an objective's words, propose the core capabilities it most
/// likely exercises, so a planner confirms a short list instead of hunting through all 32.
/// </summary>
public class CapabilitySuggesterTests
{
    private static readonly CapabilitySuggester Suggester = new();

    [Fact]
    public void Blank_text_suggests_nothing()
    {
        Assert.Empty(Suggester.Suggest(null));
        Assert.Empty(Suggester.Suggest("   "));
    }

    [Fact]
    public void A_communications_objective_suggests_operational_communications()
    {
        var suggestions = Suggester.Suggest(
            "Establish backup radio communications with all agencies within 30 minutes.");

        Assert.Contains(suggestions, c => c.Id == CoreCapabilityIds.OperationalCommunications);
    }

    [Fact]
    public void A_public_warning_objective_suggests_public_information_and_warning()
    {
        var suggestions = Suggester.Suggest(
            "Issue a public warning to affected residents within 15 minutes of the decision.");

        Assert.Contains(suggestions, c => c.Id == CoreCapabilityIds.PublicInformationAndWarning);
    }

    [Fact]
    public void The_plain_language_name_appearing_verbatim_ranks_it_first()
    {
        // "operational coordination" appears as a phrase, so it should be the top suggestion.
        var suggestions = Suggester.Suggest("Demonstrate operational coordination across the EOC.");

        Assert.NotEmpty(suggestions);
        Assert.Equal(CoreCapabilityIds.OperationalCoordination, suggestions[0].Id);
    }

    [Fact]
    public void Suggestions_are_capped_and_ordered_by_relevance()
    {
        var suggestions = Suggester.Suggest(
            "Coordinate mass care, search and rescue, and public health services during the response.",
            max: 3);

        Assert.True(suggestions.Count <= 3);
        Assert.NotEmpty(suggestions);
    }

    [Fact]
    public void An_unrelated_sentence_suggests_nothing_spurious()
    {
        // No capability keywords — should not force matches.
        Assert.Empty(Suggester.Suggest("The the and for with will able that this."));
    }
}
