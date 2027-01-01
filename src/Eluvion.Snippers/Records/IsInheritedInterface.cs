using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>Whether a parent of the symbol in the same project already has the interface, with the same arguments.</summary>
public sealed class IsInheritedInterface(INamedTypeSymbol symbol, INamedTypeSymbol contract) : FactEnvelope(() =>
    new Lineage(symbol)
        .Skip(1)
        .Concat(symbol.AllInterfaces)
        .Where(parent => SymbolEqualityComparer.Default.Equals(parent.ContainingAssembly, symbol.ContainingAssembly))
        .Any(parent =>
            parent.OriginalDefinition
                .AllInterfaces
                .Contains(contract, SymbolEqualityComparer.Default)
        )
);
