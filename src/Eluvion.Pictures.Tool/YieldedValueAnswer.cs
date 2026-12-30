using Microsoft.CodeAnalysis;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Class of the value that a seed or section finally yields, without namespaces, or none if the compiler can't tell.</summary>
public sealed class YieldedValueAnswer(IMap<SyntaxTree, IReadOnlyList<SemanticModel>> models) : IAnswer<IEnumerable<string>>
{
    public IEnumerable<string> Of(SyntaxNode node) =>
        models[node.SyntaxTree]
            .AsMapped(model => model.GetTypeInfo(node).Type)
            .OfType<ITypeSymbol>()
            .SelectMany(made => made.AllInterfaces.Append(made))
            .OfType<INamedTypeSymbol>()
            .AsFiltered(made => made.Name is "ISeed" or "ISection")
            .Take(1)
            .AsMapped(made => made.TypeArguments[^1])
            .AsMapped(value => value.ToDisplayParts(WithoutNamespaces()))
            .AsFiltered(parts => !parts.Any(IsUnresolved))
            .AsMapped(parts => parts.ToDisplayString());

    private static SymbolDisplayFormat WithoutNamespaces() =>
        new(
            typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
            genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
            miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes
                | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier
        );

    private static bool IsUnresolved(SymbolDisplayPart part) =>
        part.Kind switch
        {
            SymbolDisplayPartKind.ErrorTypeName => $"{part}".Length == 0,
            SymbolDisplayPartKind.TypeParameterName => part.Symbol?.ContainingSymbol.Kind == SymbolKind.Method,
            _ => false
        };
}
