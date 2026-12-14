using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.Web.WebView2.Core;

namespace EngineeringStudio;

// Opens one window per role (Onshape, Flux, Review). Each window remembers
// where it was, so the layout comes back on the same monitors next launch.
public partial class App : Application
{
    private readonly List<BrowserWindow> _windows = new();

    public App() => InitializeComponent();

    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        var projectPath = ProjectConfig.FindPath(Environment.GetCommandLineArgs());
        var project = ProjectConfig.Load(projectPath);
        var layout = new LayoutStore();

        // One shared browser profile so Onshape and Flux sign-ins persist between runs.
        var profile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EngineeringStudio", "WebView2");
        var env = await CoreWebView2Environment.CreateWithOptionsAsync(null, profile, new CoreWebView2EnvironmentOptions());

        var onshape = Open("onshape", "Onshape - " + project.Name, 0, layout);
        var flux = Open("flux", "Flux - " + project.Name, 1, layout);
        var review = Open("review", "Review - " + project.Name, 2, layout);

        await onshape.LoadAsync(env, new Uri(project.OnshapeUrl));
        await flux.LoadAsync(env, new Uri(project.FluxUrl));

        var reviewFolder = Path.Combine(AppContext.BaseDirectory, "review");
        await review.LoadAsync(env,
            new Uri("https://studio.local/index.html?project=" + Uri.EscapeDataString(project.Name)),
            core => core.SetVirtualHostNameToFolderMapping("studio.local", reviewFolder, CoreWebView2HostResourceAccessKind.Allow));
    }

    private BrowserWindow Open(string key, string title, int defaultDisplay, LayoutStore layout)
    {
        var window = new BrowserWindow(title);
        layout.Restore(key, window.AppWindow, defaultDisplay);
        window.Closed += (_, _) => layout.Save(key, window.AppWindow);
        window.Activate();
        _windows.Add(window);
        return window;
    }
}
