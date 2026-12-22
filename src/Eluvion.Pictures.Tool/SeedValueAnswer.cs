using Microsoft.CodeAnalysis;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>What the seed that a node makes holds, written without its namespaces; none where the compiler cannot tell.</summary>
public sealed class SeedValueAnswer(IMap<SyntaxTree, IReadOnlyList<SemanticModel>> models) : IAnswer<IEnumerable<string>>
{
    public IEnumerable<string> Of(SyntaxNode node) =>
        models[node.SyntaxTree]
            .AsMapped(model => model.GetTypeInfo(node).Type)
            .OfType<ITypeSymbol>()
            .SelectMany(made => made.AllInterfaces.Append(made))
            .OfType<INamedTypeSymbol>()
            .AsFiltered(made => made.Name == "ISeed")
            .SelectMany(seed => seed.TypeArguments)
            .Take(1)
            .AsMapped(value => value.ToDisplayParts(Written()))
            .AsFiltered(parts => !parts.Any(IsOpen))
            .AsMapped(parts => parts.ToDisplayString());

    // Post, OneOf<Post, Stale>, Posting.Wish, string
    private static SymbolDisplayFormat Written() =>
        new(
            typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypes,
            genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters,
            miscellaneousOptions: SymbolDisplayMiscellaneousOptions.UseSpecialTypes
                | SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier
        );

    // whether the compiler found nothing for this part of the value: it then leaves the part without a name, or as
    // the type parameter of the method that is called
    private static bool IsOpen(SymbolDisplayPart part) =>
        part.Kind switch
        {
            SymbolDisplayPartKind.ErrorTypeName => $"{part}".Length == 0,
            SymbolDisplayPartKind.TypeParameterName => part.Symbol?.ContainingSymbol.Kind == SymbolKind.Method,
            _ => false
        };
}
