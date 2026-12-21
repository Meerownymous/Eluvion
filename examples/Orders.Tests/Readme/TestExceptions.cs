using System.Text.RegularExpressions;
using Tonga.Enumerable;

namespace Orders.Tests.Readme;

/// <summary>The names of the exceptions the tests of Orders throw.</summary>
public sealed class TestExceptions() : EnumerableEnvelope<string>(() =>
    typeof(TestExceptions).Assembly
        .GetManifestResourceNames()
        .Where(name => name.StartsWith("Orders.Tests/"))
        .SelectMany(name =>
            Regex.Matches(
                new EmbeddedText(name)
                    .Str(),
                """new (\w+Exception)\("""
            )
        ).Select(exception => exception.Groups[1].Value)
);
