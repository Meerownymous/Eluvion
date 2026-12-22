using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The given C# sources, each as its syntax tree.</summary>
public sealed class ParsedSources(IEnumerable<string> texts) : EnumerableEnvelope<SyntaxTree>(
    texts.Select(text => CSharpSyntaxTree.ParseText(text))
)
{
    /// <summary>The C# files below the given folder, bin and obj left out.</summary>
    public ParsedSources(string folder) : this(
        new AsEnumerable<string>(() =>
            Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories)
        ).Where(path => !Built(path))
            // the conduit of Tonga opens a file for writing too, and leaves it open
            .Select(File.ReadAllText)
    )
    { }

    /// <summary>The sources of Eluvion itself.</summary>
    public ParsedSources() : this(new ResourceTexts("Eluvion"))
    { }

    // whether the file lies in a folder that a build writes
    private static bool Built(string path) =>
        path.Split(Path.DirectorySeparatorChar)
            .Any(part => part is "bin" or "obj");
}
