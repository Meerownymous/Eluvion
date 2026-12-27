using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tool;

/// <summary>A visitor that answers for every node, a node of a kind it knows in its own way and any other in its general way.</summary>
public abstract class NodeAnswer<T> : CSharpSyntaxVisitor<T>, IAnswer<T> where T : notnull
{
    public T Of(SyntaxNode node) =>
        // Roslyn's visit answers with nothing, which it does only where it is handed no node.
        new NullFallback<T>(
            () => Visit(node),
            () => DefaultVisit(node)
        ).Value();

    public abstract override T DefaultVisit(SyntaxNode node);
}
