using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Enumerable;
using Tonga.IO;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The given C# sources, each as its syntax tree.</summary>
public sealed class ParsedSources(IEnumerable<string> texts) : EnumerableEnvelope<SyntaxTree>(
    texts.AsMapped(text => CSharpSyntaxTree.ParseText(text))
)
{
    /// <summary>The C# files below the given folder by their names, bin and obj left out, and the usings that its project states.</summary>
    public ParsedSources(string folder) : this(
        new DirectoryContent(folder, true)
            .AsFiltered(path => path.EndsWith(".cs"))
            .AsFiltered(path =>
                !Built(
                    Path.GetRelativePath(folder, path)
                )
            )
            // the conduit of Tonga opens a file for writing too, and leaves it open
            .AsMapped(File.ReadAllText)
            .Concat(
                new ProjectUsings(folder)
            )
    )
    { }

    /// <summary>The sources of Eluvion itself.</summary>
    public ParsedSources() : this(new ResourceTexts("Eluvion"))
    { }

    // whether the file lies in a folder that a build writes
    private static bool Built(string path) =>
        new Split(path, @"[\\/]")
            .Any(part => part is "bin" or "obj");
}
