using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using ExercisePlanner.UI.Infrastructure;
using ExercisePlanner.UI.ViewModels;
using ExercisePlanner.UI.Views;

namespace ExercisePlanner.UI;

public partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var window = new MainWindow();

            // The storage prompts need a top-level window, so the window is created first and the
            // view model built around it.
            window.DataContext = new MainWindowViewModel(new AvaloniaStoragePrompts(window));

            desktop.MainWindow = window;
        }

        base.OnFrameworkInitializationCompleted();
    }
}
