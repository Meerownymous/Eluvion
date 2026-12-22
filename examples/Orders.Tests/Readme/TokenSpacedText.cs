using Tonga.Enumerable;
using Tonga.Text;

namespace Orders.Tests.Readme;

/// <summary>The tokens of the code, one space apart and one space at each end.</summary>
public sealed class TokenSpacedText(string code) : TextEnvelope(
    new Joined(
        " ",
        new Joined<string>(
            "",
            new CapturedTexts(@"(\w+|[^\w\s])", [code]),
            ""
        )
    )
);
