using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Everything declared in a namespace and below it, including nested declarations.</summary>
public sealed class DeclaredSymbols(INamespaceOrTypeSymbol container) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        container.GetMembers()
            .OfType<INamespaceOrTypeSymbol>()
            .SelectMany(member =>
                new[] { member }
                    .OfType<INamedTypeSymbol>()
                    .Concat(
                        new DeclaredSymbols(member)
                    )
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
