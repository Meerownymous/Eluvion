using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV4, reported for every branch that builds a chain inside itself: an <c>if</c>, a
/// <c>switch</c> or a conditional expression holding a call that yields one of the library's
/// own interfaces.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedBranchedChain() : FlaggedSyntax(
    Elv4,
    Flagged,
    SyntaxKind.IfStatement,
    SyntaxKind.SwitchStatement,
    SyntaxKind.SwitchExpression,
    SyntaxKind.ConditionalExpression
)
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv4 =
        new DiagnosticDescriptor(
            id: "ELV4",
            title: "No control flow deciding a chain's shape",
            messageFormat:
                "Build the chain once and have a step decide at yield time - "
                + "CraftBranch, EffectBranch and TriggerBranch take the condition and both steps, and Matching narrows a flow on a fact",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A chain built inside a branch has its shape decided by the language around it, "
                + "so what the chain says is spread over the paths through a method instead of "
                + "standing in one reading.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#composing-a-use-case"
        );

    /// <summary>
    /// The library's own interfaces a chain is assembled out of. A call that yields one of them,
    /// or a type that implements one, hands back a chain whichever type answered it: every
    /// chaining method of the interfaces, every Settled, and every smart that wraps them.
    /// </summary>
    private static readonly Primitives Chains = new Primitives(
        "Eluvion.ISeed`1",
        "Eluvion.ICraft`2",
        "Eluvion.IEffect`1",
        "Eluvion.IFlow`1",
        "Eluvion.ITrigger",
        "Eluvion.IReversible`2",
        "Eluvion.IReversibleSeed`2"
    );

    /// <summary>Whether the branch the compiler walked past holds a call that builds a chain.</summary>
    private static bool Flagged(SyntaxNodeAnalysisContext context) =>
        context.Node
            .DescendantNodes()
            .Where(node => node.IsKind(SyntaxKind.InvocationExpression))
            .Any(call => BuildingAChain(context, call));

    /// <summary>
    /// Whether the call hands back a chain. The type of the call is what it yields, so a
    /// chaining method answers with one and so does a smart; a step picked out of a variable,
    /// a field or a constructor is no call and travels past, which is the gap this rule keeps
    /// on purpose.
    /// </summary>
    private static bool BuildingAChain(SyntaxNodeAnalysisContext context, SyntaxNode call)
    {
        // A step picked out of a variable, a field or a constructor is no call and passes: ELV4 in the design guide.
        ITypeSymbol? yielded = context.SemanticModel.GetTypeInfo(call, context.CancellationToken).Type;
        // A call the model cannot name a type for yields no chain - see Null At The Boundary.
        if (yielded is null)
            return false;
        return Chains.Holds(context.Compilation, yielded)
            || yielded.AllInterfaces.Any(implemented => Chains.Holds(context.Compilation, implemented));
    }
}
