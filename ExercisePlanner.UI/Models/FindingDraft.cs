using CommunityToolkit.Mvvm.ComponentModel;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Models;

/// <summary>A bindable AAR finding — a strength or an area for improvement.</summary>
public sealed partial class FindingDraft : ObservableObject
{
    [ObservableProperty] private FindingKind _kind = FindingKind.AreaForImprovement;
    [ObservableProperty] private string _description = string.Empty;
    [ObservableProperty] private string? _analysis;
    [ObservableProperty] private Guid? _objectiveId;
    [ObservableProperty] private string? _coreCapabilityId;
    [ObservableProperty] private string? _reference;

    public Guid Id { get; private init; } = Guid.NewGuid();

    /// <summary>A short label for the list (kind + first words of the description).</summary>
    public string ListLabel => $"{(Kind == FindingKind.Strength ? "＋" : "△")} {Description}";

    public static IReadOnlyList<FindingKind> AllKinds { get; } = Enum.GetValues<FindingKind>();

    public static FindingDraft FromFinding(Finding finding) => new()
    {
        Id = finding.Id,
        Kind = finding.Kind,
        Description = finding.Description,
        Analysis = finding.Analysis,
        ObjectiveId = finding.ObjectiveId,
        CoreCapabilityId = finding.CoreCapabilityId,
        Reference = finding.Reference
    };

    public Finding ToFinding() => new()
    {
        Id = Id,
        Kind = Kind,
        Description = string.IsNullOrWhiteSpace(Description) ? "(finding)" : Description.Trim(),
        Analysis = Trim(Analysis),
        ObjectiveId = ObjectiveId,
        CoreCapabilityId = string.IsNullOrWhiteSpace(CoreCapabilityId) ? null : CoreCapabilityId,
        Reference = Trim(Reference)
    };

    partial void OnKindChanged(FindingKind value) => OnPropertyChanged(nameof(ListLabel));

    partial void OnDescriptionChanged(string value) => OnPropertyChanged(nameof(ListLabel));

    private static string? Trim(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

/// <summary>An id/name pair for a capability picker.</summary>
public sealed record CapabilityRef(string Id, string Name);
