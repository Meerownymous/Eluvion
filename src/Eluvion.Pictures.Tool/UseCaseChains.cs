using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>Every use case in the given trees, a class that hands its chain to UseCaseEnvelope, as the rings of that chain.</summary>
public sealed class UseCaseChains(
    IEnumerable<SyntaxTree> trees,
    IMap<string, Doc> docs,
    IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes
) : MapEnvelope<string, Chain>(
    new FirstPairMap<string, Chain>(() =>
        new SourceNodes<ClassDeclarationSyntax>(trees)
            .SelectMany(useCase =>
                Chained(useCase)
                    .AsMapped(chain =>
                        // the rings of a use case are read when it is asked for
                        new AsPair<string, Chain>(
                            useCase.Identifier.Text,
                            new UseCaseChain(useCase, chain, docs, classes).Value
                        )
                    )
            )
    )
)
{
    /// <summary>Every use case in the given sources, the docs of its calls read from the same sources.</summary>
    public UseCaseChains(Compilation sources) : this(sources.SyntaxTrees, new ClassPartsAnswer(sources))
    { }

    /// <summary>Every use case in the given trees, the docs of its calls read from the same trees.</summary>
    public UseCaseChains(IEnumerable<SyntaxTree> trees, IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes) : this(
        trees,
        new ClassDocs(trees, classes),
        classes
    )
    { }

    // the chain the class hands its UseCaseEnvelope, where it is a use case
    private static IEnumerable<InvocationExpressionSyntax> Chained(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ArgumentList.Arguments
                    .Take(1)
            ).AsMapped(argument => Unwrapped(argument.Expression))
            .OfType<InvocationExpressionSyntax>()
            .Take(1);

    // the chain the primary constructor hands to UseCaseEnvelope, its lambda, its await and its Yield left off
    private static ExpressionSyntax Unwrapped(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<LambdaExpressionSyntax>()
            .AsMapped(lambda => lambda.ExpressionBody)
            .OfType<ExpressionSyntax>()
            .Concat(
                new[] { expression }
                    .OfType<AwaitExpressionSyntax>()
                    .AsMapped(awaited => awaited.Expression)
            ).AsMapped(Unwrapped)
            .Concat(
                new MemberCalls([expression])
                    .AsFiltered(call => call.Name == "Yield")
                    .AsMapped(call => call.On)
            ).DefaultIfEmpty(expression)
            .First();
}
