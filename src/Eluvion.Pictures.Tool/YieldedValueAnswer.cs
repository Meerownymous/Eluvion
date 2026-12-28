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

    private static SymbolDisplayFormat WithoutNamespaces() =>
        // It writes Post, OneOf<Post, Stale>, Posting.Wish and string.
        new(
            typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
            genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
            miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes
                | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier
        );

    private static bool IsUnresolved(SymbolDisplayPart part) =>
        // The compiler leaves an unresolved part without a name, or as the type parameter of the method that is called.
        part.Kind switch
        {
            SymbolDisplayPartKind.ErrorTypeName => $"{part}".Length == 0,
            SymbolDisplayPartKind.TypeParameterName => part.Symbol?.ContainingSymbol.Kind == SymbolKind.Method,
            _ => false
        };
}
