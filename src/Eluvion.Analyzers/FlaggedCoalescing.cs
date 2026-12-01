using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Analyzers;

/// <summary>ELV17, reported for every <c>??</c> the compiler walks past.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedCoalescing : DiagnosticAnalyzer
{
    private static readonly DiagnosticDescriptor Elv17 =
        new DiagnosticDescriptor(
            id: "ELV17",
            title: "No ??",
            messageFormat:
                "Drop the '??' and have the value decided where it comes from - "
                + "Arrived<T> at a boundary, IOptional<T> or an empty IFlow<T> inside a chain",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A coalescing operator hands a stand-in to code that was handed nothing, so the "
                + "absence is settled at run time instead of in the design.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#elegant-objects"
        );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Elv17);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(
            found => found.ReportDiagnostic(Diagnostic.Create(Elv17, found.Node.GetLocation())),
            SyntaxKind.CoalesceExpression,
            SyntaxKind.CoalesceAssignmentExpression
        );
    }
}
