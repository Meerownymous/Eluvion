using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>Class reference as a picture shows it, with a list as its items, a generic with its arguments and a name without its namespace.</summary>
public sealed class WrittenAnswer : CSharpSyntaxVisitor<string>, IAnswer<string>
{
    public string Of(SyntaxNode node) =>
        new NoNull<string>(() => Visit(node))
            .Value();

    public override string VisitGenericName(GenericNameSyntax node) =>
        node.Identifier.Text is "IReadOnlyList" or "IReadOnlyCollection" or "IEnumerable" or "IList" or "List" or "ICollection"
            ? $"{Of(node.TypeArgumentList.Arguments[0])}[]"
            : $"{node.Identifier.Text}<{string.Join(", ", node.TypeArgumentList.Arguments.Select(Of))}>";

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string DefaultVisit(SyntaxNode node) => node.ToString();
}
