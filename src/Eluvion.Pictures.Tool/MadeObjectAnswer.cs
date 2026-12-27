using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The object an expression makes in place, or none.</summary>
public sealed class MadeObjectAnswer : NodeAnswer<IReadOnlyList<ObjectCreationExpressionSyntax>>
{
    public override IReadOnlyList<ObjectCreationExpressionSyntax> VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) => [node];

    public override IReadOnlyList<ObjectCreationExpressionSyntax> DefaultVisit(SyntaxNode node) => [];
}
