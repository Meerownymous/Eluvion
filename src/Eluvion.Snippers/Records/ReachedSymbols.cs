using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>Everything that the given origins lead to, each once with the shortest path to it, such as Order.Customer.</summary>
public sealed class ReachedSymbols(
    IEnumerable<ITypeSymbol> origins,
    Func<ITypeSymbol, IEnumerable<INamedTypeSymbol>> symbolAsParts,
    Func<INamedTypeSymbol, IEnumerable<(string Step, ITypeSymbol Next)>> symbolAsSteps,
    CancellationToken token
) : IEnumerable<(INamedTypeSymbol Symbol, string Path)>
{
    public IEnumerator<(INamedTypeSymbol Symbol, string Path)> GetEnumerator()
    {
        var seen = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        var pending = new Queue<(INamedTypeSymbol Symbol, string Path)>(
            origins.SelectMany(symbolAsParts)
                .Select(part => (part, part.Name))
        );
        while (pending.Count > 0)
        {
            token.ThrowIfCancellationRequested();
            var (symbol, path) = pending.Dequeue();
            if (seen.Add(symbol.OriginalDefinition))
            {
                yield return (symbol.OriginalDefinition, path);
                foreach (var (step, next) in symbolAsSteps(symbol.OriginalDefinition))
                    foreach (var part in symbolAsParts(next))
                        pending.Enqueue((part, path + step));
            }
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
