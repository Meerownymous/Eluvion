using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Boundaries that a class or an interface has with filled arguments, if its project has no tests.</summary>
public sealed class ShapedBoundaries(INamedTypeSymbol symbol, Location place, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        new Boundaries(symbol, place, options)
            .Where(boundary =>
                boundary.TypeArguments
                    .Any(argument => argument.TypeKind != TypeKind.TypeParameter)
                && !new IsTestProject(options)
                    .Holds()
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
