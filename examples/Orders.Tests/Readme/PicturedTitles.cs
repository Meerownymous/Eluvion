using System.Text.RegularExpressions;
using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>The titles of the pictured runs in the tests of Orders.</summary>
public sealed class PicturedTitles() : EnumerableEnvelope<string>(() =>
    typeof(PicturedTitles).Assembly
        .GetManifestResourceNames()
        .Where(name => name.StartsWith("Orders.Tests/"))
        .SelectMany(name =>
            Regex.Matches(
                new EmbeddedText(name)
                    .Str(),
                """new Pictured\("([^"]+)"\)"""
            )
        ).Select(title => title.Groups[1].Value)
);
