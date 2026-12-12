using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// A rule reported wherever the compiler walks past one of the given syntax kinds and the
/// given decision holds for it.
/// </summary>
/// <remarks>
/// The shape Roslyn asks of a rule, so a rule of its own is its descriptor, its kinds and what
/// it makes of them. The severity that makes it fail a build is not here: it lives in .editorconfig.
/// </remarks>
public abstract class FlaggedSyntax(
    DiagnosticDescriptor rule,
    Func<SyntaxNodeAnalysisContext, bool> flagged,
    params SyntaxKind[] kinds
) : DiagnosticAnalyzer
{
    /// <summary>A rule reported wherever the compiler walks past one of the given syntax kinds.</summary>
    protected FlaggedSyntax(DiagnosticDescriptor rule, params SyntaxKind[] kinds)
        : this(rule, _ => true, kinds)
    { }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(rule);

    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        analysis.RegisterSyntaxNodeAction(
            context =>
            {
                if (flagged(context))
                    context.ReportDiagnostic(
                        Diagnostic.Create(rule, context.Node.GetLocation())
                    );
            },
            kinds
        );
    }
}
