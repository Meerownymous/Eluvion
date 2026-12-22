using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parts of the class a node means; none where no source declares it or a creation hands other arguments than its head takes.</summary>
public sealed class ClassPartsAnswer(Compilation sources) : NodeAnswer<IReadOnlyList<TypeDeclarationSyntax>>
{
    // where the head of the class takes other arguments, the creation calls a constructor the head tells nothing of
    public override IReadOnlyList<TypeDeclarationSyntax> VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) =>
        Takes(
            Of(node.Type),
            Arguments(node)
        )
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
                .AsMapped(model => model.GetSymbolInfo(name))
                .SelectMany(Meant)
        );

    // the symbol that a name means, one that is internal to a library too
    private static IEnumerable<ISymbol?> Meant(SymbolInfo named) =>
        new[] { named.Symbol }
            .Concat(
                named.CandidateSymbols.AsFiltered(_ => named.CandidateReason == CandidateReason.Inaccessible)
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
            // a source that is read twice declares its class once
            .DistinctBy(part => part.ToFullString())
            .ToList();

    // whether the head of the class takes the given arguments: each has a parameter, and each parameter that needs one
    private static bool Takes(IReadOnlyList<TypeDeclarationSyntax> parts, IReadOnlyList<ArgumentSyntax> arguments) =>
        arguments.All(argument =>
            new FilledParameter(parts, argument)
                .Any()
        )
        && new ClassParameters(parts)
            .AsFiltered(parameter => !MayStayEmpty(parameter))
            .Except(
                arguments.SelectMany(argument => new FilledParameter(parts, argument))
            ).Any() is false;

    // whether a creation may leave the parameter out: it has a default, or it is a params one
    private static bool MayStayEmpty(ParameterSyntax parameter) =>
        parameter.Modifiers.Any(SyntaxKind.ParamsKeyword)
        || parameter.ChildNodes()
            .OfType<EqualsValueClauseSyntax>()
            .Any();

    private static IReadOnlyList<ArgumentSyntax> Arguments(ObjectCreationExpressionSyntax made) =>
        made.ChildNodes()
            .OfType<ArgumentListSyntax>()
            .SelectMany(list => list.Arguments)
            .ToList();
}
