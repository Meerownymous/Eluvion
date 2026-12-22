using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tests;

/// <summary>The shapes of the named classes of some sources, as code in a namespace makes them.</summary>
public sealed class DrawnShapes(IEnumerable<SyntaxTree> sources, string codeNamespace, string[] names, params string[] code) : SeedEnvelope<JsonNode>(
    new AsSeed<JsonNode>(() =>
        new ShapesDrawing(
            new NearestDeclarations(
                new SourceDeclarations(sources),
                codeNamespace
            ),
            new Doc(),
            names,
            code
        ).Json()
    )
);
