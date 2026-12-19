using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV14, reported for every run a smart starts while the chain is being written: a call that
/// yields, acts, fires or asks what the smart is handed, and every <c>await</c>.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedRunInASmart() : FlaggedSyntax(
    Elv14,
    Flagged,
    SyntaxKind.InvocationExpression,
    SyntaxKind.AwaitExpression
)
{
    // A field, not an argument built in place: release tracking reads the descriptors
    // off the analyzer's fields, and RS2002 asks for every tracked rule to turn up there.
    private static readonly DiagnosticDescriptor Elv14 =
        new DiagnosticDescriptor(
            id: "ELV14",
            title: "Smarts only wrap",
            messageFormat:
                "Hand the step on and let the chain run it at yield time - "
                + "a smart builds the objects a call needs and runs none of them",
            category: "Eluvion",
            defaultSeverity: DiagnosticSeverity.Warning,
            isEnabledByDefault: true,
            description:
                "A smart that reads a value, fires an effect or walks a sequence does it while the "
                + "chain is still being written, not when it is yielded, so the chain no longer "
                + "says when its work happens.",
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/DESIGN_GUIDE.md#smarts"
        );

    /// <summary>
    /// The library's own interfaces a smart extends or hands back. An extension method on one of
    /// them, or one that answers with one, is a smart.
    /// </summary>
    private static readonly Primitives Chains = new Primitives(
        "Eluvion.ISeed`1",
        "Eluvion.ICraft`2",
        "Eluvion.IEffect`1",
        "Eluvion.IFlow`1",
        "Eluvion.ITrigger",
        "Eluvion.IFact`1",
        "Eluvion.IReversible`2",
        "Eluvion.IReversibleSeed`2",
        "Eluvion.ISection`2"
    );

    /// <summary>
    /// The methods that run what they are called on, each with the interfaces it runs. The
    /// library's own, and the scalar of Tonga, which Eluvion is built on and which the guide's
    /// example reads too early.
    /// </summary>
    private static readonly (string Method, Primitives On)[] Runs =
    [
        ("Yield", new Primitives("Eluvion.ISeed`1", "Eluvion.ICraft`2", "Eluvion.IFlow`1", "Eluvion.ISection`2")),
        ("Act", new Primitives("Eluvion.IEffect`1")),
        ("Fire", new Primitives("Eluvion.ITrigger")),
        ("Holds", new Primitives("Eluvion.IFact`1")),
        ("Value", new Primitives("Tonga.IScalar`1"))
    ];

    /// <summary>
    /// Whether the node the compiler walked past runs something inside a smart. An <c>await</c>
    /// is reported where what it awaits is no run of its own, so a run awaited is reported once.
    /// </summary>
    private static bool Flagged(SyntaxNodeAnalysisContext context)
    {
        if (!InASmart(context))
            return false;
        if (context.Node.IsKind(SyntaxKind.AwaitExpression))
            return !Running(context, Unwrapped(context.Node.ChildNodes().First()));
        return Running(context, context.Node);
    }

    /// <summary>
    /// Whether the node stands in the body of a smart itself. A lambda, an anonymous method and a
    /// local function inside one run when the chain does, not while it is written, so a node
    /// inside them is none of the smart's own doing.
    /// </summary>
    private static bool InASmart(SyntaxNodeAnalysisContext context)
    {
        foreach (SyntaxNode around in context.Node.Ancestors())
        {
            if (around.IsKind(SyntaxKind.SimpleLambdaExpression)
                || around.IsKind(SyntaxKind.ParenthesizedLambdaExpression)
                || around.IsKind(SyntaxKind.AnonymousMethodExpression)
                || around.IsKind(SyntaxKind.LocalFunctionStatement))
                return false;
            if (around.IsKind(SyntaxKind.MethodDeclaration))
                return Smart(context, around);
        }
        return false;
    }

    /// <summary>Whether the declared method is an extension of a chain, or one that answers with a chain.</summary>
    private static bool Smart(SyntaxNodeAnalysisContext context, SyntaxNode declaration)
    {
        // A method the model cannot name is no smart - see Null At The Boundary.
        if (context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken) is not IMethodSymbol method)
            return false;
        return method.IsExtensionMethod
            && (
                Chain(context, method.Parameters[0].Type)
                || Chain(context, method.ReturnType)
            );
    }

    private static bool Chain(SyntaxNodeAnalysisContext context, ITypeSymbol type) =>
        Chains.Holds(context.Compilation, type)
        || type.AllInterfaces.Any(implemented => Chains.Holds(context.Compilation, implemented));

    /// <summary>
    /// Whether the call runs what it is called on: one of the running methods, on a value of an
    /// interface it runs or of a type implementing one, as an extension of that name does too.
    /// </summary>
    private static bool Running(SyntaxNodeAnalysisContext context, SyntaxNode call)
    {
        if (!call.IsKind(SyntaxKind.InvocationExpression))
            return false;
        SyntaxNode invoked = call.ChildNodes()
            .First();
        if (!invoked.IsKind(SyntaxKind.SimpleMemberAccessExpression))
            return false;
        ISymbol? called = context.SemanticModel.GetSymbolInfo(call, context.CancellationToken).Symbol;
        ITypeSymbol? receiver = context.SemanticModel.GetTypeInfo(invoked.ChildNodes().First(), context.CancellationToken).Type;
        // A call or a receiver the model cannot name runs nothing it can tell - see Null At The Boundary.
        if (called is null || receiver is null)
            return false;
        return Runs.Any(run =>
            run.Method == called.Name
            && (
                run.On.Holds(context.Compilation, receiver)
                || receiver.AllInterfaces.Any(implemented => run.On.Holds(context.Compilation, implemented))
            )
        );
    }

    /// <summary>The expression inside any parentheses around it.</summary>
    private static SyntaxNode Unwrapped(SyntaxNode expression) =>
        expression.IsKind(SyntaxKind.ParenthesizedExpression)
            ? Unwrapped(expression.ChildNodes().First())
            : expression;
}
