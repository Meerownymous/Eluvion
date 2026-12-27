using System.Collections;
using Microsoft.CodeAnalysis;

namespace Eluvion.Rules;

/// <summary>The symbol that Roslyn bound, or none where it bound nothing.</summary>
public sealed class BoundSymbols<TSymbol>(TSymbol? symbol) : IEnumerable<TSymbol> where TSymbol : class, ISymbol
{
    // Roslyn answers null where the code names nothing, and OfType leaves null out.
    public IEnumerator<TSymbol> GetEnumerator() =>
        new[] { symbol }
            .OfType<TSymbol>()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
