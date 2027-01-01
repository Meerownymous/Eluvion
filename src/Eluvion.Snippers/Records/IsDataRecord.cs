using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>Whether it is a record of the project with values in it or in a subclass, and no generic container.</summary>
public sealed class IsDataRecord(INamedTypeSymbol symbol, IAssemblySymbol project) : FactEnvelope(() =>
    symbol is { IsRecord: true, Arity: 0 }
    && SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, project)
    && new DeclaredSymbols(project.GlobalNamespace)
        .Where(candidate =>
            new Lineage(candidate)
                .Contains(symbol, SymbolEqualityComparer.Default)
        ).Prepend(symbol)
        .SelectMany(candidate => new Lineage(candidate))
        .SelectMany(ancestor => new HandedOutValues(ancestor))
        .Any()
);
