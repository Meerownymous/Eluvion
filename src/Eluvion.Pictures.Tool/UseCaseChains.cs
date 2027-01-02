using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>Chain of every use case in the trees, which is each class that passes its chain to UseCaseEnvelope.</summary>
public sealed class UseCaseChains(
    IEnumerable<SyntaxTree> trees,
    IMap<string, Doc> docs,
    IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes
) : MapEnvelope<string, Chain>(
    new FirstPairMap<string, Chain>(() =>
        new SourceNodes<ClassDeclarationSyntax>(trees)
            .SelectMany(useCase =>
                ChainOfUseCase(useCase)
                    .AsMapped(chain =>
                        new AsPair<string, Chain>(
                            useCase.Identifier.Text,
                            new UseCaseChain(useCase, chain, docs, classes).Value
                        )
                    )
            )
    )
)
{
    /// <summary>Chain of every use case in the sources, with the docs of its calls from the same sources.</summary>
    public UseCaseChains(Compilation sources) : this(sources.SyntaxTrees, new ClassPartsAnswer(sources))
    { }

    /// <summary>Chain of every use case in the trees, with the docs of its calls from the same trees.</summary>
    public UseCaseChains(IEnumerable<SyntaxTree> trees, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes) : this(
        trees,
        new ClassDocs(trees, classes),
        classes
    )
    { }

    private static IEnumerable<InvocationExpressionSyntax> ChainOfUseCase(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ArgumentList.Arguments
                    .Take(1)
            ).AsMapped(argument =>
                new UnwrappedAnswer()
                    .Of(argument.Expression)
            ).OfType<InvocationExpressionSyntax>()
            .Take(1)
            .AsFiltered(chain =>
                new FlatChainCalls(chain)
                    .Where(call => call.Name == "RetryingWhen")
                    .All(retry =>
                        new RepeatedChain(retry)
                            .Any()
                    )
            );
}
