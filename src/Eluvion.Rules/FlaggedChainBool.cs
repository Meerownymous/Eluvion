using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// Analyzer for ELV1, which flags every <c>bool</c> that a chain carries as its value through one of the library's own
/// interfaces.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedChainBool(string[] primitives) : DiagnosticAnalyzer
{
    private readonly IInspection inspection = new SyntaxInspection(
        compilation =>
            CarriesBool(
                new ResolvedSymbols(compilation, primitives)
                    .ToImmutableHashSet(SymbolEqualityComparer.Default)
            ),
        SyntaxKind.GenericName,
        SyntaxKind.ObjectCreationExpression
    );

    private readonly DiagnosticDescriptor elv1 =
        new DiagnosticDescriptor(
            id: "ELV1",
            title: "No bool in a chain's value",
            messageFormat:
                "Drop the bool and have the chain carry an object - "
                + "an IFact<T> asks the question, and a branching step or Matching turns the answer into a chain",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A bool as a chain's value hands the next step a yes or no to make sense of, so "
                + "the two outcomes the chain should carry as objects travel it as one bool.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-count-makes-the-decision"
        );

    /// <summary>ELV1 for the library's own interfaces that carry a chain's value.</summary>
    public FlaggedChainBool() : this(
        [
            "Eluvion.ISeed`1",
            "Eluvion.ICraft`2",
            "Eluvion.IEffect`1",
            "Eluvion.IFlow`1",
            "Eluvion.IReversible`2",
            "Eluvion.IReversibleSeed`2",
            "Eluvion.ISection`2",
            "Eluvion.IReversibleSection`3",
            "Eluvion.IUseCase`2"
        ]
    )
    { }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(elv1);

    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        inspection.Begin(analysis, elv1);
    }

    private static Func<SyntaxNodeAnalysisContext, bool> CarriesBool(ImmutableHashSet<ISymbol> primitives) =>
        context =>
            new[]
            {
                context.SemanticModel
                    .GetTypeInfo(context.Node, context.CancellationToken)
                    .Type
            }.OfType<ITypeSymbol>()
                .SelectMany(symbol => CarriedValues(context, primitives, symbol))
                .Any(value => value.SpecialType == SpecialType.System_Boolean);

    private static IEnumerable<ITypeSymbol> CarriedValues(SyntaxNodeAnalysisContext context, ImmutableHashSet<ISymbol> primitives, ITypeSymbol symbol) =>
        primitives.Contains(symbol.OriginalDefinition)
            ? WrittenArguments(context)
            : symbol.AllInterfaces
                .Where(implemented => primitives.Contains(implemented.OriginalDefinition))
                .SelectMany(implemented => implemented.TypeArguments);

    private static IEnumerable<ITypeSymbol> WrittenArguments(SyntaxNodeAnalysisContext context) =>
        context.Node
            .ChildNodes()
            .SelectMany(list => list.ChildNodes())
            .SelectMany(argument =>
                new[]
                {
                    context.SemanticModel
                        .GetTypeInfo(argument, context.CancellationToken)
                        .Type
                }.OfType<ITypeSymbol>()
            );
}
