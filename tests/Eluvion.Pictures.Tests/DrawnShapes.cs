using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga;

namespace Eluvion.Pictures.Tests;

/// <summary>The shapes of the classes that the named use case of the given sources makes, compiled against Eluvion.</summary>
public sealed class DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources, IScalar<Compilation> eluvion) : SeedEnvelope<JsonNode>(
    new AsSeed<JsonNode>(() =>
    {
        var library = eluvion.Value();
        var compiled = new SourceCompilation("App", sources, library)
            .Value();
        var models = new SourceModels(compiled);
        var classes = new ClassPartsAnswer(models);
        return new ShapesDrawing(
            classes,
            new YieldedValueAnswer(models),
            library,
            new UseCaseChains(compiled.SyntaxTrees, classes)[useCase].Calls,
            new ClassDocs(library.SyntaxTrees, classes)
        ).Json();
    })
)
{
    /// <summary>The shapes of the classes that the named use case of the given sources makes.</summary>
    public DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources) : this(
        useCase,
        sources,
        new SourceCompilation("Eluvion", [], new RuntimeLibraries())
    )
    { }

    /// <summary>The shapes of the classes that the named use case of the given source makes.</summary>
    public DrawnShapes(string useCase, string source) : this(
        useCase,
        new ParsedSources([source])
    )
    { }
}
