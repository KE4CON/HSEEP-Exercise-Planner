using Avalonia.Controls;
using Avalonia.Controls.Templates;
using ExercisePlanner.UI.ViewModels;

namespace ExercisePlanner.UI;

/// <summary>
/// Maps a view model to its view by naming convention: <c>…ViewModels.FooViewModel</c> is rendered by
/// <c>…Views.FooView</c>. This is what lets the wizard swap steps just by changing the current view
/// model.
/// </summary>
public sealed class ViewLocator : IDataTemplate
{
    public Control Build(object? data)
    {
        if (data is null)
        {
            return new TextBlock { Text = "No content." };
        }

        var name = data.GetType().FullName!
            .Replace("ViewModels", "Views", StringComparison.Ordinal)
            .Replace("ViewModel", "View", StringComparison.Ordinal);

        var type = Type.GetType(name);
        if (type is null)
        {
            return new TextBlock { Text = $"View not found: {name}" };
        }

        return (Control)Activator.CreateInstance(type)!;
    }

    public bool Match(object? data) => data is ViewModelBase;
}
