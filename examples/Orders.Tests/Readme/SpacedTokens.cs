using Tonga.Text;

namespace Orders.Tests.Readme;

/// <summary>Tokens of the code, with one space between them and one at each end.</summary>
public sealed class SpacedTokens(string code) : TextEnvelope(
    new Formatted(
        " {0} ",
        new Joined(
            " ",
            new CapturedTexts(@"(\w+|[^\w\s])", [code])
        )
    )
);
