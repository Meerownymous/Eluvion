using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The conditions a use case is verified against, in their order, as the given declarations describe them.</summary>
public sealed class VerifiedConditions(ILookup<string, TypeDeclarationSyntax> declarations, IEnumerable<ExpressionSyntax> conditions, string home)
    : EnumerableEnvelope<Condition>(
        conditions.OfType<ObjectCreationExpressionSyntax>()
            .Select(made =>
                Read(
                    made,
                    new NearestClass(declarations, made, home)
                )
            )
    )
{
    private static Condition Read(ObjectCreationExpressionSyntax made, IEnumerable<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)> classes) =>
        new(
            new MadeClassAnswer()
                .Of(made),
            // a case answers with the value its envelope is handed last
            classes.SelectMany(declared => new ClassBases(declared.Class))
                .OfType<PrimaryConstructorBaseTypeSyntax>()
                .Take(1)
                .SelectMany(envelope => envelope.ArgumentList.Arguments.TakeLast(1))
                .SelectMany(argument =>
                    argument.ChildNodes()
                        .OfType<ObjectCreationExpressionSyntax>()
                ).Select(answer =>
                    new MadeClassAnswer()
                        .Of(answer)
                ).FirstOrDefault(""),
            classes.SelectMany(declared => new SummaryWords(declared.Class))
                .Select(words => words.Str())
                .FirstOrDefault("")
        );
}
