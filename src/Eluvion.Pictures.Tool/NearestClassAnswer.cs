using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The class that a name or a creation means; an empty one where none is declared or a creation hands it another number of arguments.</summary>
public sealed class NearestClassAnswer(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations) : NodeAnswer<TypeDeclarationSyntax>
{
    // where the head of the class takes another number of arguments, the creation calls a constructor the head tells nothing of
    public override TypeDeclarationSyntax VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) =>
        new ClassParameters(
            Of(node.Type)
        ).Count() == Arguments(node)
            ? Of(node.Type)
            : DefaultVisit(node);

    public override TypeDeclarationSyntax VisitGenericName(GenericNameSyntax node) => Nearest(node);

    public override TypeDeclarationSyntax VisitIdentifierName(IdentifierNameSyntax node) => Nearest(node);

    // the classes that stand where the name says come ahead of the others
    public override TypeDeclarationSyntax VisitQualifiedName(QualifiedNameSyntax node) =>
        First(
            node.Right,
            Named(node.Right)
                .AsFiltered(declared => IsWhere(node, declared))
                .Concat(
                    Named(node.Right)
                )
        );

    public override TypeDeclarationSyntax VisitNullableType(NullableTypeSyntax node) => Of(node.ElementType);

    public override TypeDeclarationSyntax DefaultVisit(SyntaxNode node) => SyntaxFactory.ClassDeclaration("_");

    private TypeDeclarationSyntax Nearest(SimpleNameSyntax name) =>
        First(
            name,
            Named(name)
        );

    // the first class of the name that is made of as many arguments as the name has, or else the first of the name
    private TypeDeclarationSyntax First(SimpleNameSyntax name, IEnumerable<TypeDeclarationSyntax> named) =>
        named.AsFiltered(declared => declared.Arity == name.Arity)
            .Concat(named)
            .FirstOrDefault(
                DefaultVisit(name)
            );

    private IEnumerable<TypeDeclarationSyntax> Named(SimpleNameSyntax name) => declarations[name.Identifier.Text];

    // whether the class stands in the classes or the namespace that the name gives ahead of it
    private static bool IsWhere(QualifiedNameSyntax name, TypeDeclarationSyntax declared) =>
        $".{new QualifiedClassName(declared).Str()}".EndsWith(
            $".{new Joined(".", Parts(name)).Str()}",
            StringComparison.Ordinal
        );

    // the names that the given one is made of, without the arguments of any
    private static IEnumerable<string> Parts(QualifiedNameSyntax name) =>
        name.DescendantNodes(node => !node.IsKind(SyntaxKind.TypeArgumentList))
            .OfType<SimpleNameSyntax>()
            .AsMapped(part => part.Identifier.Text);

    private static int Arguments(ObjectCreationExpressionSyntax made) =>
        made.ChildNodes()
            .OfType<ArgumentListSyntax>()
            .Sum(arguments => arguments.Arguments.Count);
}
