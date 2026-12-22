using Tonga;
using Tonga.Enumerable;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The given text with each line moved left by the least indentation of a margin, no further than its own.</summary>
public sealed class Unindented(IText text, IText margin) : TextEnvelope(() =>
    new Joined(
        "\n",
        WithoutMargin(
            new Lines(text),
            Margin(margin)
        )
    ).Str()
)
{
    /// <summary>The given text moved to the left edge as a whole.</summary>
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

    // the least indentation of the lines that hold words; none where no line does
    private static int Margin(IText text) =>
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
