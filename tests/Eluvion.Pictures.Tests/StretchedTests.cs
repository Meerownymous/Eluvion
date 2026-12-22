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
                await new StretchPicture(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag"))
                    .Yield(),
                ["PostTagging"]
            ).Select(run => run.UseCase)
        );

    [Fact]
    public async Task TakesWhatTheUseCaseYieldedAsTheResult() =>
        Assert.Equal(
            ["Tag { Label = travel }"],
            new Stretched(
                await new StretchPicture(("PostTagging", "Yielded", "Tag { Label = travel }"))
                    .Yield(),
                ["PostTagging"]
            ).Select(run => run.Result)
        );

    [Fact]
    public async Task TakesWhatTheUseCaseThrewAsWhatEscaped() =>
        Assert.Equal(
            ["InvalidOperationException"],
            new Stretched(
                await new StretchPicture(("PostTagging", "Threw", "InvalidOperationException: broken"))
                    .Yield(),
                ["PostTagging"]
            ).Select(run => run.Escaped)
        );

    [Fact]
    public async Task LeavesOutWhatRanAfterTheUseCase() =>
        Assert.Equal(
            [2],
            new Stretched(
                await new StretchPicture(("WishedTag", "Yielded", "Tag"), ("PostTagging", "Yielded", "Tag"), ("TagsByPost", "Yielded", "1 Tag"))
                    .Yield(),
                ["PostTagging", "TagsByPost"]
            ).Select(run => run.Passages.Count)
        );

    [Fact]
    public async Task HasNoRunWhereNoUseCaseEndsInTheStretch() =>
        Assert.Empty(
            new Stretched(
                await new StretchPicture(("WishedTag", "Yielded", "Tag"))
                    .Yield(),
                ["PostTagging"]
            )
        );
}
