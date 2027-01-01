using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>Object that an expression creates in place, or none.</summary>
public sealed class MadeObjectAnswer : CSharpSyntaxVisitor<IReadOnlyList<ObjectCreationExpressionSyntax>>, IAnswer<IReadOnlyList<ObjectCreationExpressionSyntax>>
{
    public IReadOnlyList<ObjectCreationExpressionSyntax> Of(SyntaxNode node) =>
        new NoNull<IReadOnlyList<ObjectCreationExpressionSyntax>>(() => Visit(node))
            .Value();

    public override IReadOnlyList<ObjectCreationExpressionSyntax> VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) => [node];

    public override IReadOnlyList<ObjectCreationExpressionSyntax> DefaultVisit(SyntaxNode node) => [];
}
