using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>ELV24, reported for a step that shares its line with another one.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedCrowdedLine : DiagnosticAnalyzer
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv24 =
        new DiagnosticDescriptor(
            id: "ELV24",
            title: "A line holds one step",
            messageFormat: "A step shares this line with another one. Begin a new line with '{0}'.",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A line holds one step whatever its length: a call behind the first of its chain, each argument of a "
                + "call that holds a call with arguments, and a body of more than one step begin lines of their own.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#layout"
        );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Elv24);

    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        analysis.RegisterSyntaxTreeAction(Analyze);
    }

    private static void Analyze(SyntaxTreeAnalysisContext context)
    {
        foreach (var token in
            new CrowdedTokens(
                context.Tree.GetRoot(context.CancellationToken)
            )
        )
            context.ReportDiagnostic(
                Diagnostic.Create(Elv24, token.GetLocation(), token.Text)
            );
    }
}
