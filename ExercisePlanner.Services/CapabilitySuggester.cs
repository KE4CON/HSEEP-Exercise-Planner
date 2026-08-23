using System.Text.RegularExpressions;
using ExercisePlanner.Domain;

namespace ExercisePlanner.Services;

/// <summary>
/// Suggests the core capabilities an objective is most likely exercising, from the words of the
/// objective itself — so a planner confirms a short list instead of hunting through all 32 (F18).
/// </summary>
/// <remarks>
/// The match is deliberately simple and explainable: it scores each capability by how many of its own
/// distinctive words (from its names and description) appear in the objective text, with a strong
/// boost when the capability's plain-language name appears as a phrase. It is guidance, not a decision
/// — the planner always confirms.
/// </remarks>
public sealed class CapabilitySuggester
{
    private static readonly Regex WordPattern = new(@"[a-z0-9]+",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    // Common words that carry no capability signal.
    private static readonly HashSet<string> StopWords = new(StringComparer.Ordinal)
    {
        "the", "and", "for", "with", "will", "able", "that", "this", "from", "into", "within",
        "our", "their", "there", "which", "when", "what", "who", "how", "all", "any", "each",
        "exercise", "objective", "objectives", "capability", "capabilities", "minutes", "hours",
        "end", "decision", "response", "responses", "provide", "ensure", "conduct", "using", "use",
        "personnel", "staff", "team", "teams", "county", "city", "state", "local", "agency", "agencies"
    };

    private readonly CoreCapabilityCatalog _catalog;

    public CapabilitySuggester(CoreCapabilityCatalog? catalog = null)
        => _catalog = catalog ?? CoreCapabilityCatalog.Default;

    /// <summary>
    /// The capabilities most likely exercised by <paramref name="objectiveText"/>, best first, at most
    /// <paramref name="max"/>. Empty when the text gives nothing to go on.
    /// </summary>
    public IReadOnlyList<CoreCapability> Suggest(string? objectiveText, int max = 5)
    {
        if (string.IsNullOrWhiteSpace(objectiveText))
        {
            return [];
        }

        var text = objectiveText.ToLowerInvariant();
        var words = Tokenize(text);
        if (words.Count == 0)
        {
            return [];
        }

        var scored = new List<(CoreCapability Capability, int Score)>();

        foreach (var capability in _catalog.Capabilities)
        {
            var score = 0;

            // Strong signal: the capability's name (formal or plain-language) appears verbatim.
            if (text.Contains(capability.Name.ToLowerInvariant(), StringComparison.Ordinal) ||
                text.Contains(capability.PlainLanguageName.ToLowerInvariant(), StringComparison.Ordinal))
            {
                score += 10;
            }

            // Otherwise, count the capability's own distinctive words that appear in the objective.
            foreach (var keyword in DistinctiveWords(capability))
            {
                if (words.Contains(keyword))
                {
                    score += 2;
                }
            }

            if (score > 0)
            {
                scored.Add((capability, score));
            }
        }

        return
        [
            .. scored
                .OrderByDescending(s => s.Score)
                .ThenBy(s => s.Capability.Name, StringComparer.Ordinal)
                .Take(max)
                .Select(s => s.Capability)
        ];
    }

    private static HashSet<string> Tokenize(string text)
        => [.. WordPattern.Matches(text)
            .Select(m => m.Value)
            .Where(w => w.Length >= 4 && !StopWords.Contains(w))];

    private static IEnumerable<string> DistinctiveWords(CoreCapability capability)
        => Tokenize($"{capability.Name} {capability.PlainLanguageName} {capability.Description}".ToLowerInvariant());
}
