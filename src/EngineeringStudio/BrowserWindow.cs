using System;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Web.WebView2.Core;

namespace EngineeringStudio;

// A window whose whole content is one WebView2.
public sealed class BrowserWindow : Window
{
    private readonly WebView2 _view = new();

    public BrowserWindow(string title)
    {
        Title = title;
        Content = _view;
    }

    public async Task LoadAsync(CoreWebView2Environment env, Uri uri, Action<CoreWebView2>? setup = null)
    {
        await _view.EnsureCoreWebView2Async(env);
        setup?.Invoke(_view.CoreWebView2);
        _view.Source = uri;
    }
}
