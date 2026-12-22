using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Tonga.IO;

namespace Eluvion.Pictures.Tests;

/// <summary>The usings of a project whose project file and whose Directory.Build.props state the given elements.</summary>
public sealed class StatedUsings(string project, string props) : SeedEnvelope<IReadOnlyList<string>>(
    new AsSeed<IReadOnlyList<string>>(() =>
    {
        using var folder = new TempDirectory();
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "Directory.Build.props"),
            $"<Project>{props}</Project>"
        );
        File.WriteAllText(
            Path.Combine(folder.Value().FullName, "App.csproj"),
            $"<Project>{project}</Project>"
        );
        return new ProjectUsings(folder.Value().FullName)
            .ToList();
    })
)
{
    /// <summary>The usings of a project whose project file states the given elements.</summary>
    public StatedUsings(string project) : this(project, "")
    { }
}
