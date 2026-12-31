using System;
using System.Linq;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Whether the project says that it has tests, with its property IsTestProject.</summary>
public sealed class IsTestProject(AnalyzerOptions options) : FactEnvelope(() =>
    new ListedNames(
        options.AnalyzerConfigOptionsProvider.GlobalOptions,
        "build_property.IsTestProject"
    ).Contains("true", StringComparer.OrdinalIgnoreCase)
);
