using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;

namespace Eluvion.Snippers.Records;

/// <summary>Each stored record that a caller of the interface can reach, such as "Page.Order: Order is stored".</summary>
public sealed class StoredCrossings(
    INamedTypeSymbol boundary,
    IReadOnlyDictionary<INamedTypeSymbol, string> pathByStored,
    HashSet<INamedTypeSymbol> declared,
    CancellationToken token
) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        new ReachedSymbols(
            boundary.TypeArguments.SelectMany(WithCases),
            written => new NamedParts(written),
            reached =>
                declared.Contains(reached) && !pathByStored.ContainsKey(reached)
                    ? HandedOut(reached)
                    : Enumerable.Empty<(string, ITypeSymbol)>(),
            token
        ).Where(reached => pathByStored.ContainsKey(reached.Symbol))
            .Select(reached =>
                $"{Place(reached.Path, reached.Symbol)}{Name(reached.Symbol)} is stored{Origin(pathByStored[reached.Symbol], reached.Symbol)}"
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private string Name(INamedTypeSymbol symbol) =>
        declared.Any(other => other.Name == symbol.Name && !SymbolEqualityComparer.Default.Equals(other, symbol)) ? symbol.ToDisplayString() : symbol.Name;

    private static string Place(string path, INamedTypeSymbol symbol) =>
        path == symbol.Name ? string.Empty : $"{path}: ";

    private static string Origin(string path, INamedTypeSymbol symbol) =>
        path == symbol.Name ? string.Empty : $" as {path}";

    private IEnumerable<(string Step, ITypeSymbol Next)> HandedOut(INamedTypeSymbol symbol) =>
        symbol.GetMembers()
            .Where(member =>
                (!member.IsStatic || member is IMethodSymbol { MethodKind: MethodKind.Conversion })
                && !new IsHidden(member)
                    .Holds()
            ).OrderBy(member => member.Kind == SymbolKind.Method)
            .SelectMany(member =>
                Answers(member)
                    .SelectMany(WithCases)
                    .Select(answer => ($".{member.Name}", answer))
            ).Concat(
                symbol.AllInterfaces
                    .Prepend(symbol.BaseType)
                    .OfType<ITypeSymbol>()
                    .Select(parent => (string.Empty, parent))
            );

    private IEnumerable<ITypeSymbol> WithCases(ITypeSymbol written) =>
        new NamedParts(written)
            .Where(part => declared.Contains(part.OriginalDefinition))
            .SelectMany(part => new DeclaredCases(part, declared, pathByStored.ContainsKey))
            .Prepend(written);

    private static IEnumerable<ITypeSymbol> Answers(ISymbol member) =>
        member switch
        {
            IFieldSymbol field => new[] { field.Type },
            IPropertySymbol property => new[] { property.Type },
            IEventSymbol happening => new[] { happening.Type },
            IMethodSymbol
            {
                Name: not "<Clone>$",
                MethodKind: MethodKind.Ordinary or MethodKind.DelegateInvoke or MethodKind.Conversion
            } method =>
                method.Parameters
                    .SelectMany(HandedBack)
                    .Prepend(method.ReturnType),
            _ => Enumerable.Empty<ITypeSymbol>()
        };

    private static IEnumerable<ITypeSymbol> HandedBack(IParameterSymbol parameter) =>
        parameter.RefKind == RefKind.Out
            ? new[] { parameter.Type }
            : new NamedParts(parameter.Type)
                .Select(part => part.DelegateInvokeMethod)
                .OfType<IMethodSymbol>()
                .SelectMany(callback => callback.Parameters)
                .Select(handed => handed.Type);
}
