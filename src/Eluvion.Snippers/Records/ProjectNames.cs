using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Boilerplate;

namespace Eluvion.Snippers.Records;

/// <summary>Names that the .editorconfig lists under a key for any file of the project, each once.</summary>
public sealed class ProjectNames(Compilation compilation, AnalyzerOptions options, string key) : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        compilation.SyntaxTrees
            .SelectMany(file =>
                new ListedNames(
                    options.AnalyzerConfigOptionsProvider.GetOptions(file),
                    key
                )
            ).Distinct()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
