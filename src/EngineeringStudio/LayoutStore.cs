using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.UI.Windowing;
using Windows.Graphics;

namespace EngineeringStudio;

// Saves each window's position and size to %LOCALAPPDATA%\EngineeringStudio\layout.json.
public sealed class LayoutStore
{
    private readonly string _path = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "EngineeringStudio", "layout.json");

    private readonly Dictionary<string, int[]> _rects;

    public LayoutStore()
    {
        _rects = File.Exists(_path)
            ? JsonSerializer.Deserialize<Dictionary<string, int[]>>(File.ReadAllText(_path)) ?? new()
            : new();
    }

    public void Restore(string key, AppWindow window, int defaultDisplay)
    {
        if (_rects.TryGetValue(key, out var r) && r.Length == 4)
        {
            window.MoveAndResize(new RectInt32(r[0], r[1], r[2], r[3]));
            return;
        }

        // First run: put window N on monitor N when there are enough monitors.
        var displays = DisplayArea.FindAll();
        if (defaultDisplay < displays.Count)
        {
            var area = displays[defaultDisplay].WorkArea;
            window.MoveAndResize(area);
        }
    }

    public void Save(string key, AppWindow window)
    {
        _rects[key] = new[] { window.Position.X, window.Position.Y, window.Size.Width, window.Size.Height };
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        File.WriteAllText(_path, JsonSerializer.Serialize(_rects));
    }
}
