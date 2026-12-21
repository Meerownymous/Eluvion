using System.Text.RegularExpressions;
using Tonga.Text;

namespace Orders.Tests.Readme;

/// <summary>The tokens of the code, one space apart and one space at each end.</summary>
public sealed class TokenSpacedText(string code) : TextEnvelope(() =>
    $" {string.Join(" ", Regex.Matches(code, @"\w+|[^\w\s]").Select(token => token.Value))} "
);
