using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tool;

/// <summary>An answer for every syntax node.</summary>
public interface IAnswer<out T>
{
    /// <summary>Answer for this node.</summary>
    T Of(SyntaxNode node);
}
