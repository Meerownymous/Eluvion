using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Eluvion.Pictures.Tool;

/// <summary>Cases of a OneOf, or none for any other node.</summary>
public sealed class UnionCasesAnswer : CSharpSyntaxVisitor<IReadOnlyList<TypeSyntax>>, IAnswer<IReadOnlyList<TypeSyntax>>
{
    public IReadOnlyList<TypeSyntax> Of(SyntaxNode node) =>
        new NoNull<IReadOnlyList<TypeSyntax>>(() => Visit(node))
            .Value();

    public override IReadOnlyList<TypeSyntax> VisitGenericName(GenericNameSyntax node) =>
        node.Identifier.Text == "OneOf" ? node.TypeArgumentList.Arguments : [];

    public override IReadOnlyList<TypeSyntax> DefaultVisit(SyntaxNode node) => [];
}
