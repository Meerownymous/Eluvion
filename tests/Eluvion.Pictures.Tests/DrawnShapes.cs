using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tests;

/// <summary>The shapes of the classes that the named use case of the given sources makes.</summary>
public sealed class DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources) : SeedEnvelope<JsonNode>(
    new AsSeed<JsonNode>(async () =>
    {
        var chain = await new ReadChain(useCase, sources)
            .Yield();
        return new ShapesDrawing(
            new NearestDeclarations(
                new SourceDeclarations(sources),
                chain.Namespace
            ),
            new Doc(),
            chain.Uses,
            chain.Rings.AsMapped(ring => ring.Code)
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
