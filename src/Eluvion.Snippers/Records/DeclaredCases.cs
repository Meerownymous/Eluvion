using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>Subclasses of a class, or the records that implement an interface in its own namespace.</summary>
public sealed class DeclaredCases(
    INamedTypeSymbol symbol,
    IReadOnlyCollection<INamedTypeSymbol> declared,
    Func<INamedTypeSymbol, bool> isStored
) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        (
            symbol.TypeKind switch
            {
                TypeKind.Class when !symbol.IsSealed && !isStored(symbol.OriginalDefinition) =>
                    declared.Where(candidate =>
                        new Lineage(candidate)
                            .Skip(1)
                            .Any(IsFitting)
                    ),
                TypeKind.Interface when !IsTrait() =>
                    Implementers()
                        .Where(candidate =>
                            candidate.IsRecord
                            && SymbolEqualityComparer.Default.Equals(candidate.ContainingNamespace, symbol.ContainingNamespace)
                        ),
                _ => Enumerable.Empty<INamedTypeSymbol>()
            }
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private bool IsTrait() =>
        Implementers()
            .Any(isStored);

    private IEnumerable<INamedTypeSymbol> Implementers() =>
        declared.Where(candidate => candidate.AllInterfaces.Any(IsFitting));

    private bool IsFitting(INamedTypeSymbol parent) =>
        SymbolEqualityComparer.Default.Equals(parent.OriginalDefinition, symbol.OriginalDefinition)
        && parent.TypeArguments
            .Zip(
                symbol.TypeArguments,
                (own, asked) => own.TypeKind == TypeKind.TypeParameter || SymbolEqualityComparer.Default.Equals(own, asked)
            ).All(fits => fits);
}
