using Eluvion.Pictures.Tool;
using Tonga.Enumerable;
using Xunit;

namespace Orders.Tests.Readme;

/// <summary>
/// Every C# block in the README, the tutorial, the READMEs of Eluvion.Pictures and Eluvion.Pushkin and the AGENTS.md of each template.
/// </summary>
public sealed class GuideCodeBlocks() : TheoryData<string>(
    new CapturedTexts(
        "(?s)```csharp\n(.*?)```",
        new ResourceTexts("Guides")
    ).AsDistinct()
);
