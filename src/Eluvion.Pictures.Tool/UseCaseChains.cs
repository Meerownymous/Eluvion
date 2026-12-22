using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>Every use case in the given sources, a class that hands its chain to UseCaseEnvelope, as the rings of that chain.</summary>
public sealed class UseCaseChains : ReadOnlyDictionaryEnvelope<string, Chain>
{
    private sealed record Declared(ClassDeclarationSyntax Class, InvocationExpressionSyntax Chain);

    /// <summary>Every use case in the given sources, what its rings take from outside read from the same sources.</summary>
    public UseCaseChains(IEnumerable<SyntaxTree> trees, IReadOnlyDictionary<string, Doc> docs) : this(trees, docs, new SourceDeclarations(trees))
    { }

    /// <summary>Every use case in the given sources, what its rings take from outside read from the declarations.</summary>
    public UseCaseChains(IEnumerable<SyntaxTree> trees, IReadOnlyDictionary<string, Doc> docs, ILookup<string, TypeDeclarationSyntax> declarations)
        : this(
            new Lazy<ILookup<string, Declared>>(() => UseCases(trees)),
            docs,
            declarations
        )
    { }

    // the use cases by the name of their class; the rings of one are read when it is asked
    private UseCaseChains(Lazy<ILookup<string, Declared>> declared, IReadOnlyDictionary<string, Doc> docs, ILookup<string, TypeDeclarationSyntax> declarations)
        : base(
            () => declared.Value.Select(named => named.Key),
            name =>
                declared.Value[name]
                    .Select(useCase =>
                        new ChainScalar(useCase.Class, useCase.Chain, docs, declarations)
                            .Value()
                    )
        )
    { }

    private static ILookup<string, Declared> UseCases(IEnumerable<SyntaxTree> trees) =>
        trees.SelectMany(tree =>
            tree.GetRoot()
                .DescendantNodes()
                .OfType<ClassDeclarationSyntax>()
        ).SelectMany(declared =>
            new UseCaseEnvelopes(declared)
                .SelectMany(envelope =>
                    envelope.ArgumentList.Arguments
                        .Take(1)
                ).Select(argument => Unwrapped(argument.Expression))
                .OfType<InvocationExpressionSyntax>()
                .Take(1)
                .Select(chain => new Declared(declared, chain))
        ).ToLookup(useCase => useCase.Class.Identifier.Text);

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
