using System.Collections;
using Microsoft.CodeAnalysis;

namespace Eluvion.Rules;

/// <summary>The symbols a compilation knows by the given metadata names.</summary>
public sealed class ResolvedSymbols(Compilation compilation, IEnumerable<string> names) : IEnumerable<ISymbol>
{
    public IEnumerator<ISymbol> GetEnumerator() =>
        // Roslyn answers null for a name the compilation does not know, and OfType leaves null out.
        names.Select(compilation.GetTypeByMetadataName)
            .OfType<ISymbol>()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
