using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tests;

/// <summary>The shapes of the classes that the named use case of the given sources makes.</summary>
public sealed class DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources) : SeedEnvelope<JsonNode>(
    new AsSeed<JsonNode>(() =>
    {
        var compiled = new SourceCompilation("App", sources)
            .Value();
        return new ShapesDrawing(
            new ClassPartsAnswer(compiled),
            new UseCaseChains(compiled)[useCase].Calls,
            new ClassDocs(compiled)
        ).Json();
    })
)
{
    /// <summary>The shapes of the classes that the named use case of the given source makes.</summary>
    public DrawnShapes(string useCase, string source) : this(
        useCase,
        new ParsedSources([source])
    )
    { }
}
