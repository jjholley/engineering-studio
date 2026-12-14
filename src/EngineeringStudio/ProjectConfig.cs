using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace EngineeringStudio;

public sealed record DocLink(string Name, string Url)
{
    public override string ToString() => Name;
}

// One JSON file per design project, kept in the repo's projects folder.
public sealed record ProjectConfig(
    string Name,
    string? Description,
    List<DocLink>? Onshape,
    List<DocLink>? Flux,
    string? ExportFolder)
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public IReadOnlyList<DocLink> OnshapeDocs => Onshape ?? new List<DocLink>();
    public IReadOnlyList<DocLink> FluxDocs => Flux ?? new List<DocLink>();

    public override string ToString() => Name;

    // Loads every projects/*.json. A file that fails to parse is reported, not fatal.
    public static List<ProjectConfig> LoadAll(string dir, List<string> errors)
    {
        var projects = new List<ProjectConfig>();
        foreach (var file in Directory.GetFiles(dir, "*.json").OrderBy(f => f))
        {
            try
            {
                var p = JsonSerializer.Deserialize<ProjectConfig>(File.ReadAllText(file), Options);
                if (p != null) projects.Add(p);
            }
            catch (Exception ex)
            {
                errors.Add(Path.GetFileName(file) + ": " + ex.Message);
            }
        }
        return projects;
    }

    // Walks up from the build output folder to find the repo's projects folder.
    public static string? FindProjectsDir()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "projects");
            if (Directory.Exists(candidate)) return candidate;
        }
        return null;
    }
}
