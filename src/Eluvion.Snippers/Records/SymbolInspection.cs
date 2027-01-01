using System;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Records;

/// <summary>Inspection that runs the given action on each class, record and interface.</summary>
public sealed class SymbolInspection(Action<SymbolAnalysisContext, DiagnosticDescriptor> report) : InspectionEnvelope((analysis, finding) =>
    analysis.RegisterSymbolAction(symbol => report(symbol, finding), SymbolKind.NamedType)
);
