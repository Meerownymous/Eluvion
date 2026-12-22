using System.Text.RegularExpressions;
using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>What the first group of a pattern captures in each of the given texts.</summary>
public sealed class CapturedTexts(string pattern, IEnumerable<string> texts) : EnumerableEnvelope<string>(
    texts.SelectMany(text => Regex.Matches(text, pattern))
        .Select(match => match.Groups[1].Value)
);
