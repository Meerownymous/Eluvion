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
        WithProjectUsings(
            folder,
            new DirectoryContent(folder, true)
                .AsFiltered(path =>
                    !IsInBuildFolder(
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

    private static IEnumerable<SyntaxTree> WithProjectUsings(string folder, IReadOnlyList<string> files)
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

    private static SyntaxTree WithUsings(SyntaxTree source, IEnumerable<string> usings) =>
        // No line break comes with the usings, so every line keeps its number.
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

    private static bool IsInBuildFolder(string path) =>
        new Split(path, @"[\\/]")
            .Any(part => part is "bin" or "obj");
}
