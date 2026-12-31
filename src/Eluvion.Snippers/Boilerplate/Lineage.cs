using System.Collections;
using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Class followed by all its base classes, nearest first.</summary>
public sealed class Lineage(INamedTypeSymbol symbol) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator()
    {
        yield return symbol;
        if (symbol.BaseType is { } parent)
            foreach (var ancestor in new Lineage(parent))
                yield return ancestor;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
