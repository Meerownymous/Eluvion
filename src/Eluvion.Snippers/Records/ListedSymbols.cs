using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Everything that the .editorconfig lists as stored, by its own name or by its namespace, also from a package.</summary>
public sealed class ListedSymbols(Compilation compilation, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    private readonly SymbolDisplayFormat fullName = new(typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces);

    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        new ProjectNames(compilation, options, "eluvion.stored_namespaces")
            .Concat(
                new ProjectNames(compilation, options, "snippers.inner_namespaces")
            ).SelectMany(name => new NamedNamespaces(compilation.GlobalNamespace, name))
            .SelectMany(space => new DeclaredSymbols(space))
            .Concat(
                new ProjectNames(compilation, options, "eluvion.stored_types")
                    .SelectMany(SymbolsNamed)
            ).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private IEnumerable<INamedTypeSymbol> SymbolsNamed(string name)
    {
        var simpleName = name.Split('.')
            .Last();
        return compilation.SourceModule
            .ReferencedAssemblySymbols
            .Append(compilation.Assembly)
            .Where(assembly => assembly.TypeNames.Contains(simpleName))
            .SelectMany(assembly => new DeclaredSymbols(assembly.GlobalNamespace))
            .Where(symbol => symbol.Name == name || symbol.ToDisplayString(fullName) == name);
    }
}
