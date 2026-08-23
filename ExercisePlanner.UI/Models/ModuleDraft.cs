using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Models;

/// <summary>
/// A bindable scenario module for a discussion-based exercise: a slice of scenario, the key issues it
/// raises, and the discussion questions that follow.
/// </summary>
/// <remarks>
/// Deliberately kept simple (the "never overwhelm" goal): key issues and discussion questions are each
/// edited as one-per-line text. Questions are treated as one all-participants set — the functional-group
/// grouping is an advanced case left for later. The module's scenario events and objective links are
/// preserved from the loaded module rather than dropped.
/// </remarks>
public sealed partial class ModuleDraft : ObservableObject
{
    private ScenarioModule _original = new() { Title = string.Empty };

    [ObservableProperty] private string _title = string.Empty;
    [ObservableProperty] private string _keyIssuesText = string.Empty;
    [ObservableProperty] private string _questionsText = string.Empty;

    public Guid Id { get; private init; } = Guid.NewGuid();

    public static ModuleDraft Create() => new() { Title = "New module" };

    public static ModuleDraft FromModule(ScenarioModule module) => new()
    {
        _original = module,
        Id = module.Id,
        Title = module.Title,
        KeyIssuesText = string.Join(Environment.NewLine, module.KeyIssues),
        QuestionsText = string.Join(
            Environment.NewLine,
            module.Discussions.SelectMany(d => d.Questions))
    };

    public ScenarioModule ToModule()
    {
        var questions = Lines(QuestionsText);

        return _original with
        {
            Id = Id,
            Title = string.IsNullOrWhiteSpace(Title) ? "(module)" : Title.Trim(),
            KeyIssues = [.. Lines(KeyIssuesText)],
            Discussions = questions.Count == 0
                ? []
                : [new ModuleDiscussion { FunctionalGroupId = null, Questions = [.. questions] }]
        };
    }

    private static List<string> Lines(string text) =>
    [
        .. text.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ];
}
