using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Eluvion.Rules;

/// <summary>The lines of a source text, answering where a token stands on its line and how deep that line is indented.</summary>
public sealed class SourceLines(SourceText text)
{
    /// <summary>Whether nothing but whitespace stands before the token on its line.</summary>
    public bool Begun(SyntaxToken token) =>
        string.IsNullOrWhiteSpace(
            text.ToString(
                TextSpan.FromBounds(
                    Line(token).Start,
                    token.SpanStart
                )
            )
        );

    /// <summary>Whether nothing but the given signs and whitespace stands before the token on its line.</summary>
    public bool Begun(SyntaxToken token, string signs) =>
        text.ToString(
            TextSpan.FromBounds(
                Line(token).Start,
                token.SpanStart
            )
        )
            .TrimStart()
            .All(sign => signs.IndexOf(sign) >= 0);

    /// <summary>How many whitespace characters open the line of the token.</summary>
    public int Depth(SyntaxToken token) =>
        Line(token)
            .ToString()
            .TakeWhile(char.IsWhiteSpace)
            .Count();

    /// <summary>The number of the line of the token, counted from one.</summary>
    public int Number(SyntaxToken token) =>
        Line(token).LineNumber + 1;

    private TextLine Line(SyntaxToken token) =>
        text.Lines.GetLineFromPosition(token.SpanStart);
}
