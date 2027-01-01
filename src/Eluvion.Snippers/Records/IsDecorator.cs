using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Whether a constructor of the class takes something with the same input and the same result as the boundary.</summary>
public sealed class IsDecorator(
    INamedTypeSymbol symbol,
    INamedTypeSymbol boundary,
    IReadOnlyCollection<string> unions,
    AnalyzerOptions options
) : FactEnvelope(() =>
    symbol.InstanceConstructors
        .SelectMany(constructor => constructor.Parameters)
        .SelectMany(parameter => new NamedParts(parameter.Type))
        .SelectMany(part =>
            new Boundaries(
                part,
                new AuthoredLocation(symbol, options)
                    .Value(),
                options
            )
        ).Any(inner =>
            new BoundaryInputs(inner, unions)
                .SequenceEqual(new BoundaryInputs(boundary, unions), SymbolEqualityComparer.Default)
            && new BoundaryResults(inner, unions)
                .SequenceEqual(new BoundaryResults(boundary, unions), SymbolEqualityComparer.Default)
        )
);
