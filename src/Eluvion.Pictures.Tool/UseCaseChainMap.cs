using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Map;

namespace Eluvion.Pictures.Tool;

/// <summary>Every use case in the given sources, a class that hands its chain to UseCaseEnvelope, as the rings of that chain.</summary>
public sealed class UseCaseChainMap(IEnumerable<SyntaxTree> trees, IMap<string, Doc> docs, ILookup<string, TypeDeclarationSyntax> declarations)
    : MapEnvelope<string, Chain>(
        new AsMap<string, Chain>(() =>
            trees.SelectMany(tree =>
                tree.GetRoot()
                    .DescendantNodes()
                    .OfType<ClassDeclarationSyntax>()
            ).SelectMany(useCase =>
                Chained(useCase)
                    .Select(chain =>
                        // the rings of a use case are read when it is asked for
                        new AsPair<string, Chain>(
                            useCase.Identifier.Text,
                            () =>
                                new UseCaseChainScalar(useCase, chain, docs, declarations)
                                    .Value()
                        )
                    )
                // the map keeps the last use case of a name, and the first one counts
            ).DistinctBy(useCase => useCase.Key())
        )
    )
{
    /// <summary>Every use case in the given sources, what its rings take from outside read from the same sources.</summary>
    public UseCaseChainMap(IEnumerable<SyntaxTree> trees, IMap<string, Doc> docs) : this(trees, docs, new SourceDeclarations(trees))
    { }

    // the chain the class hands its UseCaseEnvelope, where it is a use case
    private static IEnumerable<InvocationExpressionSyntax> Chained(ClassDeclarationSyntax declared) =>
        new UseCaseBases(declared)
            .SelectMany(envelope =>
                envelope.ArgumentList.Arguments
                    .Take(1)
            ).Select(argument => Unwrapped(argument.Expression))
            .OfType<InvocationExpressionSyntax>()
            .Take(1);

    // the chain the primary constructor hands to UseCaseEnvelope, its lambda, its await and its Yield left off
    private static ExpressionSyntax Unwrapped(ExpressionSyntax expression) =>
        new[] { expression }
            .OfType<LambdaExpressionSyntax>()
            .Select(lambda => lambda.ExpressionBody)
            .OfType<ExpressionSyntax>()
            .Concat(
                new[] { expression }
                    .OfType<AwaitExpressionSyntax>()
                    .Select(awaited => awaited.Expression)
            ).Select(Unwrapped)
            .Concat(
                new MemberCalls(expression)
                    .Where(call => call.Name == "Yield")
                    .Select(call => call.On)
            ).DefaultIfEmpty(expression)
            .First();
}
