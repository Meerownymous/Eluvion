using Microsoft.CodeAnalysis;
using Tonga.Enumerable;

namespace Eluvion.Pictures.Tool;

/// <summary>Every node of one kind in the given sources, in their order.</summary>
public sealed class SourceNodes<TNode>(IEnumerable<SyntaxTree> trees) : EnumerableEnvelope<TNode>(
    trees.SelectMany(tree =>
        tree.GetRoot()
            .DescendantNodes()
            .OfType<TNode>()
    )
) where TNode : SyntaxNode;
