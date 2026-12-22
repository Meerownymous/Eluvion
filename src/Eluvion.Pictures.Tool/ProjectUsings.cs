using System.Xml.Linq;
using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The usings that the project file of a folder and the Directory.Build.props around it state, each as C# writes it.</summary>
public sealed class ProjectUsings(string folder) : EnumerableEnvelope<string>(() =>
    Kept(
        InOrder(
            Elements(
                Shared(
                    new DirectoryInfo(folder)
                ).Take(1)
            ),
            Elements(
                new DirectoryContent(folder)
                    .AsFiltered(path => path.EndsWith(".csproj"))
            )
        )
    )
)
{
    // the usings that the items include, each once, without those that a later item removes by their name
    private static IEnumerable<string> Kept(IEnumerable<XElement> items) =>
        items.Aggregate(
            Enumerable.Empty<(string Name, string Code)>(),
            (ahead, item) =>
                ahead.AsFiltered(each =>
                    !Removed(item)
                        .Contains(each.Name, StringComparer.OrdinalIgnoreCase)
                ).Concat(
                    Names(item, "Include")
                        .AsMapped(name => (name, $"using {Kind(item)}{name};"))
                )
        ).AsMapped(each => each.Code)
            .AsDistinct();

    // the names that the item removes; none where a condition decides about it, which only a build can tell
    private static IEnumerable<string> Removed(XElement item) =>
        IsConditioned(item) ? [] : Names(item, "Remove");

    private static bool IsConditioned(XElement element) =>
        element.AncestorsAndSelf()
            .Attributes("Condition")
            .Any();

    // the items in the order that MSBuild reads them: those of the props, those that the SDK adds, those of the project
    private static IEnumerable<XElement> InOrder(IReadOnlyList<XElement> props, IReadOnlyList<XElement> project) =>
        Named(props, "Using")
            .Concat(
                SdkUsings(
                    props.Concat(project)
                )
            ).Concat(
                Named(project, "Using")
            );

    // the items that the SDK adds, none where the ImplicitUsings that is read last does not ask for them; one under a
    // condition counts only where no other is stated
    private static IEnumerable<XElement> SdkUsings(IEnumerable<XElement> stated) =>
        Named(stated, "ImplicitUsings")
            .OrderByDescending(IsConditioned)
            .TakeLast(1)
            .AsFiltered(last =>
                new[] { "enable", "true" }
                    .Contains(last.Value, StringComparer.OrdinalIgnoreCase)
            ).SelectMany(_ => new ImplicitUsings())
            .AsMapped(name => new XElement("Using", new XAttribute("Include", name)));

    private static IEnumerable<XElement> Named(IEnumerable<XElement> elements, string name) =>
        elements.AsFiltered(each => each.Name.LocalName == name);

    // every element of the given files
    private static IReadOnlyList<XElement> Elements(IEnumerable<string> paths) =>
        paths.SelectMany(path =>
            XDocument.Load(path)
                .Descendants()
        ).ToList();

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

    // <Using Include="App.Posts;App.Photos" />: each name that the attribute lists
    private static IEnumerable<string> Names(XElement item, string attribute) =>
        Stated(item, attribute)
            .SelectMany(names => new Split(names, ";"))
            .AsMapped(name => new Trimmed(name))
            .AsMapped(name => name.Str());

    // what stands ahead of the name: "static ", the alias, or nothing
    private static string Kind(XElement item) =>
        Stated(item, "Alias")
            .AsMapped(alias => $"{alias} = ")
            .Concat(
                Stated(item, "Static")
                    .AsFiltered(value => value.Equals("true", StringComparison.OrdinalIgnoreCase))
                    .AsMapped(_ => "static ")
            ).FirstOrDefault("");

    private static IEnumerable<string> Stated(XElement item, string attribute) =>
        item.Attributes(attribute)
            .AsMapped(each => each.Value);
}
