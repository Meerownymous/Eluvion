using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV1, reported wherever <c>bool</c> is the value a chain carries through one of the library's own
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
        // A step built in place names its value on itself, and the compiler names no type for the
        // name in "new AsEffect<bool>(...)" - it names one for the whole of it.
        SyntaxKind.ObjectCreationExpression
    );

    // A field of the analyzer: release tracking reads the descriptors off the analyzer's fields,
    // and RS2002 asks for every tracked rule to turn up there.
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

    /// <summary>ELV1 over the library's own interfaces that carry a chain's value.</summary>
    public FlaggedChainBool() : this(
        // Inside a step's own computation a bool is ordinary language, and a chain that does carry
        // a bool is reported at the interface carrying it. IFact<T> is none of them, for a fact is
        // asked about a value and carries none.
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

    /// <summary>Whether a bool stands among the values the chain would carry.</summary>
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

    /// <summary>
    /// The values a chain would carry where the symbol is one of the given interfaces, or implements one.
    /// </summary>
    private static IEnumerable<ITypeSymbol> CarriedValues(SyntaxNodeAnalysisContext context, ImmutableHashSet<ISymbol> primitives, ITypeSymbol symbol) =>
        // A step written as an envelope names the value on the envelope, and the interface behind
        // it carries it on.
        primitives.Contains(symbol.OriginalDefinition)
            ? WrittenArguments(context)
            : symbol.AllInterfaces
                .Where(implemented => primitives.Contains(implemented.OriginalDefinition))
                .SelectMany(implemented => implemented.TypeArguments);

    /// <summary>The arguments the generic name was written with, as the compiler reads each of them.</summary>
    private static IEnumerable<ITypeSymbol> WrittenArguments(SyntaxNodeAnalysisContext context) =>
        // A generic name's child nodes are the list of arguments it carries, and that list's own
        // children are the arguments themselves.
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
