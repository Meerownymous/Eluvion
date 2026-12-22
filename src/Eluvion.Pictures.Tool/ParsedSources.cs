using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The given C# sources, each as its syntax tree.</summary>
public sealed class ParsedSources(Func<IEnumerable<SyntaxTree>> trees) : EnumerableEnvelope<SyntaxTree>(trees)
{
    /// <summary>The given C# texts, each as its syntax tree.</summary>
    public ParsedSources(IEnumerable<string> texts) : this(() => texts.AsMapped(text => CSharpSyntaxTree.ParseText(text)))
    { }

    /// <summary>The C# files below the given folder by their names, bin and obj left out, each with the usings that its projects state.</summary>
    public ParsedSources(string folder) : this(() =>
        InProjects(
            folder,
            new DirectoryContent(folder, true)
                .AsFiltered(path =>
                    !Built(
                        Path.GetRelativePath(folder, path)
                    )
                ).ToList()
        )
    )
    { }

    /// <summary>The sources of Eluvion itself.</summary>
    public ParsedSources() : this(
        new ResourceTexts("Eluvion")
            .Append(
                new Joined(
                    "",
                    new ImplicitUsings()
                        .AsMapped(name => $"global using {name};")
                ).Str()
            )
    )
    { }

    // the sources among the given files, each with the usings of the projects it lies below, or of the folder without one
    private static IEnumerable<SyntaxTree> InProjects(string folder, IReadOnlyList<string> files)
    {
        var projects = files.AsFiltered(path => path.EndsWith(".csproj"))
            .AsMapped(path => path[..^Path.GetFileName(path).Length])
            .AsDistinct()
            .ToList();
        // read once, for every source below a project takes them
        var usings = projects.Append(folder)
            .AsDistinct()
            .ToDictionary(
                project => project,
                project =>
                    new ProjectUsings(project)
                        .ToList()
            );
        return files.AsFiltered(path => path.EndsWith(".cs"))
            .AsMapped(path =>
                WithUsings(
                    // the conduit of Tonga opens a file for writing too, and leaves it open
                    CSharpSyntaxTree.ParseText(
                        File.ReadAllText(path)
                    ),
                    projects.AsFiltered(project => path.StartsWith(project, StringComparison.Ordinal))
                        .DefaultIfEmpty(folder)
                        .SelectMany(project => usings[project])
                )
            );
    }

    // the source with the given usings behind those at its top, or at its start where it has none there; no line break
    // comes with them, so every line keeps its number
    private static SyntaxTree WithUsings(SyntaxTree source, IEnumerable<string> usings) =>
        source.WithRootAndOptions(
            source.GetCompilationUnitRoot()
                .AddUsings(
                    SyntaxFactory.ParseCompilationUnit(
                        new Joined("", usings)
                            .Str()
                    ).Usings
                        .ToArray()
                ),
            source.Options
        );

    // whether the file lies in a folder that a build writes
    private static bool Built(string path) =>
        new Split(path, @"[\\/]")
            .Any(part => part is "bin" or "obj");
}
