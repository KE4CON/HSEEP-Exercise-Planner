using System.Globalization;
using Avalonia.Data.Converters;

namespace ExercisePlanner.UI.Infrastructure;

/// <summary>
/// The check mark shown on the "complex exercise" toggle on the Basics page: "✓" when on, nothing when off (the button's highlight shows the
/// state too). KE4CON Engineering Standard, STACK-DOTNET: Avalonia 12's CheckBox can stay invisible until
/// clicked (AvaloniaUI/Avalonia#20726), so toggles are ToggleButtons, and every ToggleButton gets its own
/// dedicated text converter — never another feature's.
/// </summary>
public sealed class ComplexExerciseToggleTextConverter : IValueConverter
{
    public static readonly ComplexExerciseToggleTextConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is true ? "✓" : string.Empty;

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
