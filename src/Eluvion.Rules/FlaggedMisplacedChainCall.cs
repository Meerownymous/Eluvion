using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV21, reported in a fluent chain that spans lines at a ".", for a call behind the first that shares its line, and
/// for a "." that begins a line at another depth than one level under the line the chain starts on.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedMisplacedChainCall : DiagnosticAnalyzer
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv21 =
        new DiagnosticDescriptor(
            id: "ELV21",
            title: "A broken chain takes a line for each further call",
            messageFormat: "This '.' belongs to the chain starting on line {0}. Begin a line with it, one level under line {0}.",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A chain read from top to bottom is a list of its steps, so a chain that breaks at all gives every "
                + "call behind its first step a line of its own, one level under the line it starts on.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#layout"
        );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Elv21);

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
        foreach (var end in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
        )
        {
            var links = new ChainLinks(end)
                .ToList();
            if (links.Any(link => lines.Begun(link.Dot)))
                foreach (var link in links.Where(link => IsMisplaced(lines, link)))
                    context.ReportDiagnostic(
                        Diagnostic.Create(
                            Elv21,
                            link.Dot.GetLocation(),
                            lines.Number(link.Start)
                        )
                    );
        }
    }

    private static bool IsMisplaced(SourceLines lines, (SyntaxToken Dot, SyntaxToken Start, bool IsLaterCall) link) =>
        lines.Begun(link.Dot)
            ? lines.Depth(link.Dot) != lines.Depth(link.Start) + 4
            : link.IsLaterCall;
}
