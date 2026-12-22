using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The class a reference names or an expression makes, its namespace and its arguments left off, and any other node as it stands.</summary>
public sealed class MadeClassAnswer : NodeAnswer<string>
{
    public override string VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) => Of(node.Type);

    public override string VisitGenericName(GenericNameSyntax node) => node.Identifier.Text;

    public override string VisitIdentifierName(IdentifierNameSyntax node) => node.Identifier.Text;

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
