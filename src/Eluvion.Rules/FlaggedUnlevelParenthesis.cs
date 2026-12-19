using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV20, reported for a ")" closing a pair that spans lines, unless it begins its line, behind at most other closing
/// signs, at the indentation of the line holding its "(".
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedUnlevelParenthesis : DiagnosticAnalyzer
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv20 =
        new DiagnosticDescriptor(
            id: "ELV20",
            title: "A closing parenthesis stands level with its opening line",
            messageFormat: "This ')' closes a pair opened on line {0}. Begin a line with it, at the indentation of line {0}.",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A pair that spans lines shows where it ends by its closing sign alone, so the sign stands where the "
                + "line that opened the pair stands, and what lies between stands one level deeper.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#layout"
        );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Elv20);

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
        foreach (var pair in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodesAndSelf()
        )
        foreach (var closingSign in
            pair.ChildTokens()
                .Where(IsClosing)
        )
        foreach (var openingSign in
            pair.ChildTokens()
                .Where(token => token.IsKind(SyntaxKind.OpenParenToken))
        )
            if (!IsLevel(lines, openingSign, closingSign))
                context.ReportDiagnostic(
                    Diagnostic.Create(
                        Elv20,
                        closingSign.GetLocation(),
                        lines.Number(openingSign)
                    )
                );
    }

    private static bool IsClosing(SyntaxToken token) =>
        token.IsKind(SyntaxKind.CloseParenToken) && !token.IsMissing;

    /// <summary>Whether the pair stands on one line, or its ")" begins a line indented as the line of its "(".</summary>
    private static bool IsLevel(SourceLines lines, SyntaxToken openingSign, SyntaxToken closingSign) =>
        lines.Number(openingSign) == lines.Number(closingSign) ||
        lines.Begun(closingSign, "})]") && lines.Depth(openingSign) == lines.Depth(closingSign);
}
