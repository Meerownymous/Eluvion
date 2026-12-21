using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// A rule reported wherever the compiler walks past one of the given syntax kinds and the decision
/// it makes for the compilation holds for it.
/// </summary>
// Its severity lives in .editorconfig, so the repository that installs it decides whether it fails a build.
public abstract class FlaggedSyntax(
    Func<Compilation, Func<SyntaxNodeAnalysisContext, bool>> compilationAsDecision,
    params SyntaxKind[] kinds
) : DiagnosticAnalyzer
{
    // Roslyn asks a rule for this shape, so a rule of its own is its descriptor, its kinds and
    // what it makes of them. The rule names its descriptor in SupportedDiagnostics.
    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        // The decision is made once for a compilation, so what it resolves there is resolved once.
        analysis.RegisterCompilationStartAction(start =>
        {
            var decided = compilationAsDecision(start.Compilation);
            start.RegisterSyntaxNodeAction(
                context =>
                {
                    if (decided(context))
                        context.ReportDiagnostic(
                            Diagnostic.Create(
                                SupportedDiagnostics.First(),
                                context.Node.GetLocation()
                            )
                        );
                },
                kinds
            );
        });
    }
}
