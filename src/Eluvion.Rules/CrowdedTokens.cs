using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Rules;

/// <summary>Each token under the given node that begins a step and shares its line with what stands before it.</summary>
public sealed class CrowdedTokens(SyntaxNode root) : IEnumerable<SyntaxToken>
{
    public IEnumerator<SyntaxToken> GetEnumerator() =>
        root.DescendantNodesAndSelf(node => !IsOneLine(node))
            .SelectMany(Starts)
            .Where(token => !BeginsLine(token))
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() =>
        GetEnumerator();

    /// <summary>Whether the node is written as one piece, whatever it calls.</summary>
    private static bool IsOneLine(SyntaxNode node) =>
        IsInterpolation(node) || node.IsKind(SyntaxKind.AttributeList);

    /// <summary>The tokens the node wants at the beginning of a line.</summary>
    private static IEnumerable<SyntaxToken> Starts(SyntaxNode node) =>
        node.IsKind(SyntaxKind.ArgumentList) || node.IsKind(SyntaxKind.CollectionExpression)
            ? Items(
                node.ChildNodes()
                    .ToList()
            )
            : IsLambda(node) || node.IsKind(SyntaxKind.ArrowExpressionClause)
                ? Body(
                    node.ChildNodes()
                        .Last()
                )
                : node.IsKind(SyntaxKind.ForEachStatement) || node.IsKind(SyntaxKind.ForEachVariableStatement)
                    ? Body(
                        node.ChildNodes()
                            .Reverse()
                            .ElementAt(1)
                    )
                    : LaterCalls(node);

    /// <summary>Every item of a list that holds a step, apart from a lambda that is alone in it.</summary>
    private static IEnumerable<SyntaxToken> Items(IReadOnlyList<SyntaxNode> items) =>
        items.Any(item => Depth(item) > 0) && !IsLoneLambda(items)
            ? items.Select(item => item.GetFirstToken())
            : Enumerable.Empty<SyntaxToken>();

    private static bool IsLoneLambda(IReadOnlyList<SyntaxNode> items) =>
        items.Count == 1 &&
        items[0].IsKind(SyntaxKind.Argument) &&
        IsLambda(
            items[0].ChildNodes()
                .Last()
        );

    /// <summary>The start of a body that holds more than one step, behind its await where it has one.</summary>
    private static IEnumerable<SyntaxToken> Body(SyntaxNode body) =>
        !body.IsKind(SyntaxKind.Block) && (Depth(body) > 1 || Steps(body) > 1)
            ? new[] { Awaited(body) }
            : Enumerable.Empty<SyntaxToken>();

    private static SyntaxToken Awaited(SyntaxNode body) =>
        body.IsKind(SyntaxKind.AwaitExpression) && BeginsLine(
            Operand(body)
                .GetFirstToken()
        )
                ? Operand(body)
                    .GetFirstToken()
                : body.GetFirstToken();

    /// <summary>The "." of every call behind the first step of the chain.</summary>
    private static IEnumerable<SyntaxToken> LaterCalls(SyntaxNode end) =>
        new ChainLinks(end)
            .Where(link => link.IsLaterCall && !IsPlain(link.Start))
            .Select(link => link.Dot);

    /// <summary>Whether the chain starts at something written down, which is no step of its own.</summary>
    private static bool IsPlain(SyntaxToken start) =>
        start.Parent != null &&
        (
            IsLiteral(start.Parent) ||
            start.Parent.IsKind(SyntaxKind.TypeOfExpression) ||
            start.Parent.IsKind(SyntaxKind.DefaultExpression) ||
            IsInterpolation(start.Parent) ||
            start.Parent.IsKind(SyntaxKind.ParenthesizedExpression) &&
            Depth(start.Parent) == 0 &&
            Steps(
                Operand(start.Parent)
            ) == 0
        );

