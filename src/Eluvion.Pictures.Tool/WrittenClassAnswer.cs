using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The class an expression makes as its code writes it, its arguments included, and any other node as it stands.</summary>
public sealed class WrittenClassAnswer : NodeAnswer<string>
{
    public override string VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) => node.Type.ToString();

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
