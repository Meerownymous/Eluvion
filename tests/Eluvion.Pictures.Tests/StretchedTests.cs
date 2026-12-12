using Eluvion.Pictures.Tool;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class StretchedTests
{
    [Fact]
    public void TakesTheUseCaseThatEndsInTheStretch() =>
        Assert.Equal(
            ["App.Tagging.PostTagging"],
            new Stretched(
                new Stretch(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag"))
                    .Picture(),
                ["PostTagging"]
            )
                .Run()
                .Select(run => run.UseCase)
        );

    [Fact]
    public void TakesWhatTheUseCaseYieldedAsTheResult() =>
        Assert.Equal(
            ["Tag { Label = travel }"],
            new Stretched(
                new Stretch(("PostTagging", "Yielded", "Tag { Label = travel }"))
                    .Picture(),
                ["PostTagging"]
            )
                .Run()
                .Select(run => run.Result)
        );

    [Fact]
    public void TakesWhatTheUseCaseThrewAsWhatEscaped() =>
        Assert.Equal(
            ["InvalidOperationException"],
            new Stretched(
                new Stretch(("PostTagging", "Threw", "InvalidOperationException: broken"))
                    .Picture(),
                ["PostTagging"]
            )
                .Run()
                .Select(run => run.Escaped)
        );

    [Fact]
    public void LeavesOutWhatRanAfterTheUseCase() =>
        Assert.Equal(
            [2],
            new Stretched(
                new Stretch(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag"), ("TagsByPost", "Yielded", "1 Tag"))
                    .Picture(),
                ["PostTagging", "TagsByPost"]
            )
                .Run()
                .Select(run => run.Passages.Count)
        );

    [Fact]
    public void TakesTheUseCaseAroundAUseCaseItMakes() =>
        Assert.Equal(
            ["App.Tagging.FeedByMember"],
            new Stretched(
                new Stretch(("FollowedIds", "Yielded", "2 Guids"), ("FeedByMember", "Yielded", "3 Posts"))
                    .Picture(),
                new Dictionary<string, IReadOnlyCollection<string>> { ["FollowedIds"] = [], ["FeedByMember"] = ["FollowedIds", "Listed"] }
            )
                .Run()
                .Select(run => run.UseCase)
        );

    [Fact]
    public void TakesAPictureThatNamesItsUseCaseAsItIs() =>
        Assert.Equal(
            ["App.Tagging.PostTagging"],
            new Stretched(
                new Picture("Keeps the tag", [], "App.Tagging.PostTagging", "Tag"),
                ["TagsByPost"]
            )
                .Run()
                .Select(run => run.UseCase)
        );

    [Fact]
    public void HasNoRunWhereNoUseCaseEndsInTheStretch() =>
        Assert.Empty(
            new Stretched(
                new Stretch(("WishedTag", "Yielded", "Tag"))
                    .Picture(),
                ["PostTagging"]
            )
                .Run()
        );
}
