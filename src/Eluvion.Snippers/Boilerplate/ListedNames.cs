using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Names from a comma-separated option, or none if the option isn't set.</summary>
public sealed class ListedNames(AnalyzerConfigOptions options, string key) : IEnumerable<string>
{
    /// <summary>Names that the .editorconfig lists for the file at the given location.</summary>
    public ListedNames(AnalyzerOptions options, Location place, string key) : this(
        place.SourceTree is { } file
            ? options.AnalyzerConfigOptionsProvider.GetOptions(file)
            : options.AnalyzerConfigOptionsProvider.GlobalOptions,
        key
    )
    { }

    public IEnumerator<string> GetEnumerator() =>
        (options.TryGetValue(key, out var names) ? names : string.Empty)
            .Split(',')
            .Select(name => name.Trim())
            .Where(name => name.Length > 0)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
