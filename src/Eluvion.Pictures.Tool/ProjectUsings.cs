using System.Xml.Linq;
using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The usings that the project file of a folder and the Directory.Build.props around it state, each as C# writes it.</summary>
public sealed class ProjectUsings(string folder) : EnumerableEnvelope<string>(() =>
    IncludedAndNotRemoved(
        InBuildOrder(
            AllElements(
                PropsNearestFirst(
                    new DirectoryInfo(folder)
                ).Take(1)
            ),
            AllElements(
                new DirectoryContent(folder)
                    .AsFiltered(path => path.EndsWith(".csproj"))
            )
        )
    )
)
{
    private static IEnumerable<string> IncludedAndNotRemoved(IEnumerable<XElement> items) =>
        items.Aggregate(
            Enumerable.Empty<(string Name, string Code)>(),
            (ahead, item) =>
                ahead.AsFiltered(each =>
                    !UnconditionallyRemovedNames(item)
                        .Contains(each.Name, StringComparer.OrdinalIgnoreCase)
                ).Concat(
                    ListedNames(item, "Include")
                        .AsMapped(name => (name, $"using {UsingPrefix(item)}{name};"))
                )
        ).AsMapped(each => each.Code)
            .AsDistinct();

    private static IEnumerable<string> UnconditionallyRemovedNames(XElement item) =>
        // Only a build can tell whether a condition holds.
        IsConditioned(item) ? [] : ListedNames(item, "Remove");

    private static bool IsConditioned(XElement element) =>
        element.AncestorsAndSelf()
            .Attributes("Condition")
            .Any();

    private static IEnumerable<XElement> InBuildOrder(IReadOnlyList<XElement> props, IReadOnlyList<XElement> project) =>
        // MSBuild reads the props, then what the SDK adds, then the project.
        Named(props, "Using")
            .Concat(
                ImplicitSdkUsings(
                    props.Concat(project)
                )
            ).Concat(
                Named(project, "Using")
            );

    private static IEnumerable<XElement> ImplicitSdkUsings(IEnumerable<XElement> stated) =>
        Named(stated, "ImplicitUsings")
            // One under a condition counts only where no other is stated.
            .OrderByDescending(IsConditioned)
            .TakeLast(1)
            .AsFiltered(last =>
                new[] { "enable", "true" }
                    .Contains(last.Value, StringComparer.OrdinalIgnoreCase)
            ).SelectMany(_ => new ImplicitUsings())
            .AsMapped(name => new XElement("Using", new XAttribute("Include", name)));

    private static IEnumerable<XElement> Named(IEnumerable<XElement> elements, string name) =>
        elements.AsFiltered(each => each.Name.LocalName == name);

    private static IReadOnlyList<XElement> AllElements(IEnumerable<string> paths) =>
        paths.SelectMany(path =>
            XDocument.Load(path)
                .Descendants()
        ).ToList();

    private static IEnumerable<string> PropsNearestFirst(DirectoryInfo folder) =>
        // MSBuild reads these props into the project by itself.
        FolderAndParents(folder)
            .AsMapped(each => Path.Combine(each.FullName, "Directory.Build.props"))
            .AsFiltered(File.Exists);

    private static IEnumerable<DirectoryInfo> FolderAndParents(DirectoryInfo folder) =>
        new[] { folder.Parent }
            .OfType<DirectoryInfo>()
            .SelectMany(FolderAndParents)
            .Prepend(folder);

    private static IEnumerable<string> ListedNames(XElement item, string attribute) =>
        // <Using Include="App.Posts;App.Photos" /> lists two.
        Stated(item, attribute)
            .SelectMany(names => new Split(names, ";"))
            .AsMapped(name => new Trimmed(name))
            .AsMapped(name => name.Str());

    private static string UsingPrefix(XElement item) =>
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
