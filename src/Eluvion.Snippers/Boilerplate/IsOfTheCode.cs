using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Whether the assembly is one of your own projects, and not part of a package or the SDK.</summary>
public sealed class IsOfTheCode(IAssemblySymbol assembly, Compilation compilation, AnalyzerOptions options) : FactEnvelope(() =>
    SymbolEqualityComparer.Default.Equals(assembly, compilation.Assembly) ||
    new ListedNames(
        options.AnalyzerConfigOptionsProvider.GlobalOptions,
        "build_property.SnippersProjects"
    ).Contains(assembly.Name)
);
