using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>Inspection of code that reports what it finds.</summary>
public interface IInspection
{
    /// <summary>Starts to report each finding as the given diagnostic.</summary>
    void Begin(AnalysisContext analysis, DiagnosticDescriptor finding);
}
