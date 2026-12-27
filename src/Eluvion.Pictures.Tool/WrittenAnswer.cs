using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>A class reference as a picture writes it: a list as what it holds, a generic with its arguments, a name by its last part.</summary>
public sealed class WrittenAnswer : CSharpSyntaxVisitor<string>, IAnswer<string>
{
    public string Of(SyntaxNode node) =>
        new VisitedAnswer<string>(this)
            .Of(node);

    public override string VisitGenericName(GenericNameSyntax node) =>
        node.Identifier.Text is "IReadOnlyList" or "IReadOnlyCollection" or "IEnumerable" or "IList" or "List" or "ICollection"
            ? $"{Of(node.TypeArgumentList.Arguments[0])}[]"
            : $"{node.Identifier.Text}<{string.Join(", ", node.TypeArgumentList.Arguments.Select(Of))}>";

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
