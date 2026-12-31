using System.Collections;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Tests.Examples;

/// <summary>Ids of what a rule reports for a piece of C#, and of every compiler error.</summary>
public sealed class ReportedIds(DiagnosticAnalyzer rule, string snippet, string editorConfig = "") : IEnumerable<string>
{
    public IEnumerator<string> GetEnumerator() =>
        new ReportedDiagnostics(rule, snippet, editorConfig)
            .Select(diagnostic => diagnostic.Id)
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
