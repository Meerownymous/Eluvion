using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// The name of the class a type names, its namespace and its type arguments left off: CommittedBranch for
/// Apia.CommittedBranch&lt;Post&gt;. A type of another kind is written as it stands.
/// </summary>
public sealed class MadeClass : NodeAnswer<string>
{
    public override string VisitGenericName(GenericNameSyntax node) => node.Identifier.Text;

    public override string VisitIdentifierName(IdentifierNameSyntax node) => node.Identifier.Text;

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
