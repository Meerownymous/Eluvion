using Microsoft.CodeAnalysis;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>What the compiler knows about each source, including those of the libraries, or none for an unknown source.</summary>
public sealed class SourceModels(Compilation sources) : MapEnvelope<SyntaxTree, IReadOnlyList<SemanticModel>>(
    new BackFalling<SyntaxTree, IReadOnlyList<SemanticModel>>(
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
        ),
        _ => []
    )
);
