using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class StretchedTests
{
    [Fact]
    public async Task TakesTheUseCaseThatEndsInTheStretch() =>
        Assert.Equal(
            ["App.Tagging.PostTagging"],
            new Stretched(
                await new Stretch(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag"))
                    .Yield(),
                ["PostTagging"]
            ).Select(run => run.UseCase)
        );

    [Fact]
    public async Task TakesWhatTheUseCaseYieldedAsTheResult() =>
        Assert.Equal(
            ["Tag { Label = travel }"],
            new Stretched(
                await new Stretch(("PostTagging", "Yielded", "Tag { Label = travel }"))
                    .Yield(),
                ["PostTagging"]
            ).Select(run => run.Result)
        );

    [Fact]
    public async Task TakesWhatTheUseCaseThrewAsWhatEscaped() =>
        Assert.Equal(
            ["InvalidOperationException"],
            new Stretched(
                await new Stretch(("PostTagging", "Threw", "InvalidOperationException: broken"))
                    .Yield(),
                ["PostTagging"]
            ).Select(run => run.Escaped)
        );

    [Fact]
    public async Task LeavesOutWhatRanAfterTheUseCase() =>
        Assert.Equal(
            [2],
            new Stretched(
                await new Stretch(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag"), ("TagsByPost", "Yielded", "1 Tag"))
                    .Yield(),
                ["PostTagging", "TagsByPost"]
            ).Select(run => run.Passages.Count)
        );

    [Fact]
    public async Task TakesTheUseCaseAroundAUseCaseItMakes() =>
        Assert.Equal(
            ["App.Tagging.FeedByMember"],
            new Stretched(
                await new Stretch(("FollowedIds", "Yielded", "2 Guids"), ("FeedByMember", "Yielded", "3 Posts"))
                    .Yield(),
                new Dictionary<string, IReadOnlyCollection<string>> { ["FollowedIds"] = [], ["FeedByMember"] = ["FollowedIds", "Listed"] }
            ).Select(run => run.UseCase)
        );

    [Fact]
    public void TakesAPictureThatNamesItsUseCaseAsItIs() =>
        Assert.Equal(
            ["App.Tagging.PostTagging"],
            new Stretched(
                new Picture("Keeps the tag", [], "App.Tagging.PostTagging", "Tag"),
                ["TagsByPost"]
            ).Select(run => run.UseCase)
        );

    [Fact]
    public async Task HasNoRunWhereNoUseCaseEndsInTheStretch() =>
        Assert.Empty(
            new Stretched(
                await new Stretch(("WishedTag", "Yielded", "Tag"))
                    .Yield(),
                ["PostTagging"]
            )
        );
}
