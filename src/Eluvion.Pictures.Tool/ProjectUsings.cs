using System.Xml.Linq;
using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The usings that the project file of a folder and the Directory.Build.props around it state, each as C# writes it.</summary>
public sealed class ProjectUsings(string folder) : EnumerableEnvelope<string>(() =>
    Remaining(
        new DirectoryContent(folder)
            .AsFiltered(path => path.EndsWith(".csproj"))
            .Concat(
                Shared(
                    new DirectoryInfo(folder)
                ).Take(1)
            ).SelectMany(path =>
                XDocument.Load(path)
                    .Descendants()
            ).ToList()
    )
)
{
    // the usings that the elements state, each once, without those that one of them removes
    private static IEnumerable<string> Remaining(IReadOnlyList<XElement> stated) =>
        stated.SelectMany(Written)
            .Except(
                stated.AsFiltered(each => each.Name.LocalName == "Using")
                    .SelectMany(each => Listed(each, "Remove"))
            );

    // the props that MSBuild reads into the project by itself, the nearest one first
    private static IEnumerable<string> Shared(DirectoryInfo folder) =>
        Around(folder)
            .AsMapped(each => Path.Combine(each.FullName, "Directory.Build.props"))
            .AsFiltered(File.Exists);

    // the folder and every folder above it, from the inside out
    private static IEnumerable<DirectoryInfo> Around(DirectoryInfo folder) =>
        new[] { folder.Parent }
            .OfType<DirectoryInfo>()
            .SelectMany(Around)
            .Prepend(folder);

    // the usings that the element states, none where it is about something else
    private static IEnumerable<string> Written(XElement stated) =>
        stated.Name.LocalName switch
        {
            "Using" => Listed(stated, "Include"),
            "ImplicitUsings" => new ImplicitUsings()
                .AsFiltered(_ =>
                    new[] { "enable", "true" }
                        .Contains(stated.Value, StringComparer.OrdinalIgnoreCase)
                ),
            _ => []
        };

    // <Using Include="App.Posts;App.Photos" />: a using for each namespace that the attribute lists
    private static IEnumerable<string> Listed(XElement stated, string attribute) =>
        Stated(stated, attribute)
            .SelectMany(names => new Split(names, ";"))
            .AsMapped(name => $"using {Kind(stated)}{new Trimmed(name).Str()};");

    // what stands ahead of the name: "static ", the alias, or nothing
    private static string Kind(XElement stated) =>
        Stated(stated, "Alias")
            .AsMapped(alias => $"{alias} = ")
            .Concat(
                Stated(stated, "Static")
                    .AsFiltered(value => value.Equals("true", StringComparison.OrdinalIgnoreCase))
                    .AsMapped(_ => "static ")
            ).FirstOrDefault("");

    private static IEnumerable<string> Stated(XElement stated, string attribute) =>
        stated.Attributes(attribute)
            .AsMapped(each => each.Value);
}
