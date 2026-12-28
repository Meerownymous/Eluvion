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
public sealed class FlaggedSmartRun(string[] primitives, (string Method, string[] On)[] runningMethods) : DiagnosticAnalyzer
{
    private readonly IInspection inspection = new SyntaxInspection(
        compilation =>
            RunsInSmart(
                new ResolvedSymbols(compilation, primitives)
                    .ToImmutableHashSet(SymbolEqualityComparer.Default),
                runningMethods.Select(run =>
                    (
                        run.Method,
                        new ResolvedSymbols(compilation, run.On)
                            .ToImmutableHashSet(SymbolEqualityComparer.Default)
                    )
                ).ToArray()
            ),
        SyntaxKind.InvocationExpression,
        SyntaxKind.AwaitExpression
    );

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
            helpLinkUri: "https://github.com/Meerownymous/Eluvion/blob/main/docs/design-rules.md#a-smart-only-wraps"
        );

    /// <summary>ELV14 over the library's own interfaces and the methods that run them and the scalar of Tonga.</summary>
    public FlaggedSmartRun() : this(
        // the interfaces a smart extends or answers with
        [
            "Eluvion.ISeed`1",
            "Eluvion.ICraft`2",
            "Eluvion.IEffect`1",
            "Eluvion.IFlow`1",
            "Eluvion.ITrigger",
            "Eluvion.IFact`1",
            "Eluvion.IReversible`2",
            "Eluvion.IReversibleSeed`2",
            "Eluvion.ISection`2",
            "Eluvion.IReversibleSection`3",
            "Eluvion.IUseCase`2"
        ],
        // the methods that run what they are called on, each with the interfaces it runs
        [
            ("Yield", ["Eluvion.ISeed`1", "Eluvion.ICraft`2", "Eluvion.IFlow`1", "Eluvion.ISection`2", "Eluvion.IUseCase`2"]),
            ("Outcome", ["Eluvion.IUseCase`2"]),
            ("Act", ["Eluvion.IEffect`1"]),
            ("Fire", ["Eluvion.ITrigger"]),
            ("Holds", ["Eluvion.IFact`1"]),
            ("Value", ["Tonga.IScalar`1"])
        ]
    )
    { }

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics =>
        ImmutableArray.Create(elv14);

    public override void Initialize(AnalysisContext analysis)
    {
        analysis.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        analysis.EnableConcurrentExecution();
        inspection.Begin(analysis, elv14);
    }

    private static Func<SyntaxNodeAnalysisContext, bool> RunsInSmart(ImmutableHashSet<ISymbol> primitives, (string Method, ImmutableHashSet<ISymbol> On)[] runningMethods) =>
        // An await is reported where what it awaits is no run of its own, so a run awaited is
        // reported once.
        context =>
            StandsInSmart(context, primitives)
            && (
                context.Node.IsKind(SyntaxKind.AwaitExpression)
                    ? !IsRunningCall(
                        context,
                        runningMethods,
                        WithoutParentheses(
                            context.Node
                                .ChildNodes()
                                .First()
                        )
                    )
                    : IsRunningCall(context, runningMethods, context.Node)
            );

    private static bool StandsInSmart(SyntaxNodeAnalysisContext context, ImmutableHashSet<ISymbol> primitives) =>
        // A lambda, an anonymous method and a local function inside a smart run when the chain
        // does, so a node inside them is none of the smart's own doing.
        context.Node
            .Ancestors()
            .TakeWhile(around => !IsInnerFunction(around))
            .OfType<MethodDeclarationSyntax>()
            .Any(declaration => IsSmart(context, primitives, declaration));

    private static bool IsInnerFunction(SyntaxNode around) =>
        around.IsKind(SyntaxKind.SimpleLambdaExpression)
        || around.IsKind(SyntaxKind.ParenthesizedLambdaExpression)
        || around.IsKind(SyntaxKind.AnonymousMethodExpression)
        || around.IsKind(SyntaxKind.LocalFunctionStatement);

    private static bool IsSmart(SyntaxNodeAnalysisContext context, ImmutableHashSet<ISymbol> primitives, MethodDeclarationSyntax declaration) =>
        // A method the model cannot name is no smart.
        new[]
        {
            context.SemanticModel.GetDeclaredSymbol(declaration, context.CancellationToken)
        }.OfType<IMethodSymbol>()
            .Any(method =>
                method.IsExtensionMethod
                && (
                    IsPrimitive(primitives, method.Parameters[0].Type)
                    || IsPrimitive(primitives, method.ReturnType)
                )
            );

    private static bool IsPrimitive(ImmutableHashSet<ISymbol> primitives, ITypeSymbol symbol) =>
        primitives.Contains(symbol.OriginalDefinition)
        || symbol.AllInterfaces.Any(implemented => primitives.Contains(implemented.OriginalDefinition));

    private static bool IsRunningCall(SyntaxNodeAnalysisContext context, (string Method, ImmutableHashSet<ISymbol> On)[] runningMethods, SyntaxNode call) =>
        // An extension of that name runs too, and a call or a receiver the model cannot name runs
        // nothing it can tell.
        call.IsKind(SyntaxKind.InvocationExpression)
        && call.ChildNodes()
            .Where(invoked => invoked.IsKind(SyntaxKind.SimpleMemberAccessExpression))
            .SelectMany(invoked =>
                new[]
                {
                    context.SemanticModel
                        .GetTypeInfo(
                            invoked.ChildNodes()
                                .First(),
                            context.CancellationToken
                        ).Type
                }.OfType<ITypeSymbol>()
            ).Any(receiver => IsRunningCallOn(context, runningMethods, call, receiver));

    private static bool IsRunningCallOn(SyntaxNodeAnalysisContext context, (string Method, ImmutableHashSet<ISymbol> On)[] runningMethods, SyntaxNode call, ITypeSymbol receiver) =>
        new[]
        {
            context.SemanticModel
                .GetSymbolInfo(call, context.CancellationToken)
                .Symbol
        }.OfType<ISymbol>()
            .Any(called =>
                runningMethods.Any(run =>
                    run.Method == called.Name
                    && (
                        run.On.Contains(receiver.OriginalDefinition)
                        || receiver.AllInterfaces.Any(implemented => run.On.Contains(implemented.OriginalDefinition))
                    )
                )
            );

    private static SyntaxNode WithoutParentheses(SyntaxNode expression) =>
        expression.IsKind(SyntaxKind.ParenthesizedExpression)
            ? WithoutParentheses(
                expression.ChildNodes()
                    .First()
            )
            : expression;
}
