using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Xunit;

namespace Orders.Tests.Readme;

/// <summary>
/// Each C# block of the README, the tutorial, the README of
/// Eluvion.Pictures and the AGENTS.md of each template.
/// </summary>
public sealed class GuideCodeBlocks() : TheoryData<string>(
    new CapturedTexts(
        "(?s)```csharp\n(.*?)```",
        new ResourceTexts("Guides", typeof(GuideCodeBlocks))
    ).AsDistinct()
);
