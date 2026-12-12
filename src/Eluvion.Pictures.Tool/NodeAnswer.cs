using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tool;

/// <summary>
/// A visitor that answers for every node it is handed: a node of a kind it knows answers its own way, and any other
/// node with the answer the visitor gives otherwise.
/// </summary>
public abstract class NodeAnswer<T> : CSharpSyntaxVisitor<T> where T : notnull
{
    /// <summary>The answer for the given node.</summary>
    /// <remarks>Roslyn's visit is typed to answer with nothing, which it does only where it is handed no node.</remarks>
    public T Of(SyntaxNode node) => Visit(node) is { } answer ? answer : DefaultVisit(node);

    public abstract override T DefaultVisit(SyntaxNode node);
}
