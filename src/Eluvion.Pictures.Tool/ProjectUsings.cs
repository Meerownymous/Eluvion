using System.Xml.Linq;
using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The usings that the project file of a folder and the Directory.Build.props around it state, each as C# writes it.</summary>
public sealed class ProjectUsings(string folder) : EnumerableEnvelope<string>(() =>
    new DirectoryContent(folder)
        .AsFiltered(path => path.EndsWith(".csproj"))
        .Concat(
            Shared(
                new DirectoryInfo(folder)
            ).Take(1)
        ).SelectMany(path =>
            XDocument.Load(path)
                .Descendants()
        ).AsFiltered(element => element.Name.LocalName == "Using")
        .SelectMany(Written)
)
{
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

    // <Using Include="App.Posts;App.Photos" />: a using for each namespace it lists
    private static IEnumerable<string> Written(XElement stated) =>
        Stated(stated, "Include")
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
