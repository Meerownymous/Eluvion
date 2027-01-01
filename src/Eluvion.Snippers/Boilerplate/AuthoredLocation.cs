using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>First place where an author declared the symbol, skipping generated files.</summary>
public sealed class AuthoredLocation(ISymbol symbol, AnalyzerOptions options) : ScalarEnvelope<Location>(() =>
    symbol.Locations
        .Where(location =>
            location.SourceTree is { } file &&
            !new IsGenerated(file, options)
                .Holds()
        ).DefaultIfEmpty(symbol.Locations[0])
        .First()
);
