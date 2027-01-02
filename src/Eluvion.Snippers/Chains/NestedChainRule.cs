using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Snippers.Boilerplate;

namespace Eluvion.Snippers.Chains;

/// <summary>
/// Rule ELV30_NestedChain, which flags every branching in the arguments of another branching and every chain in the lambda
/// of a step.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NestedChainRule(string[] chains, string[] branchings, string[] switches, string[] cases, string[] steps) : RuleEnvelope(
    "ELV30_NestedChain",
    "No branching in a branching, no chain in a step",
    "Make the inner part a step of its own in Steps/ and pass that step - "
        + "a use case is one flat chain with one level of branching at most",
    DiagnosticSeverity.Error,
    new SyntaxInspection(
        compilation =>
            IsOutermost(
                IsNested(
                    new ResolvedSymbols(compilation, chains)
                        .ToImmutableHashSet(SymbolEqualityComparer.Default),
                    [.. branchings, .. switches, .. cases],
                    switches,
                    cases,
                    steps
                )
            ),
        SyntaxKind.InvocationExpression,
        SyntaxKind.ObjectCreationExpression,
        SyntaxKind.ImplicitObjectCreationExpression
    )
)
{
    /// <summary>ELV30_NestedChain for the library's own chains, branchings and steps.</summary>
    public NestedChainRule() : this(
        [
            "Eluvion.ISeed`1",
            "Eluvion.IFlow`1",
            "Eluvion.ISection`2",
            "Eluvion.IReversibleSeed`2",
            "Eluvion.IReversibleSection`3"
        ],
        [
            "Branch", "BranchAsCraft", "BranchAsEffect", "BranchAsTrigger", "Cases", "AtLeast", "Spread", "Matching",
            "CraftOrElse", "CraftOrFallback", "Answered"
        ],
        ["Switch", "CraftSwitch", "SeedSwitch", "VerifiedAgainst"],
        ["ConditionalCraft", "ConditionalSeed"],
        ["Craft", "CraftOrElse", "CraftOrFallback", "CraftOrRetry", "Effect", "Trigger", "AsCraft", "AsEffect", "AsTrigger"]
    )
    { }

    private static Func<SyntaxNodeAnalysisContext, bool> IsOutermost(Func<SyntaxNodeAnalysisContext, SyntaxNode, bool> nested) =>
        context =>
            nested(context, context.Node)
            && !context.Node
                .Ancestors()
                .Any(around => nested(context, around));

    private static Func<SyntaxNodeAnalysisContext, SyntaxNode, bool> IsNested(
        ImmutableHashSet<ISymbol> chains, string[] branchings, string[] switches, string[] cases, string[] steps
    ) =>
        (context, node) =>
            IsNestedBranching(context, node, branchings, switches, cases)
            || IsChainInStep(context, node, chains, steps);

    private static bool IsNestedBranching(SyntaxNodeAnalysisContext context, SyntaxNode node, string[] branchings, string[] switches, string[] cases) =>
        IsOneOf(context, node, branchings)
        && node.Ancestors()
            .OfType<ArgumentListSyntax>()
            .SelectMany(arguments =>
                arguments.Ancestors()
                    .Take(1)
            ).Where(around => IsOneOf(context, around, branchings))
            .Take(1)
            .Any(around =>
                !IsBranchedByLanguage(node, around)
                && !(IsOneOf(context, node, cases) && IsOneOf(context, around, switches))
            );

    private static bool IsChainInStep(SyntaxNodeAnalysisContext context, SyntaxNode node, ImmutableHashSet<ISymbol> chains, string[] steps) =>
        ContinuesChain(context, node, chains)
        && node.Ancestors()
            .OfType<AnonymousFunctionExpressionSyntax>()
            .Any(lambda =>
                lambda.Parent is ArgumentSyntax { Parent: ArgumentListSyntax { Parent: { } step } }
                && IsOneOf(context, step, steps)
                && !IsBranchedByLanguage(node, lambda)
            );

    private static bool ContinuesChain(SyntaxNodeAnalysisContext context, SyntaxNode node, ImmutableHashSet<ISymbol> chains) =>
        node is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax continued }
        && new YieldsChain(node, context, chains)
            .Holds()
        && new YieldsChain(continued.Expression, context, chains)
            .Holds();

    private static bool IsBranchedByLanguage(SyntaxNode node, SyntaxNode outer) =>
        node.IsKind(SyntaxKind.InvocationExpression)
        && node.Ancestors()
            .TakeWhile(around => around != outer)
            .Any(around =>
                around.IsKind(SyntaxKind.IfStatement)
                || around.IsKind(SyntaxKind.SwitchStatement)
                || around.IsKind(SyntaxKind.SwitchExpression)
                || around.IsKind(SyntaxKind.ConditionalExpression)
            );

    private static bool IsOneOf(SyntaxNodeAnalysisContext context, SyntaxNode node, string[] names) =>
        node is InvocationExpressionSyntax or BaseObjectCreationExpressionSyntax
        && new[]
        {
            context.SemanticModel
                .GetSymbolInfo(node, context.CancellationToken)
                .Symbol
        }.OfType<IMethodSymbol>()
            .Any(called =>
                called.ContainingAssembly.Name == nameof(Eluvion)
                && names.Contains(
                    called.MethodKind == MethodKind.Constructor
                        ? called.ContainingType.Name
                        : called.Name
                )
            );
}
