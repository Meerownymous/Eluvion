using Microsoft.CodeAnalysis;

namespace Eluvion.Rules;

/// <summary>
/// A set of the library's own interfaces, by metadata name, which answers whether a type the
/// compiler resolved is one of them.
/// </summary>
/// <remarks>
/// Both composition rules put this question, and each puts it to a set of its own: ELV1 to the
/// interfaces whose type arguments are a chain's value, ELV4 to the interfaces a chain is
/// assembled out of. The name asked for is the metadata one, so nothing is read off how a type
/// was spelled where it was used.
/// </remarks>
public sealed class Primitives(params string[] names)
{
    /// <summary>Whether the given type is one of them, whatever it was built with.</summary>
    public bool Holds(Compilation compilation, ITypeSymbol given) =>
        names.Any(name =>
            SymbolEqualityComparer.Default.Equals(
                given.OriginalDefinition,
                compilation.GetTypeByMetadataName(name)
            )
        );
}
