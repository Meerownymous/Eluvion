using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The class a reference names or an expression makes, its namespace and its arguments left off, and any other node as it stands.</summary>
public sealed class MadeClassAnswer : CSharpSyntaxVisitor<string>, IAnswer<string>
{
    public string Of(SyntaxNode node) =>
        new VisitedAnswer<string>(this)
            .Of(node);

    public override string VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) => Of(node.Type);

    public override string VisitGenericName(GenericNameSyntax node) => node.Identifier.Text;

    public override string VisitIdentifierName(IdentifierNameSyntax node) => node.Identifier.Text;

    public override string VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override string VisitNullableType(NullableTypeSyntax node) => Marked(node.ElementType, "?");

    public override string VisitArrayType(ArrayTypeSyntax node) => Marked(node.ElementType, $"{node.RankSpecifiers}");

    public override string DefaultVisit(SyntaxNode node) => node.ToString();

    // the class of the given reference with the mark behind it; behind arguments the mark goes with them
    private string Marked(TypeSyntax reference, string mark) =>
        reference.DescendantNodesAndSelf()
            .OfType<GenericNameSyntax>()
            .AsMapped(_ => Of(reference))
            .FirstOrDefault($"{Of(reference)}{mark}");
}
