using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>An inspection that finds each node of the given syntax kinds for which the decision of its compilation holds.</summary>
public sealed class SyntaxInspection(
    Func<Compilation, Func<SyntaxNodeAnalysisContext, bool>> compilationAsDecision,
    params SyntaxKind[] kinds
) : IInspection
{
    public void Begin(AnalysisContext analysis, DiagnosticDescriptor finding) =>
        // The decision is made once for a compilation, so what it resolves there is resolved once.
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
