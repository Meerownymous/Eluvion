using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Eluvion.Rules;

/// <summary>
/// ELV14, reported for every run a smart starts while the chain is written: a call that yields, acts,
/// fires or asks, and every <c>await</c>.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class FlaggedSmartRun() : FlaggedSyntax(
    RunsInSmart,
    SyntaxKind.InvocationExpression,
    SyntaxKind.AwaitExpression
)
{
    // A field of the analyzer: release tracking reads the descriptors off the analyzer's fields,
    // and RS2002 asks for every tracked rule to turn up there.
    private readonly DiagnosticDescriptor elv14 =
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

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(elv14);

    /// <summary>The library's own interfaces that a smart extends or answers with.</summary>
    private static IPrimitives AllPrimitives =>
        new MetadataNamedPrimitives(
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
    /// The methods that run what they are called on, each with the interfaces it runs: the library's
    /// own, and the scalar of Tonga.
    /// </summary>
    private static (string Method, IPrimitives On)[] RunningMethods =>
    [
        ("Yield", new MetadataNamedPrimitives("Eluvion.ISeed`1", "Eluvion.ICraft`2", "Eluvion.IFlow`1", "Eluvion.ISection`2")),
        ("Act", new MetadataNamedPrimitives("Eluvion.IEffect`1")),
        ("Fire", new MetadataNamedPrimitives("Eluvion.ITrigger")),
        ("Holds", new MetadataNamedPrimitives("Eluvion.IFact`1")),
        ("Value", new MetadataNamedPrimitives("Tonga.IScalar`1"))
    ];

    /// <summary>Whether the node the compiler walked past runs something inside a smart.</summary>
    private static bool RunsInSmart(SyntaxNodeAnalysisContext context) =>
        // An await is reported where what it awaits is no run of its own, so a run awaited is
        // reported once.
        InASmart(context)
        && (
            context.Node.IsKind(SyntaxKind.AwaitExpression)
                ? !Runs(
                    context,
                    Unwrapped(
                        context.Node
                            .ChildNodes()
                            .First()
                    )
                )
                : Runs(context, context.Node)
        );

    /// <summary>Whether the node stands in the body of a smart itself.</summary>
    private static bool InASmart(SyntaxNodeAnalysisContext context) =>
        // A lambda, an anonymous method and a local function inside a smart run when the chain
        // does, so a node inside them is none of the smart's own doing.
        context.Node
            .Ancestors()
            .TakeWhile(around => !RunsWithChain(around))
            .OfType<MethodDeclarationSyntax>()
            .Any(declaration => IsSmart(context, declaration));

    /// <summary>Whether the node is a lambda, an anonymous method or a local function.</summary>
    private static bool RunsWithChain(SyntaxNode around) =>
        around.IsKind(SyntaxKind.SimpleLambdaExpression)
        || around.IsKind(SyntaxKind.ParenthesizedLambdaExpression)
        || around.IsKind(SyntaxKind.AnonymousMethodExpression)
        || around.IsKind(SyntaxKind.LocalFunctionStatement);

    /// <summary>Whether the declared method is an extension of a chain, or one that answers with a chain.</summary>
    private static bool IsSmart(SyntaxNodeAnalysisContext context, MethodDeclarationSyntax declaration) =>
        // A method the model cannot name is no smart.
        Bound(
            context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken)
        ).Any(method =>
            method.IsExtensionMethod
            && (
                IsPrimitive(context, method.Parameters[0].Type)
                || IsPrimitive(context, method.ReturnType)
            )
        );

    private static bool IsPrimitive(SyntaxNodeAnalysisContext context, ITypeSymbol symbol) =>
        AllPrimitives.Holds(context.Compilation, symbol)
        || symbol.AllInterfaces.Any(implemented => AllPrimitives.Holds(context.Compilation, implemented));

    /// <summary>
    /// Whether the call is one of the running methods, on a value of an interface it runs or of a
    /// class implementing one.
    /// </summary>
    private static bool Runs(SyntaxNodeAnalysisContext context, SyntaxNode call) =>
        // An extension of that name runs too, and a call or a receiver the model cannot name runs
        // nothing it can tell.
        call.IsKind(SyntaxKind.InvocationExpression)
        && call.ChildNodes()
            .Where(invoked => invoked.IsKind(SyntaxKind.SimpleMemberAccessExpression))
            .SelectMany(invoked =>
                Bound(
                    context.SemanticModel
                        .GetTypeInfo(
                            invoked.ChildNodes()
                                .First(),
                            context.CancellationToken
                        ).Type
                )
            ).Any(receiver => RunsOn(context, call, receiver));

    /// <summary>Whether the call is one of the running methods of what it is called on.</summary>
    private static bool RunsOn(SyntaxNodeAnalysisContext context, SyntaxNode call, ITypeSymbol receiver) =>
        Bound(
            context.SemanticModel
                .GetSymbolInfo(call, context.CancellationToken)
                .Symbol
        ).Any(called =>
            RunningMethods.Any(run =>
                run.Method == called.Name
                && (
                    run.On.Holds(context.Compilation, receiver)
                    || receiver.AllInterfaces.Any(implemented => run.On.Holds(context.Compilation, implemented))
                )
            )
        );

    /// <summary>The expression inside any parentheses around it.</summary>
    private static SyntaxNode Unwrapped(SyntaxNode expression) =>
        expression.IsKind(SyntaxKind.ParenthesizedExpression)
            ? Unwrapped(
                expression.ChildNodes()
                    .First()
            )
            : expression;

    /// <summary>The symbol the compiler bound, none where it bound nothing.</summary>
    private static IEnumerable<TSymbol> Bound<TSymbol>(TSymbol? symbol) where TSymbol : class, ISymbol =>
        // Roslyn's SemanticModel answers null for a declaration, a call or a receiver it cannot
        // name, and then nothing runs that the rule can tell - see Null At The Boundary.
#pragma warning disable STRICT1016
        symbol is null ? [] : [symbol];
#pragma warning restore STRICT1016
}
