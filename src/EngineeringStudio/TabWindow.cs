using Microsoft.UI.Xaml;

namespace EngineeringStudio;

// A window that holds tabs torn out of another studio window. It closes when its last tab closes.
public sealed class TabWindow : Window
{
    public TabsView TabsView { get; }

    public TabWindow()
    {
        Title = "Engineering Studio";
        TabsView = new TabsView(this, closeWhenEmpty: true);
        Content = TabsView;
        App.Track(this);
    }
}
