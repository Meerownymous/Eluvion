using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>What a boundary returns: its last argument, or nothing if that is declared with <c>in</c>.</summary>
public sealed class BoundaryResults(INamedTypeSymbol boundary, IReadOnlyCollection<string> unions) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        boundary.TypeArguments
            .Skip(boundary.Arity - 1)
            .Where(_ => boundary.TypeParameters.Last().Variance != VarianceKind.In)
            .SelectMany(result => new CarriedParts(result, unions))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
