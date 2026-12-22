using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The class that a written name or a creation means, the first that the given declarations hold; an empty class where they hold none.</summary>
public sealed class NearestClassAnswer(IMap<string, IEnumerable<TypeDeclarationSyntax>> declarations) : NodeAnswer<TypeDeclarationSyntax>
{
    // where the head of the class takes another number of arguments, the creation calls a constructor the head tells nothing of
    public override TypeDeclarationSyntax VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) =>
        new ClassParameters(
            Of(node.Type)
        ).Count() == Arguments(node)
            ? Of(node.Type)
            : DefaultVisit(node);

    public override TypeDeclarationSyntax VisitGenericName(GenericNameSyntax node) => First(node);

    public override TypeDeclarationSyntax VisitIdentifierName(IdentifierNameSyntax node) => First(node);

    public override TypeDeclarationSyntax VisitQualifiedName(QualifiedNameSyntax node) => Of(node.Right);

    public override TypeDeclarationSyntax DefaultVisit(SyntaxNode node) => SyntaxFactory.ClassDeclaration("_");

    // the first class of the name that is made of as many arguments as the name has, or else the first of the name
    private TypeDeclarationSyntax First(SimpleNameSyntax name) =>
        declarations[name.Identifier.Text]
            .AsFiltered(declared => declared.Arity == name.Arity)
            .Concat(declarations[name.Identifier.Text])
            .FirstOrDefault(
                DefaultVisit(name)
            );

    private static int Arguments(ObjectCreationExpressionSyntax made) =>
        made.ChildNodes()
            .OfType<ArgumentListSyntax>()
            .Sum(arguments => arguments.Arguments.Count);
}
