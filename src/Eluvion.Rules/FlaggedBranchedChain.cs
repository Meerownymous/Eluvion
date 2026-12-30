using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// Analyzer for ELV4, which flags every <c>if</c>, <c>switch</c> or conditional expression with a call that yields a chain
/// in it.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedBranchedChain(string[] primitives) : DiagnosticAnalyzer
{
    private readonly IInspection inspection = new SyntaxInspection(
        compilation =>
            HoldsChainCall(
                new ResolvedSymbols(compilation, primitives)
                    .ToImmutableHashSet(SymbolEqualityComparer.Default)
            ),
        SyntaxKind.IfStatement,
        SyntaxKind.SwitchStatement,
        SyntaxKind.SwitchExpression,
        SyntaxKind.ConditionalExpression
    );

    private readonly DiagnosticDescriptor elv4 =
        new DiagnosticDescriptor(
            id: "ELV4",
            title: "No control flow deciding a chain's shape",
            messageFormat:
                "Build the chain once and have a step decide at yield time - "
                + "BranchAsCraft, BranchAsEffect and BranchAsTrigger take the condition and both steps, and Matching narrows a flow on a fact",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A chain built inside a branch has its shape decided by the language around it, "
                + "so what the chain says is spread over the paths through a method instead of "
                + "standing in one reading.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-branch-is-a-step"
        );

    /// <summary>ELV4 for the library's own interfaces that chains are built from.</summary>
    public FlaggedBranchedChain() : this(
        [
            "Eluvion.ISeed`1",
            "Eluvion.ICraft`2",
            "Eluvion.IEffect`1",
            "Eluvion.IFlow`1",
            "Eluvion.ITrigger",
            "Eluvion.IReversible`2",
            "Eluvion.IReversibleSeed`2",
            "Eluvion.ISection`2",
            "Eluvion.IReversibleSection`3",
            "Eluvion.IUseCase`2"
        ]
    )
    { }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(elv4);

    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        inspection.Begin(analysis, elv4);
    }

    private static Func<SyntaxNodeAnalysisContext, bool> HoldsChainCall(ImmutableHashSet<ISymbol> primitives) =>
        context =>
            context.Node
                .DescendantNodes()
                .Where(node => node.IsKind(SyntaxKind.InvocationExpression))
                .Any(call => YieldsChain(context, primitives, call));

    private static bool YieldsChain(SyntaxNodeAnalysisContext context, ImmutableHashSet<ISymbol> primitives, SyntaxNode call) =>
        new[]
        {
            context.SemanticModel
                .GetTypeInfo(call, context.CancellationToken)
                .Type
        }.OfType<ITypeSymbol>()
            .Any(yielded =>
                primitives.Contains(yielded.OriginalDefinition)
                || yielded.AllInterfaces.Any(implemented => primitives.Contains(implemented.OriginalDefinition))
            );
}
