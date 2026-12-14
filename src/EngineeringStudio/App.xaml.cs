using System.Collections.Generic;
using Microsoft.UI.Xaml;

namespace EngineeringStudio;

public partial class App : Application
{
    // Every open window, so torn-out tabs can find their way between windows.
    public static List<Window> ActiveWindows { get; } = new();

    private MainWindow? _main;

    public App() => InitializeComponent();

    public static void Track(Window window)
    {
        ActiveWindows.Add(window);
        window.Closed += (_, _) => ActiveWindows.Remove(window);
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _main = new MainWindow();
        Track(_main);
        _main.Activate();
    }
}
