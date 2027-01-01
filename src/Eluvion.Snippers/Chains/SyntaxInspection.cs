using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Chains;

/// <summary>Inspection that finds each node of the given syntax kinds that meets the decision made for its compilation.</summary>
public sealed class SyntaxInspection(
    Func<Compilation, Func<SyntaxNodeAnalysisContext, bool>> compilationAsDecision,
    params SyntaxKind[] kinds
) : IInspection
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        analysis.RegisterCompilationStartAction(start =>
        {
            var decided = compilationAsDecision(start.Compilation);
            start.RegisterSyntaxNodeAction(
                context =>
                {
                    if (decided(context))
                        context.ReportDiagnostic(
                            Diagnostic.Create(finding, context.Node.GetLocation())
                        );
                },
                kinds
            );
        });
}
