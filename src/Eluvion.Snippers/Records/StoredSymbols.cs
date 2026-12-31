using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Everything that a storage keeps or the .editorconfig lists, without enums and generic containers, each with the path to it.</summary>
public sealed class StoredSymbols(
    Compilation compilation,
    IReadOnlyCollection<INamedTypeSymbol> declared,
    HashSet<INamedTypeSymbol> listed,
    AnalyzerOptions options,
    CancellationToken token
) : IEnumerable<(INamedTypeSymbol Symbol, string Path)>
{
    public IEnumerator<(INamedTypeSymbol Symbol, string Path)> GetEnumerator()
    {
        var origins = StoredArguments()
            .Concat(listed)
            .ToArray();
        var named = new HashSet<INamedTypeSymbol>(
            origins.SelectMany(origin => new NamedParts(origin))
                .Select(part => part.OriginalDefinition),
            SymbolEqualityComparer.Default
        );
        return new ReachedSymbols(
            origins,
            written => new NamedParts(written),
            symbol => IsStored(symbol, named) ? KeptValues(symbol) : Enumerable.Empty<(string, ITypeSymbol)>(),
            token
        ).Where(reached => IsStored(reached.Symbol, named))
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<ITypeSymbol> StoredArguments()
    {
        var storing = new HashSet<string>(
            new ProjectNames(compilation, options, "eluvion.storing_types")
        );
        var writtenByName = compilation.SyntaxTrees
            .Where(_ => storing.Count > 0)
            .SelectMany(file =>
                file.GetRoot(token)
                    .DescendantNodes()
                    .OfType<SimpleNameSyntax>()
            ).ToLookup(name => name.Identifier.ValueText);
        return storing.Concat(
            Declarers(storing)
                .SelectMany(declarer => StoringNames(declarer, storing, writtenByName.Contains))
        ).Distinct()
            .SelectMany(name => writtenByName[name])
            .GroupBy(name => name.SyntaxTree)
            .SelectMany(WrittenSymbols)
            .SelectMany(written => new NamedParts(written))
            .SelectMany(part => new Lineage(part))
            .Where(part => storing.Contains(part.Name))
            .SelectMany(part => part.TypeArguments);
    }

    private IEnumerable<INamedTypeSymbol> Declarers(HashSet<string> storing) =>
        storing.Count == 0
            ? Enumerable.Empty<INamedTypeSymbol>()
            : compilation.SourceModule
                .ReferencedAssemblySymbols
                .Where(assembly =>
                    assembly.TypeNames
                        .Select(name => name.Split('`')[0])
                        .Any(storing.Contains)
                ).SelectMany(assembly => new DeclaredSymbols(assembly.GlobalNamespace))
                .Concat(declared);

    private static IEnumerable<string> StoringNames(
        INamedTypeSymbol declarer,
        HashSet<string> storing,
        Func<string, bool> isWritten
    ) =>
        declarer.GetMembers()
            .OfType<IMethodSymbol>()
            .Where(method =>
                isWritten(method.Name)
                && new NamedParts(method.ReturnType)
                    .Any(part => storing.Contains(part.Name))
            ).Select(method => method.Name)
            .Concat(
                new[] { declarer }
                    .Where(symbol =>
                        isWritten(symbol.Name)
                        && new Lineage(symbol)
                            .Any(ancestor => storing.Contains(ancestor.Name))
                    ).Select(symbol => symbol.Name)
            );

    private IEnumerable<ITypeSymbol> WrittenSymbols(IGrouping<SyntaxTree, SimpleNameSyntax> names)
    {
        var model = compilation.GetSemanticModel(names.Key);
        return names.Select(name => model.GetSymbolInfo(name, token).Symbol)
            .SelectMany(symbol =>
                symbol switch
                {
                    INamedTypeSymbol named => new ITypeSymbol[] { named },
                    IMethodSymbol method => new[] { method.ReturnType },
                    _ => Enumerable.Empty<ITypeSymbol>()
                }
            );
    }

    private bool IsStored(INamedTypeSymbol symbol, HashSet<INamedTypeSymbol> named) =>
        IsOwnShape(symbol) && (!symbol.IsGenericType || named.Contains(symbol));

    private static IEnumerable<(string Step, ITypeSymbol Next)> KeptValues(INamedTypeSymbol symbol)
    {
        var lineage = new Lineage(symbol)
            .Select(ancestor => symbol.IsRecord ? ancestor : ancestor.OriginalDefinition)
            .ToArray();
        return lineage.SelectMany(ancestor => ancestor.GetMembers())
            .Where(member =>
                !member.IsStatic
                && !new IsHidden(member)
                    .Holds()
            ).SelectMany(member =>
                member switch
                {
                    IFieldSymbol field => new[] { ($".{field.Name}", field.Type) },
                    IPropertySymbol property when IsKept(property) => new[] { ($".{property.Name}", property.Type) },
                    _ => Enumerable.Empty<(string, ITypeSymbol)>()
                }
            ).Concat(
                lineage.Skip(1)
                    .OfType<ITypeSymbol>()
                    .Select(parent => (string.Empty, parent))
            );
    }

    private static bool IsKept(IPropertySymbol property) =>
        property.SetMethod is { }
        || property.ContainingType
            .GetMembers()
            .OfType<IFieldSymbol>()
            .Any(field => SymbolEqualityComparer.Default.Equals(field.AssociatedSymbol, property));

    private bool IsOwnShape(INamedTypeSymbol symbol) =>
        symbol.TypeKind != TypeKind.Enum
        && (
            new IsOfTheCode(symbol.ContainingAssembly, compilation, options)
                .Holds()
            || listed.Contains(symbol)
        );
}
