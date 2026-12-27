using Microsoft.CodeAnalysis;

namespace Eluvion.Rules;

/// <summary>Symbols that a compilation knows by their metadata names.</summary>
public sealed class ResolvedSymbols(Compilation compilation, IEnumerable<string> names) : HashSet<ISymbol>(
    names.Select(compilation.GetTypeByMetadataName)
        .OfType<ISymbol>(),
    SymbolEqualityComparer.Default
);
