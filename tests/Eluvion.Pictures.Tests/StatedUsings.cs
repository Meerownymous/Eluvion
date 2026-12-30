using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Tonga.IO;

namespace Eluvion.Pictures.Tests;

/// <summary>Usings of a project with the given elements in its project file and its Directory.Build.props.</summary>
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
    /// <summary>Usings of a project with the given elements in its project file.</summary>
    public StatedUsings(string project) : this(project, "")
    { }
}
