using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV23, reported for an expression body whose "=&gt;" begins a line, whose "await" stands below its "=&gt;", or whose
/// broken chain or conditional begins behind the "=&gt;".
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedMisplacedExpressionBody : DiagnosticAnalyzer
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv23 =
        new DiagnosticDescriptor(
            id: "ELV23",
            title: "A broken expression body begins below its arrow",
            messageFormat: "{0}",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A signature line ends with its '=>', or with '=> await' where the body awaits, so that a body "
                + "spanning lines begins on a line of its own and reads from its first step down.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#layout"
        );

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(Elv23);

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
        foreach (var body in
            context.Tree.GetRoot(context.CancellationToken)
                .DescendantNodes()
                .Where(node => node.IsKind(SyntaxKind.ArrowExpressionClause))
        )
        {
            var arrow = body.ChildTokens()
                .First();
            var expression = body.ChildNodes()
                .First();
            if (lines.Begun(arrow))
                Report(context, arrow, "End the line before with this '=>'.");
            else if (expression.IsKind(SyntaxKind.AwaitExpression) && lines.Begun(expression.GetFirstToken()))
                Report(context, expression.GetFirstToken(), "Put this 'await' behind its '=>'.");
            else if (IsBroken(lines, expression) && !lines.Begun(
                Operand(expression)
                    .GetFirstToken()
            ))
                Report(
                    context,
                    Operand(expression)
                        .GetFirstToken(),
                    "Begin a line with this expression."
                );
        }
    }

    private static void Report(SyntaxTreeAnalysisContext context, SyntaxToken token, string advice) =>
        context.ReportDiagnostic(
            Diagnostic.Create(Elv23, token.GetLocation(), advice)
        );

    /// <summary>What the body awaits, or the body itself where it awaits nothing.</summary>
    private static SyntaxNode Operand(SyntaxNode body) =>
        body.IsKind(SyntaxKind.AwaitExpression)
            ? body.ChildNodes()
                .First()
            : body;

    private static bool IsBroken(SourceLines lines, SyntaxNode body) =>
        body.IsKind(SyntaxKind.ConditionalExpression)
            ? lines.Number(body.GetFirstToken()) != lines.Number(body.GetLastToken())
            : new ChainLinks(
                Operand(body)
            )
                .Any(link => lines.Begun(link.Dot));
}
