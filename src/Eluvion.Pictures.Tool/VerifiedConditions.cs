using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The conditions a use case is verified against, in their order, as the docs of their classes describe them.</summary>
public sealed class VerifiedConditions(IAnswer<IReadOnlyList<TypeDeclarationSyntax>> classes, IEnumerable<ExpressionSyntax> conditions)
    : EnumerableEnvelope<Condition>(
        conditions.OfType<ObjectCreationExpressionSyntax>()
            .AsMapped(made =>
                DescribedCondition(
                    made,
                    classes.Of(made.Type)
                )
            )
    )
{
    private static Condition DescribedCondition(ObjectCreationExpressionSyntax made, IReadOnlyList<TypeDeclarationSyntax> parts) =>
        new(
            new MadeClassAnswer()
                .Of(made),
            // the envelope holds an AsCase, which answers with the value it is handed last
            new ClassBases(parts)
                .OfType<PrimaryConstructorBaseTypeSyntax>()
                .Take(1)
                .SelectMany(envelope =>
                    new ObjectCreations(
                        LastMade(envelope.ArgumentList)
                    )
                ).SelectMany(held => LastMade(held.Arguments))
                .AsMapped(answer =>
                    new MadeClassAnswer()
                        .Of(answer)
                ).FirstOrDefault(""),
            new DeclarationDoc(parts)
                .Value()
                .Txt
        );

    // the object that the last argument makes in place, or none
    private static IEnumerable<ObjectCreationExpressionSyntax> LastMade(ArgumentListSyntax arguments) =>
        arguments.Arguments
            .TakeLast(1)
            .SelectMany(argument => argument.ChildNodes())
            .OfType<ObjectCreationExpressionSyntax>();
}
