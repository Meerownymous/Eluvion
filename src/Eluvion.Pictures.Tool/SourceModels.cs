using Microsoft.CodeAnalysis;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>What the compiler knows of each source that the given ones hold or a library they are compiled against; none for any other.</summary>
public sealed class SourceModels(Compilation sources) : MapEnvelope<SyntaxTree, IReadOnlyList<SemanticModel>>(
    new BackFalling<SyntaxTree, IReadOnlyList<SemanticModel>>(
        // a model keeps what it was asked, so each is made once
        new Sticky<SyntaxTree, IReadOnlyList<SemanticModel>>(
            new FirstPairMap<SyntaxTree, IReadOnlyList<SemanticModel>>(() =>
                sources.References
                    .OfType<CompilationReference>()
                    .AsMapped(library => library.Compilation)
                    .Prepend(sources)
                    .SelectMany(compilation =>
                        compilation.SyntaxTrees
                            .AsMapped(source =>
                                new AsPair<SyntaxTree, IReadOnlyList<SemanticModel>>(
                                    source,
                                    [
                                        compilation.GetSemanticModel(source)
                                    ]
                                )
                            )
                    )
            )
        ),
        _ => []
    )
);
