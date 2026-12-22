using System.Xml.Linq;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The global usings that the project file of a folder and the Directory.Build.props around it state, each as C# writes it.</summary>
public sealed class ProjectUsings(string folder) : EnumerableEnvelope<string>(() =>
    Directory.GetFiles(folder, "*.csproj")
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
            .SelectMany(each => each.GetFiles("Directory.Build.props"))
            .AsMapped(file => file.FullName);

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
            .AsMapped(name => $"global using {Kind(stated)}{new Trimmed(name).Str()};");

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
