using Eluvion.Misc;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Eluvion.Pictures.Tool;

/// <summary>The answer a visitor gives for a node.</summary>
public sealed class VisitedAnswer<T>(CSharpSyntaxVisitor<T> visitor) : IAnswer<T> where T : notnull
{
    // Roslyn's visit answers with nothing only where it is handed no node.
    public T Of(SyntaxNode node) =>
        new NoNull<T>(() => visitor.Visit(node))
            .Value();
}
