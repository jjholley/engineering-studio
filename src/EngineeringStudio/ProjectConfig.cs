using System;
using System.IO;
using System.Text.Json;

namespace EngineeringStudio;

// One JSON file per design project, kept in the repo's projects folder.
public sealed record ProjectConfig(string Name, string OnshapeUrl, string FluxUrl, string ExportFolder)
{
    private const string DefaultProject = "projects/cosmos-launcher.json";

    public static ProjectConfig Load(string path) =>
        JsonSerializer.Deserialize<ProjectConfig>(File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
        ?? throw new InvalidDataException("Empty project file: " + path);

    // Use the first command-line argument if given, otherwise look for the
    // default project by walking up from the build output folder to the repo.
    public static string FindPath(string[] args)
    {
        if (args.Length > 1) return Path.GetFullPath(args[1]);

        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, DefaultProject);
            if (File.Exists(candidate)) return candidate;
        }
        throw new FileNotFoundException("Could not find " + DefaultProject);
    }
}
