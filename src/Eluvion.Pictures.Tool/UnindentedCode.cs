using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The code of a node from the given token on, each line moved left by the indentation of the line it begins on.</summary>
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
    /// <summary>The code of the given node as its source lays it out.</summary>
    public UnindentedCode(SyntaxNode node) : this(node, () => node.GetFirstToken())
    { }

    /// <summary>The code of the given node from a token on, as its source lays it out.</summary>
    public UnindentedCode(SyntaxNode node, SyntaxToken from) : this(node, () => from)
    { }
}
