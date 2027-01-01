using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>What a boundary takes: the argument before its result, or the last one if it has no result.</summary>
public sealed class BoundaryInputs(INamedTypeSymbol boundary, IReadOnlyCollection<string> unions) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        boundary.TypeArguments
            .Reverse()
            .Skip(boundary.TypeParameters.Last().Variance == VarianceKind.In ? 0 : 1)
            .Take(1)
            .SelectMany(input => new CarriedParts(input, unions))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
