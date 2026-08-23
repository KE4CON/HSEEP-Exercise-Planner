using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.Domain;
using ExercisePlanner.Services;
using ExercisePlanner.UI.Infrastructure;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>Step 5 — review validation, see the document set, and generate.</summary>
public sealed partial class GenerateViewModel : StepViewModel
{
    private readonly DocumentService? _documents;
    private readonly ValidationService _validation;
    private readonly IStoragePrompts _prompts;

    [ObservableProperty] private string? _outputFolder;
    [ObservableProperty] private bool _includeOptional;
    [ObservableProperty] private string _statusMessage = string.Empty;

    public GenerateViewModel(
        ExerciseDraft draft,
        DocumentService? documents,
        ValidationService validation,
        IStoragePrompts prompts) : base(draft)
    {
        _documents = documents;
        _validation = validation;
        _prompts = prompts;

        if (_documents is null)
        {
            StatusMessage = "The FEMA template library was not found, so documents cannot be generated. "
                + "Place the templates/hseep-2020 folder next to the application.";
        }
    }

    public override string Title => "Generate";

    public override string Description =>
        "Review any warnings, then generate the documents your exercise type needs. Warnings never block "
        + "you — they are guidance.";

    /// <summary>The documents this exercise calls for, and whether the app can produce each.</summary>
    public ObservableCollection<DocumentPlanRow> Plan { get; } = [];

    /// <summary>Validation errors and warnings for the current exercise.</summary>
    public ObservableCollection<IssueRow> Issues { get; } = [];

    public bool TemplatesAvailable => _documents is not null;

    /// <summary>Recomputes the plan and the validation issues from the current draft.</summary>
    [RelayCommand]
    public void Refresh()
    {
        var exercise = Draft.ToExercise();

        Issues.Clear();
        foreach (var issue in _validation.Validate(exercise))
        {
            Issues.Add(new IssueRow(issue));
        }

        Plan.Clear();
        if (_documents is not null)
        {
            foreach (var item in _documents.PlanFor(exercise))
            {
                Plan.Add(new DocumentPlanRow(item));
            }
        }
    }

    [RelayCommand]
    private async Task Generate()
    {
        if (_documents is null)
        {
            return;
        }

        var folder = OutputFolder ?? await _prompts.PickFolderAsync();
        if (folder is null)
        {
            return;
        }

        OutputFolder = folder;

        try
        {
            var written = await _documents.GenerateToDirectoryAsync(Draft.ToExercise(), folder, IncludeOptional);
            StatusMessage = written.Count == 0
                ? "Nothing to generate yet — add objectives and details first."
                : $"Generated {written.Count} document(s) into {folder}.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Generation failed: {exception.Message}";
        }

        Refresh();
    }
}

/// <summary>One row of the document plan, for display.</summary>
public sealed class DocumentPlanRow(DocumentPlanItem item)
{
    public string Document { get; } = DocumentService.ShortLabel(item.Type);

    public string Requirement { get; } = item.IsRequired ? "Required" : item.Requirement.ToString();

    public string Status { get; } = item.IsSupported
        ? (item.IsRequired ? "Will generate" : "Optional")
        : "Not yet supported";
}

/// <summary>One validation issue, for display.</summary>
public sealed class IssueRow(ValidationIssue issue)
{
    public string Severity { get; } = issue.Severity.ToString();

    public string Message { get; } = issue.Message;

    public string? Where { get; } = issue.Path;

    public bool IsError { get; } = issue.Severity == ValidationSeverity.Error;
}
