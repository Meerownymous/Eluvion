using Tonga.Text;

namespace Orders.Tests.Readme;

/// <summary>The text with every line trimmed at both ends.</summary>
public sealed class LineTrimmedText(string text) : TextEnvelope(() =>
    string.Join(
        "\n",
        text.Split('\n')
            .Select(line => line.Trim())
    ).Trim()
);
