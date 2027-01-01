using System;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Boilerplate;

/// <summary>Inspection that begins with the given function.</summary>
public abstract class InspectionEnvelope(Action<AnalysisContext, DiagnosticDescriptor> begin) : IInspection
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) => begin(analysis, finding);
}
