using Microsoft.CodeAnalysis;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>The value that the seed or the section a node makes yields in the end, without its namespaces; none where the compiler cannot tell.</summary>
public sealed class YieldedValueAnswer(IMap<SyntaxTree, IReadOnlyList<SemanticModel>> models) : IAnswer<IEnumerable<string>>
{
    public IEnumerable<string> Of(SyntaxNode node) =>
        models[node.SyntaxTree]
            .AsMapped(model => model.GetTypeInfo(node).Type)
            .OfType<ITypeSymbol>()
            .SelectMany(made => made.AllInterfaces.Append(made))
            .OfType<INamedTypeSymbol>()
            // ISeed<Post> yields a Post, and ISection<Post, Stale> is finished into a seed of Stale
            .AsFiltered(made => made.Name is "ISeed" or "ISection")
            .Take(1)
            .AsMapped(made => made.TypeArguments[^1])
            .AsMapped(value => value.ToDisplayParts(WithoutNamespaces()))
            .AsFiltered(parts => !parts.Any(IsUnresolved))
            .AsMapped(parts => parts.ToDisplayString());

    // Post, OneOf<Post, Stale>, Posting.Wish, string
    private static SymbolDisplayFormat WithoutNamespaces() =>
        new(
            typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
            genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
            miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes
                | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier
        );

    // whether the compiler found nothing for this part of the value: it then leaves the part without a name, or as
    // the type parameter of the method that is called
    private static bool IsUnresolved(SymbolDisplayPart part) =>
        part.Kind switch
        {
            SymbolDisplayPartKind.ErrorTypeName => $"{part}".Length == 0,
            SymbolDisplayPartKind.TypeParameterName => part.Symbol?.ContainingSymbol.Kind == SymbolKind.Method,
            _ => false
        };
}
