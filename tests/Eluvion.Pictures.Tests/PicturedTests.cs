using Eluvion.UseCase;
using Eluvion.Watch;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class PicturedTests
{
    [Fact]
    public async Task YieldsWhatTheUseCaseYields() =>
        Assert.Equal(
            42,
            await new Doubling()
                .Pictured("doubles")
                .Yield(21)
        );

    [Fact]
    public async Task WritesWhatTheStepsAndTheUseCaseDid()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Doubling()
            .Watched(
                new PictureRecording("doubles", folder)
            ).Yield(21);
        Assert.Equal(
            ["Doubled Took 21", "Doubled Yielded 42", "Doubling Yielded 42"],
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Passages
                .Select(passage => $"{passage.Step} {passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task WritesWhatEscaped()
    {
        var folder = await new TempFolder()
            .Yield();
        await Record.ExceptionAsync(() =>
            new Breaking()
                .Watched(
                    new PictureRecording("breaks", folder)
                ).Yield(7)
        );
        Assert.Equal(
            "Breaking Threw InvalidOperationException: broken",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Passages
                .Select(passage => $"{passage.Step} {passage.Deed} {passage.Value}")
                .Last()
        );
    }

    [Fact]
    public async Task LetsWhatEscapedCarryOnOutwards()
    {
        var folder = await new TempFolder()
            .Yield();
        Assert.IsType<InvalidOperationException>(
            await Record.ExceptionAsync(() =>
                new Breaking()
                    .Watched(
                        new PictureRecording("breaks", folder)
                    ).Yield(7)
            )
        );
    }
}
