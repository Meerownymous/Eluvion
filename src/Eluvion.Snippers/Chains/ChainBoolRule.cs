using System.Collections.Immutable;
using Eluvion.Snippers.Boilerplate;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Snippers.Chains;

/// <summary>
/// Rule ELV1_ChainBool, which flags every <c>bool</c> that a chain carries as its value through one of the library's own
/// interfaces.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class ChainBoolRule(string[] primitives) : DiagnosticAnalyzer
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

    private readonly DiagnosticDescriptor descriptor = new PagedDescriptor(
        "ELV1_ChainBool",
        "No bool in a chain's value",
        "Drop the bool and have the chain carry an object - "
            + "an IFact<T> asks the question, and a branching step or Matching turns the answer into a chain"
    ).Value();

    /// <summary>ELV1_ChainBool for the library's own interfaces that carry a chain's value.</summary>
    public ChainBoolRule() : this(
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

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => ImmutableArray.Create(descriptor);

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        inspection.Begin(context, descriptor);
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
