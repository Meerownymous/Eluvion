using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Microsoft.CodeAnalysis;
using Tonga;
using Tonga.Scalar;

namespace Eluvion.Pictures.Tests;

/// <summary>Shapes of the classes that a use case of the given app creates, without those of Eluvion.</summary>
public sealed class DrawnShapes(string useCase, IScalar<Compilation> app, IScalar<Compilation> eluvion) : SeedEnvelope<JsonNode>(
    new AsSeed<JsonNode>(() =>
    {
        var library = eluvion.Value();
        var compiled = app.Value();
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
    /// <summary>Shapes of the classes that a use case in the given sources creates, compiled against Eluvion and checked for typos.</summary>
    public DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources, IScalar<Compilation> eluvion) : this(
        useCase,
        new TypoRejectingCompilation(
            new AsScalar<Compilation>(() =>
                new SourceCompilation(
                    "App",
                    sources,
                    eluvion.Value()
                ).Value()
            )
        ),
        eluvion
    )
    { }

    /// <summary>Shapes of the classes that a use case in the given sources creates, compiled without Eluvion.</summary>
    public DrawnShapes(string useCase, IEnumerable<SyntaxTree> sources) : this(
        useCase,
        new SourceCompilation("App", sources, new RuntimeLibraries()),
        new SourceCompilation("Eluvion", [])
    )
    { }

    /// <summary>Shapes of the classes that a use case in the given source creates, compiled without Eluvion.</summary>
    public DrawnShapes(string useCase, string source) : this(
        useCase,
        new ParsedSources([source])
    )
    { }
}
