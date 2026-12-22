using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tests;

/// <summary>The shapes of the classes that the named use case of the given sources makes, compiled against those of Eluvion.</summary>
public sealed class DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources, IEnumerable<SyntaxTree> eluvion) : SeedEnvelope<JsonNode>(
    new AsSeed<JsonNode>(() =>
    {
        var library = new SourceCompilation("Eluvion", eluvion, new RuntimeLibraries())
            .Value();
        var compiled = new SourceCompilation("App", sources, library)
            .Value();
        return new ShapesDrawing(
            new ClassPartsAnswer(compiled),
            library,
            new UseCaseChains(compiled)[useCase].Calls,
            new ClassDocs(library)
        ).Json();
    })
)
{
    /// <summary>The shapes of the classes that the named use case of the given sources makes.</summary>
    public DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources) : this(useCase, sources, [])
    { }

    /// <summary>The shapes of the classes that the named use case of the given source makes.</summary>
    public DrawnShapes(string useCase, string source) : this(
        useCase,
        new ParsedSources([source])
    )
    { }
}
