using Eluvion.UseCase;
using Tonga.IO;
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
    public async Task YieldsWithoutAWishWhatTheUseCaseYields() =>
        Assert.Equal(
            42,
            await new GivenAnswer(42)
                .Pictured("answers")
                .Yield()
        );

    [Fact]
    public async Task WritesTheRunWithoutAWish()
    {
        using var folder = new TempDirectory();
        await new GivenAnswer(42)
            .Pictured(new PictureRecording("answers", folder.Value().FullName))
            .Yield();
        Assert.Equal(
            "GivenAnswer Yielded 42",
            (
                await new WrittenPicture(folder.Value().FullName)
                    .Yield()
            ).Passages
                .Select(passage => $"{passage.Step} {passage.Deed} {passage.Value}")
                .Last()
        );
    }

    [Fact]
    public async Task WritesWhatTheStepsAndTheUseCaseDid()
    {
        using var folder = new TempDirectory();
        await new Doubling()
            .Pictured(new PictureRecording("doubles", folder.Value().FullName))
            .Yield(21);
        Assert.Equal(
            ["Doubled Took 21", "Doubled Yielded 42", "Doubling Yielded 42"],
            (
                await new WrittenPicture(folder.Value().FullName)
                    .Yield()
            ).Passages
                .Select(passage => $"{passage.Step} {passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task WritesWhatEscaped()
    {
        using var folder = new TempDirectory();
        await Record.ExceptionAsync(() =>
            new Breaking()
                .Pictured(new PictureRecording("breaks", folder.Value().FullName))
                .Yield(7)
        );
        Assert.Equal(
            "Breaking Threw InvalidOperationException: broken",
            (
                await new WrittenPicture(folder.Value().FullName)
                    .Yield()
            ).Passages
                .Select(passage => $"{passage.Step} {passage.Deed} {passage.Value}")
                .Last()
        );
    }

    [Fact]
    public async Task LetsWhatEscapedCarryOnOutwards()
    {
        using var folder = new TempDirectory();
        Assert.IsType<InvalidOperationException>(
            await Record.ExceptionAsync(() =>
                new Breaking()
                    .Pictured(new PictureRecording("breaks", folder.Value().FullName))
                    .Yield(7)
            )
        );
    }
}
