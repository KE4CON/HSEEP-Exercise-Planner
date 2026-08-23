using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;
using ExercisePlanner.Services;

namespace ExercisePlanner.UI.Models;

/// <summary>
/// The mutable, bindable working copy of an exercise. The domain <see cref="Exercise"/> is immutable
/// (records), which is right for the model but awkward to two-way bind, so the UI edits this draft and
/// projects it back to an <see cref="Exercise"/> on demand (<see cref="ToExercise"/>), and loads one
/// in with <see cref="FromExercise"/>.
/// </summary>
/// <remarks>
/// Only the authoring fields the app edits today are represented. Anything the draft does not carry —
/// MSEL injects, scenario modules, evaluation guides — is simply preserved from the exercise the draft
/// was loaded from, so opening, editing the basics, and saving never silently drops the parts of an
/// exercise the UI does not yet expose.
/// </remarks>
public sealed partial class ExerciseDraft : ObservableObject
{
    private Exercise _original = new() { Name = string.Empty, Type = ExerciseType.TabletopExercise };

    [ObservableProperty] private string _name = string.Empty;
    [ObservableProperty] private ExerciseType _type = ExerciseType.TabletopExercise;
    [ObservableProperty] private bool _isComplex;
    [ObservableProperty] private string? _purpose;
    [ObservableProperty] private string? _scope;
    [ObservableProperty] private string? _threatOrHazard;
    [ObservableProperty] private string? _relevantPlans;
    [ObservableProperty] private DateTimeOffset? _startDate;
    [ObservableProperty] private DateTimeOffset? _endDate;
    [ObservableProperty] private string? _location;
    [ObservableProperty] private string? _sponsorOrganization;
    [ObservableProperty] private HandlingMarking _handling = HandlingMarking.None;
    [ObservableProperty] private string? _customHandlingText;
    [ObservableProperty] private string? _scenarioBackground;
    [ObservableProperty] private string? _scenarioDetailedNarrative;

    public ObservableCollection<MissionAreaChoice> MissionAreas { get; } =
        [.. Enum.GetValues<MissionArea>().Select(a => new MissionAreaChoice(a))];

    public ObservableCollection<ObjectiveDraft> Objectives { get; } = [];

    public ObservableCollection<OrganizationDraft> Organizations { get; } = [];

    public ObservableCollection<ParticipantDraft> Participants { get; } = [];

    public ObservableCollection<InjectDraft> Injects { get; } = [];

    public ObservableCollection<FindingDraft> Findings { get; } = [];

    public ObservableCollection<CorrectiveActionDraft> CorrectiveActions { get; } = [];

    public ObservableCollection<ModuleDraft> Modules { get; } = [];

    public ObservableCollection<ScheduleItemDraft> Schedule { get; } = [];

    /// <summary>All exercise types, for the type picker.</summary>
    public static IReadOnlyList<ExerciseType> AllTypes => ExerciseTypes.All;

    /// <summary>All handling markings, for the handling picker.</summary>
    public static IReadOnlyList<HandlingMarking> AllHandlings { get; } = Enum.GetValues<HandlingMarking>();

