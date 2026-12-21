using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tool;

/// <summary>A visitor that answers for every node, a node of a kind it knows in its own way and any other in its general way.</summary>
public abstract class NodeAnswer<T> : CSharpSyntaxVisitor<T>, IAnswer<T> where T : notnull
{
    public T Of(SyntaxNode node) =>
        Answered(
            Visit(node),
            node
        );

    public abstract override T DefaultVisit(SyntaxNode node);

    // the answer of the visit, or the general answer for the node where the visit gave none
    private T Answered(T? answer, SyntaxNode node) =>
        // Roslyn's visit answers with nothing, which it does only where it is handed no node.
#pragma warning disable STRICT1016
        answer == null
#pragma warning restore STRICT1016
            ? DefaultVisit(node)
            : answer;
}
