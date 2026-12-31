using System.Collections;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Chains;

/// <summary>Symbols that a compilation finds for the metadata names.</summary>
public sealed class ResolvedSymbols(Compilation compilation, IEnumerable<string> names) : IEnumerable<ISymbol>
{
    public IEnumerator<ISymbol> GetEnumerator() =>
        names.Select(compilation.GetTypeByMetadataName)
            .OfType<ISymbol>()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
