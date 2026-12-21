using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>The name of the class a reference names, its namespace and its arguments left off, and any other node as it stands.</summary>
public sealed class MadeClassAnswer : NodeAnswer<string>
{
    public override string VisitGenericName(GenericNameSyntax node) => node.Identifier.Text;

    public override string VisitIdentifierName(IdentifierNameSyntax node) => node.Identifier.Text;

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
