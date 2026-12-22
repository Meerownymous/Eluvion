using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.List;

namespace Eluvion.Pictures.Tool;

/// <summary>The conditions a use case is verified against, in their order, as the given declarations describe them.</summary>
public sealed class VerifiedConditions(ILookup<string, TypeDeclarationSyntax> declarations, IEnumerable<ExpressionSyntax> conditions, string home)
    : ListEnvelope<Condition>(
        new AsList<Condition>(
            conditions.OfType<ObjectCreationExpressionSyntax>()
                .Select(made =>
                    Read(
                        made,
                        new NearestClasses(declarations, made, home)
                            .Take(1)
                    )
                )
        )
    )
{
    private static Condition Read(ObjectCreationExpressionSyntax made, IEnumerable<(ClassDeclarationSyntax Class, ParameterListSyntax Parameters)> classes) =>
        new(
            new MadeClassAnswer()
                .Of(made.Type),
            // a case answers with the value its envelope is handed last
            classes.SelectMany(declared =>
                declared.Class
                    .ChildNodes()
                    .OfType<BaseListSyntax>()
            ).SelectMany(list => list.Types)
                .OfType<PrimaryConstructorBaseTypeSyntax>()
                .Take(1)
                .SelectMany(envelope => envelope.ArgumentList.Arguments.TakeLast(1))
                .SelectMany(argument =>
                    argument.ChildNodes()
                        .OfType<ObjectCreationExpressionSyntax>()
                ).Select(answer =>
                    new MadeClassAnswer()
                        .Of(answer.Type)
                ).FirstOrDefault(""),
            classes.SelectMany(declared => new SummaryWords(declared.Class))
                .FirstOrDefault("")
        );
}
