using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The code of a node from the given token on, each line moved left by the indentation of the line it begins on.</summary>
public sealed class LaidText(SyntaxNode node, Func<SyntaxToken> from) : IText
{
    /// <summary>The code of the given node as its source lays it out.</summary>
    public LaidText(SyntaxNode node) : this(node, () => node.GetFirstToken())
    { }

    /// <summary>The code of the given node from a token on, as its source lays it out.</summary>
    public LaidText(SyntaxNode node, SyntaxToken from) : this(node, () => from)
    { }

    public string Text()
    {
        var text = node.SyntaxTree.GetText();
        var line = text.Lines
            .GetLineFromPosition(from().SpanStart)
            .ToString();
        var indent = line.Length - line.TrimStart().Length;
        return string.Join(
            "\n",
            text.ToString(
                TextSpan.FromBounds(from().SpanStart, node.Span.End)
            ).Replace("\r\n", "\n")
                .Split('\n')
                .Select((each, at) => at == 0 ? each : each[Math.Min(indent, each.Length - each.TrimStart().Length)..])
        );
    }
}
