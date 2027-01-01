using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>The symbol with its elements and generic arguments, but only the first case of a union, because the others are refusals.</summary>
public sealed class CarriedParts(ITypeSymbol symbol, IReadOnlyCollection<string> unions) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        (
            symbol switch
            {
                IArrayTypeSymbol array => new CarriedParts(array.ElementType, unions),
                INamedTypeSymbol { IsGenericType: true } union when IsAnyUnion(union) =>
                    PartsOf(
                        union.TypeArguments
                            .Take(1)
                    ),
                INamedTypeSymbol { TypeKind: not TypeKind.Error } named =>
                    PartsOf(named.TypeArguments)
                        .Prepend(named),
                _ => Enumerable.Empty<INamedTypeSymbol>()
            }
        ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private bool IsAnyUnion(INamedTypeSymbol named) =>
        unions.Contains(named.Name)
        || new IsUnion(named)
            .Holds();

    private IEnumerable<INamedTypeSymbol> PartsOf(IEnumerable<ITypeSymbol> arguments) =>
        arguments.SelectMany(argument => new CarriedParts(argument, unions));
}
