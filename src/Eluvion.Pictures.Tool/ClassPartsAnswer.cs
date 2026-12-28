using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The parts of the class a node means; none where no source declares it or a creation hands other arguments than its head takes.</summary>
public sealed class ClassPartsAnswer(IMap<SyntaxTree, IReadOnlyList<SemanticModel>> models) : CSharpSyntaxVisitor<IReadOnlyList<TypeDeclarationSyntax>>, IAnswer<IReadOnlyList<TypeDeclarationSyntax>>
{
    /// <summary>The parts of the class a node of the given sources means.</summary>
    public ClassPartsAnswer(Compilation sources) : this(new SourceModels(sources))
    { }

    public IReadOnlyList<TypeDeclarationSyntax> Of(SyntaxNode node) =>
        new VisitedAnswer<IReadOnlyList<TypeDeclarationSyntax>>(this)
            .Of(node);

    // where the head of the class takes other arguments, the creation calls a constructor the head tells nothing of
    public override IReadOnlyList<TypeDeclarationSyntax> VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) =>
        Takes(
            Of(node.Type),
            new ObjectCreations([node])
                .SelectMany(creation => creation.Arguments.Arguments)
                .ToList()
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
            models[declared.SyntaxTree]
                .AsMapped(model => model.GetDeclaredSymbol(declared))
                .OfType<ISymbol>()
        );

    private IReadOnlyList<TypeDeclarationSyntax> Named(NameSyntax name) =>
        Parts(
            models[name.SyntaxTree]
                .AsMapped(model => model.GetSymbolInfo(name))
                .SelectMany(Meant)
        );

    // the symbol that a name means, one that is internal to a library too
    private static IEnumerable<ISymbol> Meant(SymbolInfo named) =>
        new[] { named.Symbol }
            .OfType<ISymbol>()
            .Concat(
                named.CandidateSymbols.AsFiltered(_ => named.CandidateReason == CandidateReason.Inaccessible)
            );

    private static IReadOnlyList<TypeDeclarationSyntax> Parts(IEnumerable<ISymbol> meant) =>
        meant.OfType<INamedTypeSymbol>()
            .SelectMany(declared => declared.DeclaringSyntaxReferences)
            .AsMapped(part => part.GetSyntax())
            .OfType<TypeDeclarationSyntax>()
            // a source that is read twice declares its class once
            .DistinctBy(part => part.ToFullString())
            .ToList();

    // whether the head of the class takes the given arguments: each has a parameter, and each parameter that needs one
    private static bool Takes(IReadOnlyList<TypeDeclarationSyntax> parts, IReadOnlyList<ArgumentSyntax> arguments) =>
        new FilledParameters(parts, arguments)
            .Count() == arguments.Count
        && new ClassParameters(parts)
            .AsFiltered(parameter => !CanBeLeftOut(parameter))
            .Except(
                new FilledParameters(parts, arguments)
            ).Any() is false;

    // whether a creation may leave the parameter out: it has a default, or it is a params one
    private static bool CanBeLeftOut(ParameterSyntax parameter) =>
        parameter.Modifiers.Any(SyntaxKind.ParamsKeyword)
        || parameter.ChildNodes()
            .OfType<EqualsValueClauseSyntax>()
            .Any();
}
