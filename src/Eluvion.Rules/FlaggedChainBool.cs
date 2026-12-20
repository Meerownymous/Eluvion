using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV1, reported wherever <c>bool</c> stands as a type argument of one of the library's own
/// interfaces, which is a chain carrying a yes or no as its value.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedChainBool() : FlaggedSyntax(
    Elv1,
    CarriesBool,
    SyntaxKind.GenericName,
    // A step built in place names its value on itself, and the compiler names no type for the
    // name in "new AsEffect<bool>(...)" - it names one for the whole of it.
    SyntaxKind.ObjectCreationExpression
)
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv1 =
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
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#composing-a-use-case"
        );

    /// <summary>
    /// The library's own interfaces whose type arguments are a chain's value: what a seed yields,
    /// what a craft takes and yields, what an effect acts on, what a flow spawns and what a
    /// reversible section carries on.
    /// </summary>
    /// <remarks>
    /// <c>IFact&lt;T&gt;</c> is not one of them. A fact is asked about a value instead of
    /// carrying one, and inside a step's own computation a bool is ordinary language; a chain
    /// that does carry a bool is reported at the interface carrying it.
    /// </remarks>
    private static readonly Primitives ValueCarryingPrimitives = new Primitives(
        "Eluvion.ISeed`1",
        "Eluvion.ICraft`2",
        "Eluvion.IEffect`1",
        "Eluvion.IFlow`1",
        "Eluvion.IReversible`2",
        "Eluvion.IReversibleSeed`2"
    );

    /// <summary>Whether a bool stands among the values the chain would carry.</summary>
    private static bool CarriesBool(SyntaxNodeAnalysisContext context) =>
        CarriedValues(context)
            .Any(value => value?.SpecialType == SpecialType.System_Boolean);

    /// <summary>
    /// The values a chain would carry where the node the compiler walked past names one of the
    /// library's own interfaces: the type arguments it was written with where it is one of them,
    /// and the arguments of the interface behind it where it is a type that implements one - a
    /// step written as an envelope names the value on the envelope, and the interface behind it
    /// carries it on. Where the node names no type, there is no chain and no value to answer
    /// with - see Null At The Boundary.
    /// </summary>
    private static IEnumerable<ITypeSymbol?> CarriedValues(SyntaxNodeAnalysisContext context)
    {
        ITypeSymbol? named = context.SemanticModel.GetTypeInfo(context.Node, context.CancellationToken).Type;
        if (named is null)
            return [];
        if (ValueCarryingPrimitives.Holds(context.Compilation, named))
            return WrittenArguments(context);
        return named.AllInterfaces
            .Where(implemented => ValueCarryingPrimitives.Holds(context.Compilation, implemented))
            .SelectMany(implemented => implemented.TypeArguments);
    }

    /// <summary>The type arguments the name was written with, as the compiler reads each of them.</summary>
    private static IEnumerable<ITypeSymbol?> WrittenArguments(SyntaxNodeAnalysisContext context) =>
        // A generic name's child nodes are the list of type arguments it carries, and that
        // list's own children are the arguments themselves.
        context.Node
            .ChildNodes()
            .SelectMany(list => list.ChildNodes())
            .Select(argument => context.SemanticModel.GetTypeInfo(argument, context.CancellationToken).Type);
}
