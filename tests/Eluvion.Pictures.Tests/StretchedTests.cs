using System.Text.Json.Nodes;
using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class StretchedTests
{
    private static JsonObject Stretch(params (string step, string deed, string value)[] passages) =>
        new()
        {
            ["title"] = "Keeps the tag",
            ["passages"] = new JsonArray(
                passages.Select(passage => (JsonNode)new JsonObject
                {
                    ["step"] = passage.step, ["type"] = $"App.Tagging.{passage.step}", ["deed"] = passage.deed, ["value"] = passage.value
                })
                    .ToArray()
            )
        };

    [Fact]
    public void TakesTheUseCaseThatEndsInTheStretch() =>
        Assert.Equal(
            "App.Tagging.PostTagging",
            (string?)new Stretched(
                Stretch(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag")),
                ["PostTagging"]
            )
                .Picture()!["useCase"]
        );

    [Fact]
    public void TakesWhatTheUseCaseYieldedAsTheResult() =>
        Assert.Equal(
            "Tag { Label = travel }",
            (string?)new Stretched(
                Stretch(("PostTagging", "Yielded", "Tag { Label = travel }")),
                ["PostTagging"]
            )
                .Picture()!["result"]
        );

    [Fact]
    public void TakesWhatTheUseCaseThrewAsWhatEscaped() =>
        Assert.Equal(
            "InvalidOperationException",
            (string?)new Stretched(
                Stretch(("PostTagging", "Threw", "InvalidOperationException: broken")),
                ["PostTagging"]
            )
                .Picture()!["escaped"]
        );

    [Fact]
    public void LeavesOutWhatRanAfterTheUseCase() =>
        Assert.Equal(
            2,
            new Stretched(
                Stretch(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag"), ("TagsByPost", "Yielded", "1 Tag")),
                ["PostTagging", "TagsByPost"]
            )
                .Picture()!["passages"]!
                .AsArray().Count
        );

    [Fact]
    public void TakesTheUseCaseAroundAUseCaseItMakes() =>
        Assert.Equal(
            "App.Tagging.FeedByMember",
            (string?)new Stretched(
                Stretch(("FollowedIds", "Yielded", "2 Guids"), ("FeedByMember", "Yielded", "3 Posts")),
                new Dictionary<string, IReadOnlyCollection<string>> { ["FollowedIds"] = [], ["FeedByMember"] = ["FollowedIds", "Listed"] }
            )
                .Picture()!["useCase"]
        );

    [Fact]
    public void HasNoRunWhereNoUseCaseEndsInTheStretch() =>
        Assert.Null(
            new Stretched(
                Stretch(("WishedTag", "Yielded", "Tag")),
                ["PostTagging"]
            )
                .Picture()
        );
}
