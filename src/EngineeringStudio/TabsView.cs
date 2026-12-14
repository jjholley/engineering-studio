using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace EngineeringStudio;

// A tab strip whose tabs can be dragged out into their own window and dropped
// back into any other studio window, as in Altium.
public sealed class TabsView : UserControl
{
    private readonly Window _owner;
    private readonly bool _closeWhenEmpty;
    private TabWindow? _tearOutWindow;

    public TabView Tabs { get; }

    public TabsView(Window owner, bool closeWhenEmpty)
    {
        _owner = owner;
        _closeWhenEmpty = closeWhenEmpty;
        // Stretch explicitly: otherwise the TabView sizes to its content and a web page,
        // which asks for no height of its own, gets 0 px.
        Tabs = new TabView
        {
            CanTearOutTabs = true,
            IsAddTabButtonVisible = false,
            VerticalAlignment = VerticalAlignment.Stretch,
            HorizontalAlignment = HorizontalAlignment.Stretch
        };
        VerticalAlignment = VerticalAlignment.Stretch;
        HorizontalAlignment = HorizontalAlignment.Stretch;
        Tabs.TabCloseRequested += OnTabCloseRequested;
        Tabs.TabTearOutWindowRequested += OnTearOutWindowRequested;
        Tabs.TabTearOutRequested += OnTearOutRequested;
        Tabs.ExternalTornOutTabsDropping += (_, args) => args.AllowDrop = true;
        Tabs.ExternalTornOutTabsDropped += OnExternalTabsDropped;
        Content = Tabs;
    }

    // Opens a web page in a tab, or selects the tab if that page is already open here.
    public void OpenWeb(string title, string url, int index = -1)
    {
        var existing = Tabs.TabItems.OfType<TabViewItem>().FirstOrDefault(t => (t.Tag as string) == url);
        if (existing != null)
        {
            Tabs.SelectedItem = existing;
            return;
        }

        var view = new WebView2();
        var tab = new TabViewItem
        {
            Header = title,
            Tag = url,
            Content = view,
            IconSource = new SymbolIconSource { Symbol = url.Contains("onshape.com") ? Symbol.ViewAll : Symbol.Page }
        };
        Insert(tab, index);
        _ = LoadAsync(view, url);
    }

    public void Insert(TabViewItem tab, int index = -1)
    {
        if (index < 0 || index > Tabs.TabItems.Count) Tabs.TabItems.Add(tab);
        else Tabs.TabItems.Insert(index, tab);
        Tabs.SelectedItem = tab;
    }

    private static async Task LoadAsync(WebView2 view, string url)
    {
        try
        {
            Log.Write("tab: initialising browser for " + url);
            await view.EnsureCoreWebView2Async(await WebEnv.GetAsync());
            var core = view.CoreWebView2;
            core.NavigationCompleted += (_, e) => Log.Write(
                $"tab: navigation completed success={e.IsSuccess} status={e.WebErrorStatus} http={e.HttpStatusCode} url={core.Source} size={view.ActualWidth}x{view.ActualHeight}");
            core.ProcessFailed += (_, e) => Log.Write($"tab: browser process failed kind={e.ProcessFailedKind} reason={e.Reason}");
            view.Source = new Uri(url);
            Log.Write($"tab: navigating, control size {view.ActualWidth}x{view.ActualHeight}");
        }
        catch (Exception ex)
        {
            Log.Write("tab: load failed " + ex);
        }
    }

    private void OnTabCloseRequested(TabView sender, TabViewTabCloseRequestedEventArgs args)
    {
        Remove(sender, args.Tab);
        CloseIfEmpty();
    }

    private void OnTearOutWindowRequested(TabView sender, TabViewTabTearOutWindowRequestedEventArgs args)
    {
        _tearOutWindow = new TabWindow();
        args.NewWindowId = _tearOutWindow.AppWindow.Id;
    }

    private void OnTearOutRequested(TabView sender, TabViewTabTearOutRequestedEventArgs args)
    {
        if (_tearOutWindow == null) return;
        foreach (var tab in args.Tabs.OfType<TabViewItem>().ToList())
            MoveTab(sender, tab, _tearOutWindow.TabsView, -1);
        CloseIfEmpty();
    }

    private void OnExternalTabsDropped(TabView sender, TabViewExternalTornOutTabsDroppedEventArgs args)
    {
        foreach (var tab in args.Tabs.OfType<TabViewItem>().ToList())
        {
            var source = FindParentTabView(tab);
            if (source == null) continue;
            MoveTab(source, tab, this, args.DropIndex);
            (source.Parent as TabsView)?.CloseIfEmpty();
        }
    }

    // A web page is reopened in the target window rather than moving its browser
    // control between windows; the shared profile keeps the sign-in.
    private static void MoveTab(TabView source, TabViewItem tab, TabsView target, int index)
    {
        if (tab.Content is WebView2 view)
        {
            var url = view.Source?.ToString() ?? (tab.Tag as string) ?? "about:blank";
            var title = tab.Header as string ?? url;
            Remove(source, tab);
            target.OpenWeb(title, url, index);
        }
        else
        {
            source.TabItems.Remove(tab);
            target.Insert(tab, index);
        }
    }

    private static void Remove(TabView view, TabViewItem tab)
    {
        view.TabItems.Remove(tab);
        if (tab.Content is WebView2 web) web.Close();
    }

    internal void CloseIfEmpty()
    {
        if (_closeWhenEmpty && Tabs.TabItems.Count == 0) _owner.Close();
    }

    private static TabView? FindParentTabView(DependencyObject item)
    {
        for (var current = item; current != null; current = VisualTreeHelper.GetParent(current))
            if (current is TabView view) return view;
        return null;
    }
}
