using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The class an expression makes as its code writes it, its arguments included; an empty text where it makes none.</summary>
public sealed class WrittenClassAnswer : NodeAnswer<string>
{
    public override string VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) => node.Type.ToString();

    public override string DefaultVisit(SyntaxNode node) => "";
}
