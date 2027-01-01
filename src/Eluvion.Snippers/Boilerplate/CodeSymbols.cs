using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Everything that your own projects declare, without packages and the SDK.</summary>
public sealed class CodeSymbols(Compilation compilation, AnalyzerOptions options) : IEnumerable<INamedTypeSymbol>
{
    public IEnumerator<INamedTypeSymbol> GetEnumerator() =>
        compilation.SourceModule
            .ReferencedAssemblySymbols
            .Append(compilation.Assembly)
            .Where(assembly =>
                new IsOfTheCode(assembly, compilation, options)
                    .Holds()
            ).SelectMany(assembly => new DeclaredSymbols(assembly.GlobalNamespace))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
