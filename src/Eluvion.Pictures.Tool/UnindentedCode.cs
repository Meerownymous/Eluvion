using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Code of a node from the given token on, with each line moved left by the indentation of the first line.</summary>
public sealed class UnindentedCode(SyntaxNode node, Func<SyntaxToken> from) : TextEnvelope(
    new Unindented(
        new AsText(() =>
            node.SyntaxTree.GetText()
                .ToString(
                    TextSpan.FromBounds(from().SpanStart, node.Span.End)
                )
        ),
        new AsText(() =>
            node.SyntaxTree.GetText()
                .Lines
                .GetLineFromPosition(from().SpanStart)
                .ToString()
        )
    )
)
{
    /// <summary>Code of the node, laid out as in its source.</summary>
    public UnindentedCode(SyntaxNode node) : this(node, () => node.GetFirstToken())
    { }

    /// <summary>Code of the node from a token on, laid out as in its source.</summary>
    public UnindentedCode(SyntaxNode node, SyntaxToken from) : this(node, () => from)
    { }
}
