using System.Globalization;
using System.Text;
using Avalonia.Data.Converters;
using ExercisePlanner.Domain;

namespace ExercisePlanner.UI.Infrastructure;

/// <summary>
/// Shows an enum value in plain language: the exercise type uses its doctrine name, everything else is
/// its PascalCase name split into words ("NonGovernmental" → "Non Governmental").
/// </summary>
public sealed class EnumDisplayConverter : IValueConverter
{
    public static readonly EnumDisplayConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
    {
        ExerciseType type => type.DoctrineName(),
        Enum e => Humanize(e.ToString()),
        _ => value?.ToString() ?? string.Empty
    };

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();

    private static string Humanize(string name)
    {
        var builder = new StringBuilder(name.Length + 4);
        for (var i = 0; i < name.Length; i++)
        {
            if (i > 0 && char.IsUpper(name[i]) && !char.IsUpper(name[i - 1]))
            {
                builder.Append(' ');
            }

            builder.Append(name[i]);
        }

        return builder.ToString();
    }
}
