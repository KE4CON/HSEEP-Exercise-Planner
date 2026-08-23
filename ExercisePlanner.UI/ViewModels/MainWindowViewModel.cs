using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExercisePlanner.DocGen;
using ExercisePlanner.Services;
using ExercisePlanner.UI.Infrastructure;
using ExercisePlanner.UI.Models;

namespace ExercisePlanner.UI.ViewModels;

/// <summary>
/// The shell: owns the exercise draft and the wizard steps, and the file commands (New/Open/Save).
/// </summary>
public sealed partial class MainWindowViewModel : ViewModelBase
{
    private readonly CoreCapabilityCatalog _catalog = CoreCapabilityCatalog.Default;
    private readonly IExerciseStore _store = new ExerciseStore();
    private readonly ValidationService _validation = new();
    private readonly PeopleLibraryStore _peopleLibrary = new();
    private readonly DocumentService? _documents;
    private readonly IStoragePrompts _prompts;

    [ObservableProperty] private ExerciseDraft _draft = new();
    [ObservableProperty] private StepViewModel? _currentStep;
    [ObservableProperty] private string _statusMessage = string.Empty;
    [ObservableProperty] private string? _currentFilePath;

    /// <summary>Design-time constructor (used by the XAML previewer only).</summary>
    public MainWindowViewModel() : this(new NullStoragePrompts())
    {
    }

    public MainWindowViewModel(IStoragePrompts prompts)
    {
        _prompts = prompts;

        var libraryPath = TemplateLibraryLocator.Locate();
        _documents = libraryPath is null
            ? null
            : new DocumentService(new FileSystemTemplateSource(libraryPath), _catalog);

        BuildSteps();
        StatusMessage = _documents is null
            ? "New exercise. (Template library not found — you can author and save, but not generate yet.)"
            : "New exercise.";
    }

    public string Title => "HSEEP Exercise Planner";

    public ObservableCollection<StepViewModel> Steps { get; } = [];

    private void BuildSteps()
    {
        Steps.Clear();
        Steps.Add(new BasicsViewModel(Draft));
        Steps.Add(new ObjectivesViewModel(Draft, _catalog));
        Steps.Add(new OrganizationsViewModel(Draft, _peopleLibrary));
        Steps.Add(new ScenarioViewModel(Draft));
        Steps.Add(new ModulesViewModel(Draft));
        Steps.Add(new ScheduleViewModel(Draft));
        Steps.Add(new InjectsViewModel(Draft));
        Steps.Add(new FindingsViewModel(Draft, _catalog));
        Steps.Add(new GenerateViewModel(Draft, _documents, _validation, _prompts));
        Steps.Add(new HelpViewModel(Draft));
        CurrentStep = Steps[0];
    }

    partial void OnCurrentStepChanged(StepViewModel? value)
    {
        // Recompute validation and the document plan whenever the Generate step is shown.
        if (value is GenerateViewModel generate)
        {
            generate.Refresh();
        }
    }

    [RelayCommand]
    private void New()
    {
        Draft = new ExerciseDraft();
        CurrentFilePath = null;
        BuildSteps();
        StatusMessage = "New exercise.";
    }

    [RelayCommand]
    private void NewFromExample()
    {
        // Start from a complete, worked example so a newcomer learns by seeing a finished exercise
        // rather than a blank page (F16).
        Draft = ExerciseDraft.FromExercise(ExampleExercise.Build(), _catalog);
        CurrentFilePath = null;
        BuildSteps();
        StatusMessage = "Loaded the worked example — edit it into your own exercise, or explore how it fits together.";
    }

    [RelayCommand]
    private async Task Open()
    {
        var path = await _prompts.OpenExercisePathAsync();
        if (path is null)
        {
            return;
        }

        try
        {
            var exercise = await _store.LoadAsync(path);
            Draft = ExerciseDraft.FromExercise(exercise, _catalog);
            CurrentFilePath = path;
            BuildSteps();
            StatusMessage = $"Opened {Path.GetFileName(path)}.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Could not open that file: {exception.Message}";
        }
    }

    [RelayCommand]
    private Task Save() => SaveToAsync(CurrentFilePath);

    [RelayCommand]
    private Task SaveAs() => SaveToAsync(null);

    private async Task SaveToAsync(string? path)
    {
        path ??= await _prompts.SaveExercisePathAsync(SuggestedFileName());
        if (path is null)
        {
            return;
        }

        try
        {
            await _store.SaveAsync(Draft.ToExercise(), path);
            CurrentFilePath = path;
            StatusMessage = $"Saved {Path.GetFileName(path)}.";
        }
        catch (Exception exception)
        {
            StatusMessage = $"Could not save: {exception.Message}";
        }
    }

    private string SuggestedFileName()
    {
        var name = string.IsNullOrWhiteSpace(Draft.Name) ? "Exercise" : Draft.Name.Trim();
        return $"{name}.hseep";
    }
}
