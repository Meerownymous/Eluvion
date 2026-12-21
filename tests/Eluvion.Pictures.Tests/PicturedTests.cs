using Eluvion.Seed;
using Tonga;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class PicturedTests
{
    [Fact]
    public async Task YieldsWhatTheUseCaseYields()
    {
        var folder = await new TempFolder()
            .Yield();
        Assert.Equal(
            42,
            await new Pictured<int>(
                "doubles",
                new Doubling(21),
                folder
            ).Yield()
        );
    }

    [Fact]
    public async Task YieldsWhatTheUseCaseYieldsAsASmart() =>
        Assert.Equal(
            42,
            await new Doubling(21)
                .Pictured("doubles")
                .Yield()
        );

    [Fact]
    public async Task WritesTheValueOfAUnionAlone()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<OneOf.OneOf<Like, int>>(
            "unites",
            OneOf.OneOf<Like, int>.FromT0(
                new Like(7)
            ).AsSeed(),
            folder
        ).Yield();
        Assert.Equal(
            "Like { Id = 7 }",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Result
        );
    }

    [Fact]
    public async Task CountsAListAUnionHolds()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<OneOf.OneOf<IReadOnlyList<string>, int>>(
            "lists",
            OneOf.OneOf<IReadOnlyList<string>, int>.FromT0(["Hi", "Ho"])
                .AsSeed(),
            folder
        ).Yield();
        Assert.Equal(
            "2 Strings",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Result
        );
    }

    [Fact]
    public async Task CountsAListOfANameThatEndsInSWithoutAnotherS()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<IReadOnlyList<PostAndLabels>>(
            "lists",
            new List<PostAndLabels> { new("Hi", []), new("Ho", []) }
                .AsSeed<IReadOnlyList<PostAndLabels>>(),
            folder
        ).Yield();
        Assert.Equal(
            "2 PostAndLabels",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Result
        );
    }

    [Fact]
    public async Task WritesAGenericValueThatWritesNothingOfItsOwnByItsNameAndWhatItIsOf()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<IScalar<PostAndLabels>>(
            "boxed",
            new GivenScalar<PostAndLabels>(
                new PostAndLabels("Hi", [])
            ).AsSeed<IScalar<PostAndLabels>>(),
            folder
        ).Yield();
        Assert.Equal(
            "GivenScalar<PostAndLabels>",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Result
        );
    }

    [Fact]
    public async Task CutsAnIdToItsFirstDigits()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<string>("ids", "Post { PostId = 92d65918-d469-49f5-a334-feaaba433dd4 }".AsSeed(), folder)
            .Yield();
        Assert.Equal(
            "Post { PostId = 92d6… }",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Result
        );
    }

    [Fact]
    public async Task WritesAListInARecordAsWhatItHolds()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<string>(
            "lists",
            "Stale { Changes = <>z__ReadOnlySingleElementList`1[Apia.Memory.Branch.Commit.Changed], Answers = Apia.Memory.Branch.Commit.ChangedAnswer[] }".AsSeed(),
            folder
        ).Yield();
        Assert.Equal(
            "Stale { Changes = Changed[], Answers = ChangedAnswer[] }",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Result
        );
    }

    [Fact]
    public async Task WritesTheTitle()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        ).Yield();
        Assert.Equal(
            "doubles",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Title
        );
    }

    [Fact]
    public async Task WritesTheUseCase()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        ).Yield();
        Assert.Equal(
            typeof(Doubling).FullName,
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).UseCase
        );
    }

    [Fact]
    public async Task WritesWhatTheStepsDid()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        ).Yield();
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
    public async Task WritesTheResult()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        ).Yield();
        Assert.Equal(
            "42",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Result
        );
    }

    [Fact]
    public async Task WritesWhatEscaped()
    {
        var folder = await new TempFolder()
            .Yield();
        await Record.ExceptionAsync(() =>
            new Pictured<int>("breaks", new Breaking(), folder)
                .Yield()
        );
        Assert.Equal(
            "InvalidOperationException",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Escaped
        );
    }

    [Fact]
    public async Task LetsWhatEscapedCarryOnOutwards()
    {
        var folder = await new TempFolder()
            .Yield();
        Assert.IsType<InvalidOperationException>(
            await Record.ExceptionAsync(() =>
                new Pictured<int>("breaks", new Breaking(), folder)
                    .Yield()
            )
        );
    }

    [Fact]
    public async Task WritesNothingWithoutAFolder()
    {
        var folder = await new TempFolder()
            .Yield();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            ""
        ).Yield();
        Assert.Empty(
            Directory.GetFiles(folder)
        );
    }

    [Fact]
    public async Task WritesWhatTheStepsOfTheRunInItsStretchDid()
    {
        var folder = await new TempFolder()
            .Yield();
        using (new Pictured("doubles", folder))
            await new Doubling(21)
                .Yield();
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
    public async Task WritesTheTitleOfItsStretch()
    {
        var folder = await new TempFolder()
            .Yield();
        using (new Pictured("doubles", folder))
            await new Doubling(21)
                .Yield();
        Assert.Equal(
            "doubles",
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Title
        );
    }

    [Fact]
    public async Task WatchesNothingAfterItsStretch()
    {
        var folder = await new TempFolder()
            .Yield();
        using (new Pictured("doubles", folder))
        { }
        await new Doubling(21)
            .Yield();
        Assert.Empty(
            (
                await new WrittenPicture(folder)
                    .Yield()
            ).Passages
        );
    }

    [Fact]
    public async Task WritesNothingOfAStretchWithoutAFolder()
    {
        var folder = await new TempFolder()
            .Yield();
        using (new Pictured("doubles", ""))
            await new Doubling(21)
                .Yield();
        Assert.Empty(
            Directory.GetFiles(folder)
        );
    }
}
