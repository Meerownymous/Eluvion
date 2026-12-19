using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV22, reported for a "?" or ":" of a conditional spanning lines unless it begins a line one level under the line
/// the conditional starts on, two levels where the condition holds a broken chain.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedMisplacedConditionalSign : DiagnosticAnalyzer
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv22 =
        new DiagnosticDescriptor(
            id: "ELV22",
            title: "A broken conditional begins a line with each of its signs",
            messageFormat: "This '{0}' belongs to the conditional starting on line {1}. Begin a line with it, {2} under line {1}.",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A conditional that spans lines keeps its condition on the first, and each of its answers begins a "
                + "line of its own with its sign, so the two read as the two cases they are.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#layout"
        );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Elv22);

    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        analysis.RegisterSyntaxTreeAction(Analyze);
    }

    private static void Analyze(SyntaxTreeAnalysisContext context)
    {
        var lines = new SourceLines(
            context.Tree.GetText(context.CancellationToken)
        );
        foreach (var conditional in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .Where(node => node.IsKind(SyntaxKind.ConditionalExpression))
                .Where(conditional => SpansLines(lines, conditional))
        )
        {
            var start = conditional.GetFirstToken();
            var levels = HoldsBrokenChain(
                lines,
                conditional.ChildNodes()
                    .First()
            )
                    ? 2
                    : 1;
            foreach (var sign in conditional.ChildTokens())
                if (!lines.Begun(sign) || lines.Depth(sign) != lines.Depth(start) + 4 * levels)
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            Elv22,
                            sign.GetLocation(),
                            sign.Text,
                            lines.Number(start),
                            levels == 1 ? "one level" : "two levels"
                        )
                    );
        }
    }

    private static bool SpansLines(SourceLines lines, SyntaxNode node) =>
        lines.Number(node.GetFirstToken()) != lines.Number(node.GetLastToken());

    private static bool HoldsBrokenChain(SourceLines lines, SyntaxNode condition) =>
        condition.DescendantNodesAndSelf()
            .Any(end =>
                new ChainLinks(end)
                    .Any(link => lines.Begun(link.Dot))
            );
}
