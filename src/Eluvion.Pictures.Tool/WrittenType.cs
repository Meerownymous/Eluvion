using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// A type as a picture writes it: a list as what it holds, Comment[], another generic type with what it is of, a
/// qualified name by its last part, and any other type as it stands.
/// </summary>
public sealed class WrittenType : NodeAnswer<string>
{
    public override string VisitGenericName(GenericNameSyntax node) =>
        node.Identifier.Text is "IReadOnlyList" or "IReadOnlyCollection" or "IEnumerable" or "IList" or "List" or "ICollection"
            ? $"{Of(node.TypeArgumentList.Arguments[0])}[]"
            : $"{node.Identifier.Text}<{string.Join(", ", node.TypeArgumentList.Arguments.Select(Of))}>";

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
