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
        UnhandledException += (_, e) => Log.Write("unhandled: " + e.Exception);
        Log.Write("app: start " + string.Join(" ", System.Environment.GetCommandLineArgs()));
        _main = new MainWindow();
        Track(_main);
        _main.Activate();

        // --selftest <url>: open one tab, give it 20 s to load, then quit. Results go to studio.log.
        var cmd = System.Environment.GetCommandLineArgs();
        var i = System.Array.IndexOf(cmd, "--selftest");
        if (i >= 0 && i + 1 < cmd.Length)
        {
            _main.OpenForTest(cmd[i + 1]);
            var timer = _main.DispatcherQueue.CreateTimer();
            timer.Interval = System.TimeSpan.FromSeconds(20);
            timer.Tick += (_, _) => { Log.Write("app: selftest done"); Exit(); };
            timer.Start();
        }
    }
}
