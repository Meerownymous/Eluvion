using System.Text.RegularExpressions;
using Xunit;

namespace Orders.Tests.Readme;

/// <summary>
/// Each C# block of the README, the tutorial, the README of
/// Eluvion.Pictures and the AGENTS.md of each template, every line trimmed.
/// </summary>
public sealed class GuideCodeBlocks() : TheoryData<string>(
    typeof(GuideCodeBlocks).Assembly
        .GetManifestResourceNames()
        .Where(name => name.StartsWith("guides/"))
        .SelectMany(name =>
            Regex.Matches(
                new EmbeddedText(name)
                    .Str(),
                "```csharp\n(.*?)```",
                RegexOptions.Singleline
            )
        ).Select(block =>
            new LineTrimmedText(block.Groups[1].Value)
                .Str()
        ).Distinct()
);
