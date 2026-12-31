using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>IUseCase of Eluvion and the generic interfaces listed in the .editorconfig, as a symbol fills them.</summary>
public sealed class Boundaries(INamedTypeSymbol symbol, Location place, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator()
    {
        var names = new ListedNames(options, place, "eluvion.use_case_interfaces")
            .ToArray();
        return symbol.AllInterfaces
            .Prepend(symbol)
            .Where(contract =>
                contract is { TypeKind: TypeKind.Interface, IsGenericType: true }
                && (IsEluvions(contract) || names.Contains(contract.Name))
            ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private static bool IsEluvions(INamedTypeSymbol contract) =>
        contract is { Name: "IUseCase", Arity: 2, ContainingNamespace: { Name: "Eluvion", ContainingNamespace.IsGlobalNamespace: true } };
}
