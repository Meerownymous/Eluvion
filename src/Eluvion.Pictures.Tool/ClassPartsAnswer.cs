using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parts that declare the class which a node of the given sources means by the rules of C#; none where no source declares it.</summary>
public sealed class ClassPartsAnswer(Compilation sources) : NodeAnswer<IReadOnlyList<TypeDeclarationSyntax>>
{
    // where the head of the class takes another number of arguments, the creation calls a constructor the head tells nothing of
    public override IReadOnlyList<TypeDeclarationSyntax> VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) =>
        new ClassParameters(
            Of(node.Type)
        ).Count() == Arguments(node)
            ? Of(node.Type)
            : DefaultVisit(node);

    public override IReadOnlyList<TypeDeclarationSyntax> VisitClassDeclaration(ClassDeclarationSyntax node) => Declared(node);

    public override IReadOnlyList<TypeDeclarationSyntax> VisitRecordDeclaration(RecordDeclarationSyntax node) => Declared(node);

    public override IReadOnlyList<TypeDeclarationSyntax> VisitIdentifierName(IdentifierNameSyntax node) => Named(node);

    public override IReadOnlyList<TypeDeclarationSyntax> VisitGenericName(GenericNameSyntax node) => Named(node);

    public override IReadOnlyList<TypeDeclarationSyntax> VisitQualifiedName(QualifiedNameSyntax node) => Named(node);

    public override IReadOnlyList<TypeDeclarationSyntax> VisitAliasQualifiedName(AliasQualifiedNameSyntax node) => Named(node);

    public override IReadOnlyList<TypeDeclarationSyntax> VisitNullableType(NullableTypeSyntax node) => Of(node.ElementType);

    public override IReadOnlyList<TypeDeclarationSyntax> DefaultVisit(SyntaxNode node) => [];

    private IReadOnlyList<TypeDeclarationSyntax> Declared(TypeDeclarationSyntax declared) =>
        Parts(
            Models(declared.SyntaxTree)
                .AsMapped(model => model.GetDeclaredSymbol(declared))
        );

    private IReadOnlyList<TypeDeclarationSyntax> Named(NameSyntax name) =>
        Parts(
            Models(name.SyntaxTree)
                .AsMapped(model => model.GetSymbolInfo(name).Symbol)
        );

    // the model of the given source, which the sources hold or a library they are compiled against
    private IEnumerable<SemanticModel> Models(SyntaxTree source) =>
        sources.References
            .OfType<CompilationReference>()
            .AsMapped(library => library.Compilation)
            .Prepend(sources)
            .AsFiltered(compilation => compilation.ContainsSyntaxTree(source))
            .AsMapped(compilation => compilation.GetSemanticModel(source));

    private static IReadOnlyList<TypeDeclarationSyntax> Parts(IEnumerable<ISymbol?> meant) =>
        meant.OfType<INamedTypeSymbol>()
            .SelectMany(declared => declared.DeclaringSyntaxReferences)
            .AsMapped(part => part.GetSyntax())
            .OfType<TypeDeclarationSyntax>()
            .ToList();

    private static int Arguments(ObjectCreationExpressionSyntax made) =>
        made.ChildNodes()
            .OfType<ArgumentListSyntax>()
            .Sum(arguments => arguments.Arguments.Count);
}
