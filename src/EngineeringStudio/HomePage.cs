using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace EngineeringStudio;

// The start screen: sign-in status for each service and an overview of the selected project.
public sealed class HomePage : UserControl
{
    private readonly StackPanel _accounts = new() { Spacing = 8 };
    private readonly StackPanel _overview = new() { Spacing = 8 };
    private readonly Grid _probes = new() { Width = 1, Height = 1, Opacity = 0 };

    public event Action<DocLink>? OpenRequested;

    public HomePage()
    {
        var root = new StackPanel { Spacing = 24, Padding = new Thickness(32), MaxWidth = 1000, HorizontalAlignment = HorizontalAlignment.Left };
        root.Children.Add(new TextBlock { Text = "Engineering Studio", Style = Style("TitleTextBlockStyle") });
        root.Children.Add(Section("Accounts", _accounts));
        root.Children.Add(Section("Project", _overview));
        root.Children.Add(_probes);
        Content = new ScrollViewer { Content = root };

        var recheck = new Button { Content = "Check again" };
        recheck.Click += (_, _) => CheckAccounts();
        _accounts.Children.Add(recheck);
        CheckAccounts();
    }

    public void ShowProject(ProjectConfig? project, string? note = null)
    {
        _overview.Children.Clear();
        if (note != null) _overview.Children.Add(new TextBlock { Text = note, TextWrapping = TextWrapping.Wrap });
        if (project == null)
        {
            _overview.Children.Add(new TextBlock { Text = "No project selected. Add a JSON file to the projects folder." });
            return;
        }

        _overview.Children.Add(new TextBlock { Text = project.Name, Style = Style("SubtitleTextBlockStyle") });
        if (!string.IsNullOrWhiteSpace(project.Description))
            _overview.Children.Add(new TextBlock { Text = project.Description, TextWrapping = TextWrapping.Wrap });

        var columns = new Grid { ColumnSpacing = 32 };
        columns.ColumnDefinitions.Add(new ColumnDefinition());
        columns.ColumnDefinitions.Add(new ColumnDefinition());
        var mech = DocList("Mechanical (Onshape)", project.OnshapeDocs);
        var elec = DocList("Electrical (Flux)", project.FluxDocs);
        Grid.SetColumn(elec, 1);
        columns.Children.Add(mech);
        columns.Children.Add(elec);
        _overview.Children.Add(columns);
        _overview.Children.Add(RecentFiles(project.ExportFolder));
    }

    private StackPanel DocList(string title, System.Collections.Generic.IReadOnlyList<DocLink> docs)
    {
        var panel = new StackPanel { Spacing = 4 };
        panel.Children.Add(new TextBlock { Text = $"{title}: {docs.Count}", Style = Style("BodyStrongTextBlockStyle") });
        foreach (var doc in docs)
        {
            var link = new HyperlinkButton { Content = doc.Name, Padding = new Thickness(0) };
            link.Click += (_, _) => OpenRequested?.Invoke(doc);
            panel.Children.Add(link);
        }
        return panel;
    }

    private static StackPanel RecentFiles(string? folder)
    {
        var panel = new StackPanel { Spacing = 4 };
        panel.Children.Add(new TextBlock { Text = "Recently changed files", Style = Style("BodyStrongTextBlockStyle") });
        if (string.IsNullOrWhiteSpace(folder) || !Directory.Exists(folder))
        {
            panel.Children.Add(new TextBlock { Text = "Export folder not found: " + (folder ?? "(not set)") });
            return panel;
        }

        var recent = new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories)
            .OrderByDescending(f => f.LastWriteTime).Take(8);
        foreach (var f in recent)
            panel.Children.Add(new TextBlock
            {
                Text = $"{f.LastWriteTime:yyyy-MM-dd HH:mm}   {Path.GetRelativePath(folder, f.FullName)}",
                Foreground = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"]
            });
        return panel;
    }

    // Sign-in check: load a page in a hidden browser with the shared profile and see
    // whether the service bounced it to a sign-in page. A heuristic, not an API call.
    private void CheckAccounts()
    {
        while (_accounts.Children.Count > 1) _accounts.Children.RemoveAt(0);
        _probes.Children.Clear();
        AddAccount("Onshape", "https://cad.onshape.com/documents");
        AddAccount("Flux", "https://www.flux.ai/login");
    }

    private void AddAccount(string service, string probeUrl)
    {
        var status = new TextBlock { Text = "Checking...", VerticalAlignment = VerticalAlignment.Center, Width = 160 };
        var open = new Button { Content = "Open " + service };
        open.Click += (_, _) => OpenRequested?.Invoke(new DocLink(service, probeUrl));

        var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 16 };
        row.Children.Add(new TextBlock { Text = service, Width = 100, VerticalAlignment = VerticalAlignment.Center, Style = Style("BodyStrongTextBlockStyle") });
        row.Children.Add(status);
        row.Children.Add(open);
        _accounts.Children.Insert(_accounts.Children.Count - 1, row);

        var probe = new WebView2 { Width = 1, Height = 1 };
        _probes.Children.Add(probe);
        _ = ProbeAsync(probe, probeUrl, status, open);
    }

    private static async Task ProbeAsync(WebView2 probe, string url, TextBlock status, Button open)
    {
        try
        {
            await probe.EnsureCoreWebView2Async(await WebEnv.GetAsync());
            var done = new TaskCompletionSource();
            probe.CoreWebView2.NavigationCompleted += (_, _) => done.TrySetResult();
            probe.Source = new Uri(url);
            await Task.WhenAny(done.Task, Task.Delay(15000));
            await Task.Delay(2000); // let single-page apps finish their own redirects

            var final = probe.CoreWebView2.Source.ToLowerInvariant();
            Log.Write($"probe: {url} ended at {final}");
            var signedOut = new[] { "signin", "sign-in", "login", "signup" }.Any(m => final.Contains(m));
            status.Text = signedOut ? "Sign in needed" : "Signed in";
            open.Content = signedOut ? "Sign in" : open.Content;
        }
        catch (Exception ex)
        {
            status.Text = "Check failed: " + ex.Message;
            Log.Write("probe: failed " + ex);
        }
        finally
        {
            probe.Close();
        }
    }

    private static StackPanel Section(string title, UIElement body)
    {
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock { Text = title, Style = Style("SubtitleTextBlockStyle") });
        panel.Children.Add(body);
        return panel;
    }

    private static Style Style(string key) => (Style)Application.Current.Resources[key];
}
