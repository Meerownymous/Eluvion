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

    public override IReadOnlyList<TypeDeclarationSyntax> VisitObjectCreationExpression(ObjectCreationExpressionSyntax node) =>
        // where the head of the class takes other arguments, the creation calls a constructor the head tells nothing of
        HeadTakesArguments(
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
                .SelectMany(MeantOrInaccessible)
        );

    private static IEnumerable<ISymbol> MeantOrInaccessible(SymbolInfo named) =>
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

    private static bool HeadTakesArguments(IReadOnlyList<TypeDeclarationSyntax> parts, IReadOnlyList<ArgumentSyntax> arguments) =>
        new FilledParameters(parts, arguments)
            .Count() == arguments.Count
        && new ClassParameters(parts)
            .AsFiltered(parameter => !CanBeLeftOut(parameter))
            .Except(
                new FilledParameters(parts, arguments)
            ).Any() is false;

    private static bool CanBeLeftOut(ParameterSyntax parameter) =>
        parameter.Modifiers.Any(SyntaxKind.ParamsKeyword)
        || parameter.ChildNodes()
            .OfType<EqualsValueClauseSyntax>()
            .Any();
}
