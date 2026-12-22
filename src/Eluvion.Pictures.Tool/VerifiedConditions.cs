using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The conditions a use case is verified against, in their order, as the given declarations describe them.</summary>
public sealed class VerifiedConditions(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations, IEnumerable<ExpressionSyntax> conditions)
    : EnumerableEnvelope<Condition>(
        conditions.OfType<ObjectCreationExpressionSyntax>()
            .AsMapped(made =>
                DescribedCondition(
                    made,
                    new NearestClassAnswer(declarations)
                        .Of(made.Type)
                )
            )
    )
{
    private static Condition DescribedCondition(ObjectCreationExpressionSyntax made, TypeDeclarationSyntax declared) =>
        new(
            new MadeClassAnswer()
                .Of(made),
            // a case answers with the value its envelope is handed last
            new ClassBases(declared)
                .OfType<PrimaryConstructorBaseTypeSyntax>()
                .Take(1)
                .SelectMany(envelope => envelope.ArgumentList.Arguments.TakeLast(1))
                .SelectMany(argument =>
                    argument.ChildNodes()
                        .OfType<ObjectCreationExpressionSyntax>()
                ).AsMapped(answer =>
                    new MadeClassAnswer()
                        .Of(answer)
                ).FirstOrDefault(""),
            new DeclarationDoc(declared)
                .Value()
                .Txt
        );
}
