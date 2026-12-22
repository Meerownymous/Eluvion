using Tonga;
using Tonga.Text;

namespace Eluvion.Pictures.Tool;

/// <summary>The given text with each line moved left by the least indentation of a margin, no further than its own.</summary>
public sealed class OutdentedText(IText text, IText margin) : TextEnvelope(() =>
    new Joined(
        "\n",
        Outdented(
            new Split(text, LINE_END, false),
            Margin(margin)
        )
    ).Str()
)
{
    private const string LINE_END = "\r?\n";

    /// <summary>The given text moved to the left edge as a whole.</summary>
    public OutdentedText(IText text) : this(text, text)
    { }

    private static IEnumerable<string> Outdented(IEnumerable<string> lines, int indent) =>
        lines.Select(line =>
            line[
                Math.Min(
                    indent,
                    Indentation(line)
                )..
            ]
        );

    // the least indentation of the lines that hold words
    private static int Margin(IText text) =>
        new Split(text, LINE_END)
            .Min(Indentation);

    private static int Indentation(string line) =>
        line.Length - line.TrimStart().Length;
}
