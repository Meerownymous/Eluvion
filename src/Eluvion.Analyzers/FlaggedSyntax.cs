using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Analyzers;

/// <summary>
/// A rule reported wherever the compiler walks past one of the given syntax kinds.
/// </summary>
/// <remarks>
/// The shape Roslyn asks of a rule, so a rule of its own is its descriptor and its kinds and
/// nothing else. The severity that makes it fail a build is not here: it lives in .editorconfig.
/// </remarks>
public abstract class FlaggedSyntax(DiagnosticDescriptor rule, params SyntaxKind[] kinds) : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(rule);

    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        analysis.RegisterSyntaxNodeAction(
            context => context.ReportDiagnostic(Diagnostic.Create(rule, context.Node.GetLocation())),
            kinds
        );
    }
}
