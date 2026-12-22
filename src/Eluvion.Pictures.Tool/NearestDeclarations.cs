using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Declarations in the order of their nearness to the given namespace, one in a namespace around it ahead of one beside it.</summary>
public sealed class NearestDeclarations<T>(IEnumerable<T> declarations, string home) : EnumerableEnvelope<T>(
    declarations.OrderByDescending(declared =>
        Shared(
            Parts(declared),
            home
        )
    ).ThenBy(declared => Parts(declared).Length)
) where T : SyntaxNode
{
    // how many leading parts of the two namespaces are the same
    private static int Shared(string[] parts, string home) =>
        parts.Zip(
            home.Split('.')
        ).TakeWhile(pair => pair.First == pair.Second)
            .Count();

    private static string[] Parts(SyntaxNode declared) =>
        new NamespaceText(declared)
            .Str()
            .Split('.');
}