    /// <summary>Projects the draft back into an immutable <see cref="Exercise"/>.</summary>
    /// <remarks>
    /// Core capabilities are derived from the union of the objectives' selected capabilities, so the
    /// mapping chain stays coherent (every objective points at a capability the exercise includes)
    /// without a separate capabilities step. Targets and critical tasks authored on the original
    /// exercise are preserved.
    /// </remarks>
    public Exercise ToExercise()
    {
        var objectives = Objectives.Select(o => o.ToObjective()).ToList();
        var findings = Findings.Select(f => f.ToFinding()).ToList();

        // Capabilities are implied by what references them — the objectives and the findings — so the
        // mapping chain stays coherent without a separate capabilities step.
        var capabilityIds = objectives
            .SelectMany(o => o.CoreCapabilityIds)
            .Concat(findings.Where(f => f.CoreCapabilityId is not null).Select(f => f.CoreCapabilityId!))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        var existingCapabilities = _original.Capabilities.ToDictionary(c => c.CoreCapabilityId, StringComparer.Ordinal);

        var capabilities = capabilityIds
            .Select(id => existingCapabilities.TryGetValue(id, out var existing)
                ? existing
                : new ExerciseCapability { CoreCapabilityId = id })
            .ToList();

        return _original with
        {
            Id = _original.Id,
            Name = Name,
            Type = Type,
            IsComplex = IsComplex,
            Purpose = Blank(Purpose),
            Scope = Blank(Scope),
            ThreatOrHazard = Blank(ThreatOrHazard),
            RelevantPlans = Blank(RelevantPlans),
            StartDate = ToDateOnly(StartDate),
            EndDate = ToDateOnly(EndDate),
            Location = Blank(Location),
            SponsorOrganization = Blank(SponsorOrganization),
            Handling = Handling,
            CustomHandlingText = Blank(CustomHandlingText),
            MissionAreas = [.. MissionAreas.Where(m => m.Selected).Select(m => m.Area)],
            Objectives = [.. objectives],
            Capabilities = [.. capabilities],
            Organizations = [.. Organizations.Select(o => o.ToOrganization())],
            Participants = [.. Participants.Select(p => p.ToParticipant())],
            Injects = [.. Injects.Select(i => i.ToInject())],
            Schedule = [.. Schedule.Select(s => s.ToItem())],
            Findings = [.. findings],
            CorrectiveActions = [.. CorrectiveActions.Select(a => a.ToAction())],
            Scenario = _original.Scenario with
            {
                Background = Blank(ScenarioBackground),
                DetailedNarrative = Blank(ScenarioDetailedNarrative),
                Modules = [.. Modules.Select(m => m.ToModule())]
            }
        };
    }

    /// <summary>Loads an existing exercise into the draft for editing.</summary>
    public static ExerciseDraft FromExercise(Exercise exercise, CoreCapabilityCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(exercise);
        ArgumentNullException.ThrowIfNull(catalog);

        var draft = new ExerciseDraft
        {
            _original = exercise,
            Name = exercise.Name,
            Type = exercise.Type,
            IsComplex = exercise.IsComplex,
            Purpose = exercise.Purpose,
            Scope = exercise.Scope,
            ThreatOrHazard = exercise.ThreatOrHazard,
            RelevantPlans = exercise.RelevantPlans,
            StartDate = ToOffset(exercise.StartDate),
            EndDate = ToOffset(exercise.EndDate),
            Location = exercise.Location,
            SponsorOrganization = exercise.SponsorOrganization,
            Handling = exercise.Handling,
            CustomHandlingText = exercise.CustomHandlingText,
            ScenarioBackground = exercise.Scenario.Background,
            ScenarioDetailedNarrative = exercise.Scenario.DetailedNarrative
        };

        foreach (var choice in draft.MissionAreas)
        {
            choice.Selected = exercise.MissionAreas.Contains(choice.Area);
        }

        foreach (var objective in exercise.Objectives)
        {
            draft.Objectives.Add(ObjectiveDraft.FromObjective(objective, catalog));
        }

        foreach (var organization in exercise.Organizations)
        {
            draft.Organizations.Add(OrganizationDraft.FromOrganization(organization));
        }

        foreach (var participant in exercise.Participants)
        {
            draft.Participants.Add(ParticipantDraft.FromParticipant(participant));
        }

        foreach (var inject in exercise.Injects)
        {
            draft.Injects.Add(InjectDraft.FromInject(inject));
        }

        foreach (var finding in exercise.Findings)
        {
            draft.Findings.Add(FindingDraft.FromFinding(finding));
        }

        foreach (var action in exercise.CorrectiveActions)
        {
            draft.CorrectiveActions.Add(CorrectiveActionDraft.FromAction(action));
        }

        foreach (var module in exercise.Scenario.Modules)
        {
            draft.Modules.Add(ModuleDraft.FromModule(module));
        }

        foreach (var item in exercise.Schedule)
        {
            draft.Schedule.Add(ScheduleItemDraft.FromItem(item));
        }

        return draft;
    }

    private static string? Blank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static DateOnly? ToDateOnly(DateTimeOffset? value)
        => value is { } v ? DateOnly.FromDateTime(v.Date) : null;

    private static DateTimeOffset? ToOffset(DateOnly? value)
        => value is { } v ? new DateTimeOffset(v.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero) : null;
}

/// <summary>A mission area with a checkbox state, for the multi-select.</summary>
public sealed partial class MissionAreaChoice(MissionArea area) : ObservableObject
{
    [ObservableProperty] private bool _selected;

    public MissionArea Area { get; } = area;

    public string Name => Area.ToString();
}