    /// <summary>How many calls and constructions the chain ending here takes, one after the other.</summary>
    private static int Steps(SyntaxNode end) =>
        end.IsKind(SyntaxKind.AwaitExpression) ||
        end.IsKind(SyntaxKind.ParenthesizedExpression) ||
        IsPostfix(end) ||
        end.IsKind(SyntaxKind.ElementAccessExpression) ||
        ChainLinks.IsAccess(end)
            ? Steps(
                Operand(end)
            )
            : IsNameOf(end)
                ? 0
                : end.IsKind(SyntaxKind.InvocationExpression)
                    ? ChainLinks.IsAccess(
                        Operand(end)
                    )
                        ? Steps(
                            Operand(
                                Operand(end)
                            )
                        ) + 1
                        : 1
                    : end.IsKind(SyntaxKind.ObjectCreationExpression) ||
                      end.IsKind(SyntaxKind.ImplicitObjectCreationExpression)
                        ? 1
                        : 0;

    /// <summary>
    /// How deep steps with arguments stand inside each other: a lambda takes one level off its body, and a target-typed
    /// construction is a value.
    /// </summary>
    private static int Depth(SyntaxNode node) =>
        IsInterpolation(node) || IsNameOf(node)
            ? 0
            : IsLambda(node)
                ? Math.Max(
                    0,
                    Within(node) - 1
                )
                : node.IsKind(SyntaxKind.ObjectCreationExpression)
                    ? node.ChildNodes()
                        .Select(part => part.IsKind(SyntaxKind.ArgumentList) ? Held(part) : Within(part))
                        .Max()
                    : node.IsKind(SyntaxKind.InvocationExpression)
                        ? Math.Max(
                            Math.Max(
                                Held(
                                    node.ChildNodes()
                                        .Last()
                                ),
                                Depth(
                                    Operand(node)
                                )
                            ),
                            Steps(node) > 1 ? 1 : 0
                        )
                        : Within(node);

    /// <summary>The depth of a step with these arguments: none where it takes none.</summary>
    private static int Held(SyntaxNode arguments) =>
        arguments.ChildNodes()
            .Any()
                ? 1 +
                  arguments.ChildNodes()
                      .Max(Depth)
                : 0;

    private static int Within(SyntaxNode node) =>
        node.ChildNodes()
            .Select(Depth)
            .DefaultIfEmpty(0)
            .Max();

    /// <summary>What the node is made of first: the operand of an await or a postfix, the expression of a call or an access.</summary>
    private static SyntaxNode Operand(SyntaxNode node) =>
        node.ChildNodes()
            .First();

    private static bool IsNameOf(SyntaxNode node) =>
        node.IsKind(SyntaxKind.InvocationExpression) && IsNamed(
            Operand(node),
            "nameof"
        );

    private static bool IsNamed(SyntaxNode node, string name) =>
        node.IsKind(SyntaxKind.IdentifierName) && node.ToString() == name;

    private static bool IsLambda(SyntaxNode node) =>
        node.IsKind(SyntaxKind.SimpleLambdaExpression) || node.IsKind(SyntaxKind.ParenthesizedLambdaExpression);

    private static bool IsInterpolation(SyntaxNode node) =>
        node.IsKind(SyntaxKind.InterpolatedStringExpression);

    private static bool IsPostfix(SyntaxNode node) =>
        node.IsKind(SyntaxKind.PostIncrementExpression) ||
        node.IsKind(SyntaxKind.PostDecrementExpression) ||
        node.IsKind(SyntaxKind.SuppressNullableWarningExpression);

    private static bool IsLiteral(SyntaxNode node) =>
        new[]
        {
            SyntaxKind.NumericLiteralExpression,
            SyntaxKind.StringLiteralExpression,
            SyntaxKind.Utf8StringLiteralExpression,
            SyntaxKind.CharacterLiteralExpression,
            SyntaxKind.TrueLiteralExpression,
            SyntaxKind.FalseLiteralExpression,
            SyntaxKind.NullLiteralExpression,
            SyntaxKind.DefaultLiteralExpression,
            SyntaxKind.ArgListExpression
        }
            .Any(node.IsKind);

    private static bool BeginsLine(SyntaxToken token) =>
        token.SyntaxTree != null &&
        new SourceLines(token.SyntaxTree.GetText())
            .Begun(token);
}
