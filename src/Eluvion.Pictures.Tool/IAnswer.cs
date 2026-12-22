using Microsoft.CodeAnalysis;

namespace Eluvion.Pictures.Tool;

/// <summary>An answer for every syntax node.</summary>
public interface IAnswer<out T>
{
    /// <summary>The answer for the given node.</summary>
    T Of(SyntaxNode node);
}
