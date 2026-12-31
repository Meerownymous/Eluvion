using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>The nested input and the nested result with which a class fills its boundaries, one each at most.</summary>
public sealed class NestedContracts(
    INamedTypeSymbol symbol,
    IEnumerable<INamedTypeSymbol> boundaries,
    IReadOnlyCollection<string> unions
) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        First(boundary => new BoundaryInputs(boundary, unions))
            .Concat(
                First(boundary => new BoundaryResults(boundary, unions))
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<INamedTypeSymbol> First(Func<INamedTypeSymbol, IEnumerable<INamedTypeSymbol>> boundaryAsParts) =>
        boundaries.SelectMany(boundaryAsParts)
            .Select(part => part.OriginalDefinition)
            .Where(part =>
                part.TypeKind != TypeKind.Enum
                && SymbolEqualityComparer.Default.Equals(part.ContainingType, symbol)
            ).Take(1);
}
