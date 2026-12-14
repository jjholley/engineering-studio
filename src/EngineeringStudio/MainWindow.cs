using System.Collections.Generic;
using System.Linq;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace EngineeringStudio;

// The main window: a projects panel on the left and tabs on the right, opening on the Home tab.
public sealed class MainWindow : Window
{
    private readonly TabsView _tabs;
    private readonly List<ProjectConfig> _projects;
    private readonly string? _note;
    private HomePage? _home;

    public MainWindow()
    {
        Title = "Engineering Studio";

        // Closing the main window ends the app, including torn-out tab windows.
        Closed += (_, _) => Application.Current.Exit();

        var errors = new List<string>();
        var dir = ProjectConfig.FindProjectsDir();
        _projects = dir == null ? new() : ProjectConfig.LoadAll(dir, errors);
        if (dir == null) errors.Add("Could not find the projects folder.");
        _note = errors.Count > 0 ? "Problems loading projects: " + string.Join("; ", errors) : null;

        _tabs = new TabsView(this, closeWhenEmpty: false);

        var layout = new Grid();
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) });
        layout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var browser = ProjectBrowser();
        Grid.SetColumn(_tabs, 1);
        layout.Children.Add(browser);
        layout.Children.Add(_tabs);
        Content = layout;

        ShowHome(_projects.FirstOrDefault());
    }

    public void OpenForTest(string url) => _tabs.OpenWeb("Self-test", url);

    private UIElement ProjectBrowser()
    {
        var tree = new TreeView { SelectionMode = TreeViewSelectionMode.None };
        foreach (var project in _projects)
        {
            var node = new TreeViewNode { Content = project, IsExpanded = true };
            node.Children.Add(Group("Mechanical (Onshape)", project.OnshapeDocs));
            node.Children.Add(Group("Electrical (Flux)", project.FluxDocs));
            tree.RootNodes.Add(node);
        }
        tree.ItemInvoked += (_, args) =>
        {
            var content = (args.InvokedItem as TreeViewNode)?.Content ?? args.InvokedItem;
            if (content is DocLink doc) _tabs.OpenWeb(doc.Name, doc.Url);
            else if (content is ProjectConfig project) ShowHome(project);
        };

        var home = new Button { Content = "Home", HorizontalAlignment = HorizontalAlignment.Stretch };
        home.Click += (_, _) => ShowHome(null);

        var panel = new Grid { Padding = new Thickness(12), RowSpacing = 8 };
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        var header = new TextBlock { Text = "Projects", Style = (Style)Application.Current.Resources["SubtitleTextBlockStyle"] };
        Grid.SetRow(home, 1);
        Grid.SetRow(tree, 2);
        panel.Children.Add(header);
        panel.Children.Add(home);
        panel.Children.Add(tree);
        return panel;
    }

    private static TreeViewNode Group(string title, IReadOnlyList<DocLink> docs)
    {
        var group = new TreeViewNode { Content = title, IsExpanded = true };
        foreach (var doc in docs) group.Children.Add(new TreeViewNode { Content = doc });
        return group;
    }

    // Selects the Home tab (recreating it if it was closed or torn out) and,
    // when a project is given, shows that project's overview.
    private void ShowHome(ProjectConfig? project)
    {
        var tab = _tabs.Tabs.TabItems.OfType<TabViewItem>().FirstOrDefault(t => t.Content == _home && _home != null);
        if (tab == null)
        {
            _home = new HomePage();
            _home.OpenRequested += doc => _tabs.OpenWeb(doc.Name, doc.Url);
            _home.ShowProject(project ?? _projects.FirstOrDefault(), _note);
            tab = new TabViewItem
            {
                Header = "Home",
                Content = _home,
                IsClosable = false,
                IconSource = new SymbolIconSource { Symbol = Symbol.Home }
            };
            _tabs.Insert(tab, 0);
        }
        else if (project != null)
        {
            _home!.ShowProject(project, _note);
        }
        _tabs.Tabs.SelectedItem = tab;
    }
}
