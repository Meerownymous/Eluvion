using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Class that a node names or creates, without its namespace and arguments, or the unchanged code of any other node.</summary>
public sealed class MadeClassAnswer : CSharpSyntaxVisitor<string>, IAnswer<string>
{
    public string Of(SyntaxNode node) =>
        new NoNull<string>(() => Visit(node))
            .Value();

    public override string VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) => Of(node.Type);

    public override string VisitGenericName(GenericNameSyntax node) => node.Identifier.Text;

    public override string VisitIdentifierName(IdentifierNameSyntax node) => node.Identifier.Text;

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string VisitNullableType(NullableTypeSyntax node) => GenericOrMarked(node.ElementType, "?");

    public override string VisitArrayType(ArrayTypeSyntax node) => GenericOrMarked(node.ElementType, $"{node.RankSpecifiers}");

    public override string DefaultVisit(SyntaxNode node) => node.ToString();

    private string GenericOrMarked(TypeSyntax reference, string mark) =>
        reference.DescendantNodesAndSelf()
            .OfType<GenericNameSyntax>()
            .AsMapped(_ => Of(reference))
            .FirstOrDefault($"{Of(reference)}{mark}");
}
