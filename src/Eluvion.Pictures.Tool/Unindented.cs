using Tonga;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>Text with each line moved left by the smallest indentation in the margin, but never further than its own indentation.</summary>
public sealed class Unindented(IText text, IText margin) : TextEnvelope(() =>
    new Joined(
        "\n",
        WithoutMargin(
            new Lines(text),
            LeastIndentation(margin)
        )
    ).Str()
)
{
    /// <summary>Text moved to the left edge as a whole.</summary>
    public Unindented(IText text) : this(text, text)
    { }

    private static IEnumerable<string> WithoutMargin(IEnumerable<string> lines, int indent) =>
        lines.AsMapped(line =>
            line[
                Math.Min(
                    indent,
                    Indentation(line)
                )..
            ]
        );

    private static int LeastIndentation(IText text) =>
        new Lines(text)
            .AsFiltered(line =>
                new IsBlank(line)
                    .IsFalse()
            ).AsMapped(Indentation)
            .DefaultIfEmpty(0)
            .Min();

    private static int Indentation(string line) =>
        line.Length
        - new TrimmedLeft(line)
            .Str()
            .Length;
}
