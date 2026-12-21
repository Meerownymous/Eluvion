using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>A reference to a class as a picture writes it: a list as what it holds, a generic with its arguments, a qualified name by its last part.</summary>
public sealed class WrittenAnswer : NodeAnswer<string>
{
    public override string VisitGenericName(GenericNameSyntax node) =>
        node.Identifier.Text is "IReadOnlyList" or "IReadOnlyCollection" or "IEnumerable" or "IList" or "List" or "ICollection"
            ? $"{Of(node.TypeArgumentList.Arguments[0])}[]"
            : $"{node.Identifier.Text}<{string.Join(", ", node.TypeArgumentList.Arguments.Select(Of))}>";

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
