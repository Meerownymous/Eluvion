using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// A rule reported wherever the compiler walks past one of the given syntax kinds and the decision
/// holds for it.
/// </summary>
/// <remarks>Its severity lives in <c>.editorconfig</c>, so the repository that installs it decides whether it fails a build.</remarks>
public abstract class FlaggedSyntax(
    Func<SyntaxNodeAnalysisContext, bool> flagged,
    params SyntaxKind[] kinds
) : DiagnosticAnalyzer
{
    // Roslyn asks a rule for this shape, so a rule of its own is its descriptor, its kinds and
    // what it makes of them. The rule names its descriptor in SupportedDiagnostics.
    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        analysis.RegisterSyntaxNodeAction(
            context =>
            {
                if (flagged(context))
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            SupportedDiagnostics.First(),
                            context.Node.GetLocation()
                        )
                    );
            },
            kinds
        );
    }
}
