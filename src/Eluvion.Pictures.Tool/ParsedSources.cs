using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tool;

/// <summary>The given C# sources.</summary>
public sealed class ParsedSources(Func<IEnumerable<string>> texts) : ISources
{
    /// <summary>The C# files below the given folder, bin and obj left out.</summary>
    public ParsedSources(string folder) : this(() => InFolder(folder))
    { }

    /// <summary>The sources of Eluvion itself.</summary>
    public ParsedSources() : this(OfEluvion)
    { }

    public IEnumerable<SyntaxTree> Trees() =>
        texts()
            .Select(text => CSharpSyntaxTree.ParseText(text));

    private static IEnumerable<string> InFolder(string folder) =>
        Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories)
            .Where(path => !path.Split(Path.DirectorySeparatorChar)
                .Any(part => part is "bin" or "obj")
            ).Select(File.ReadAllText);

    private static IEnumerable<string> OfEluvion() =>
        typeof(ParsedSources).Assembly
            .GetManifestResourceNames()
            .Where(name => name.StartsWith("eluvion/"))
            .Select(name =>
                new EmbeddedText(name)
                    .Text()
            );
}
