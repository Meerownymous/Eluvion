using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>Every use case in the given sources, a class that hands its chain to UseCaseEnvelope, as the rings of that chain.</summary>
public sealed class UseCaseChains(
    IEnumerable<SyntaxTree> trees,
    Func<string, IMap<string, Doc>> namespaceAsDocs,
    IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations
) : MapEnvelope<string, Chain>(
    new FirstPairMap<string, Chain>(() =>
        new SourceNodes<ClassDeclarationSyntax>(trees)
            .SelectMany(useCase =>
                Chained(useCase)
                    .AsMapped(chain =>
                        // the rings of a use case are read when it is asked for
                        new AsPair<string, Chain>(
                            useCase.Identifier.Text,
                            () => DescribedChain(useCase, chain, namespaceAsDocs, declarations)
                        )
                    )
            )
    )
)
{
    /// <summary>Every use case in the given sources, its docs and what its rings take from outside read from the same sources.</summary>
    public UseCaseChains(IEnumerable<SyntaxTree> trees) : this(
        trees,
        codeNamespace => new ClassDocs(trees, codeNamespace),
        new SourceDeclarations(trees)
    )
    { }

    // the use case, each class that it names being the one nearest to it
    private static Chain DescribedChain(
        ClassDeclarationSyntax useCase,
        InvocationExpressionSyntax chain,
        Func<string, IMap<string, Doc>> namespaceAsDocs,
        IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations
    )
    {
        var useCaseNamespace = new DeclaredNamespace(useCase)
            .Str();
        return new UseCaseChain(
            useCase,
            chain,
            namespaceAsDocs(useCaseNamespace),
            new NearestDeclarations(declarations, useCaseNamespace)
        ).Value();
    }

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
