using System.Collections.Immutable;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Chains;

/// <summary>
/// Rule ELV4_BranchedChain, which flags every <c>if</c>, <c>switch</c> or conditional expression with a call that yields a chain
/// in it.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class BranchedChainRule(string[] primitives) : DiagnosticAnalyzer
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

    private readonly DiagnosticDescriptor descriptor = new PagedDescriptor(
        "ELV4_BranchedChain",
        "No control flow deciding a chain's shape",
        "Build the chain once and have a step decide at yield time - "
            + "BranchAsCraft, BranchAsEffect and BranchAsTrigger take the condition and both steps, and Matching narrows a flow on a fact"
    ).Value();

    /// <summary>ELV4_BranchedChain for the library's own interfaces that chains are built from.</summary>
    public BranchedChainRule() : this(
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

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        inspection.Begin(context, descriptor);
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
