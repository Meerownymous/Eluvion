using Microsoft.CodeAnalysis;

namespace Eluvion.Rules;

/// <summary>
/// The library's own interfaces, known by their metadata names, so nothing is read off how a name
/// was spelled where it was used.
/// </summary>
public sealed class MetadataNamedPrimitives(params string[] names) : IPrimitives
{
    public bool Holds(Compilation compilation, ITypeSymbol given) =>
        names.Any(name =>
            SymbolEqualityComparer.Default.Equals(
                given.OriginalDefinition,
                compilation.GetTypeByMetadataName(name)
            )
        );
}
