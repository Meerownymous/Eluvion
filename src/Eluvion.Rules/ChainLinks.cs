using System.Collections;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Rules;

/// <summary>
/// Each "." of the fluent chain ending in the given node, from its start on, with the token the chain starts at and
/// whether it leads to a call behind the first; none where the node is a part of a longer chain or no chain at all.
/// </summary>
public sealed class ChainLinks(SyntaxNode end) : IEnumerable<(SyntaxToken Dot, SyntaxToken Start, bool IsLaterCall)>
{
    public IEnumerator<(SyntaxToken Dot, SyntaxToken Start, bool IsLaterCall)> GetEnumerator() =>
        Links()
            .GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() =>
        GetEnumerator();

    private IEnumerable<(SyntaxToken Dot, SyntaxToken Start, bool IsLaterCall)> Links() =>
        IsPart(end) || !IsStep(end)
            ? Enumerable.Empty<(SyntaxToken Dot, SyntaxToken Start, bool IsLaterCall)>()
            : Linked(
                Parts(end)
                    .Reverse()
                    .ToList()
            );

    /// <summary>The links of the parts, the first of which is the start of the chain.</summary>
    private static IEnumerable<(SyntaxToken Dot, SyntaxToken Start, bool IsLaterCall)> Linked(IReadOnlyList<SyntaxNode> parts)
    {
        var start = parts[0].GetFirstToken();
        var called = !IsName(parts[0]);
        foreach (var access in parts.Where(IsAccess))
        {
            yield return (
                access.ChildTokens()
                    .First(),
                start,
                called && IsCall(access)
            );
            called |= IsCall(access);
        }
    }

    /// <summary>The node and each one it is built on, down to the start of the chain.</summary>
    private static IEnumerable<SyntaxNode> Parts(SyntaxNode part)
    {
        for (; IsStep(part); part = Under(part))
            yield return part;
        yield return part;
    }

    /// <summary>Whether the start only names something, so that the first call joins it on its line.</summary>
    private static bool IsName(SyntaxNode start) =>
        new[]
        {
            SyntaxKind.IdentifierName,
            SyntaxKind.GenericName,
            SyntaxKind.ThisExpression,
            SyntaxKind.BaseExpression,
            SyntaxKind.PredefinedType,
            SyntaxKind.AliasQualifiedName
        }
            .Any(start.IsKind) &&
        !IsCalled(start);

    /// <summary>Whether the node is what a call calls, as a name written straight before its arguments is.</summary>
    private static bool IsCalled(SyntaxNode node) =>
        node.Parent != null &&
        node.Parent.IsKind(SyntaxKind.InvocationExpression) &&
        Under(node.Parent) == node;

    private static bool IsPart(SyntaxNode part) =>
        part.Parent != null && IsStep(part.Parent) && Under(part.Parent) == part;

    /// <summary>Whether the node is a call, a member access, an element access or a null-forgiving "!".</summary>
    public static bool IsStep(SyntaxNode part) =>
        part.IsKind(SyntaxKind.InvocationExpression) ||
        IsAccess(part) ||
        part.IsKind(SyntaxKind.ElementAccessExpression) ||
        part.IsKind(SyntaxKind.SuppressNullableWarningExpression);

    /// <summary>Whether the node reaches a member behind a ".".</summary>
    public static bool IsAccess(SyntaxNode part) =>
        part.IsKind(SyntaxKind.SimpleMemberAccessExpression) || part.IsKind(SyntaxKind.PointerMemberAccessExpression);

    /// <summary>What the step is built on: the first node it holds.</summary>
    public static SyntaxNode Under(SyntaxNode step) =>
        step.ChildNodes()
            .First();

    private static bool IsCall(SyntaxNode access) =>
        IsCalled(access);
}
