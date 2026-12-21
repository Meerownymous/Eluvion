using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace Eluvion.Rules;

/// <summary>What a rule asks of the compilation it analyzes.</summary>
public static class CompilationSmarts
{
    /// <summary>
    /// The symbols the compilation knows by the given metadata names, so nothing is read off how a
    /// name was spelled where it was used.
    /// </summary>
    public static ImmutableHashSet<ISymbol> Resolved(this Compilation compilation, IEnumerable<string> names) =>
        names.Select(compilation.GetTypeByMetadataName)
            .OfType<ISymbol>()
            .ToImmutableHashSet<ISymbol>(SymbolEqualityComparer.Default);
}
