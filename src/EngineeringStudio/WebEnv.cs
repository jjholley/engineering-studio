using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;

namespace EngineeringStudio;

// One shared browser profile so Onshape and Flux sign-ins persist between runs
// and are shared by every tab and window.
public static class WebEnv
{
    private static Task<CoreWebView2Environment>? _env;

    public static Task<CoreWebView2Environment> GetAsync() => _env ??= CreateAsync();

    private static async Task<CoreWebView2Environment> CreateAsync()
    {
        var profile = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "EngineeringStudio", "WebView2");
        return await CoreWebView2Environment.CreateWithOptionsAsync(null, profile, new CoreWebView2EnvironmentOptions());
    }
}
