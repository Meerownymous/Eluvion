using System.Text.RegularExpressions;
using Xunit;

namespace Orders.Tests.Readme;

/// <summary>Each C# block of the README, every line trimmed.</summary>
public sealed class ReadmeCodeBlocks() : TheoryData<string>(
    Regex.Matches(
        new EmbeddedText("README.md")
            .Str(),
        "```csharp\n(.*?)```",
        RegexOptions.Singleline
    ).Select(block =>
        new LineTrimmedText(block.Groups[1].Value)
            .Str()
    )
);
