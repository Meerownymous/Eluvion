using Eluvion.Craft;
using Eluvion.Effect;
using Eluvion.Misc;
using Eluvion.Pictures.Tool;
using Eluvion.Seed;
using Xunit;

namespace Eluvion.Pictures.Tests;

public sealed class PicturedTests
{
    [Fact]
    public async Task YieldsWhatTheUseCaseYields() =>
        Assert.Equal(
            42,
            await new Pictured<int>(
                "doubles",
                new Doubling(21),
                Folder()
            )
                .Yield()
        );

    [Fact]
    public async Task YieldsWhatTheUseCaseYieldsAsASmart() =>
        Assert.Equal(
            42,
            await new Doubling(21)
                .Pictured("doubles")
                .Yield()
        );

    [Fact]
    public async Task WritesTheValueOfAUnionWithoutTheNameOfItsType()
    {
        var folder = Folder();
        await new Pictured<Union>(
            "unites",
            new Union()
                .AsSeed(),
            folder
        )
            .Yield();
        Assert.Equal(
            "Like { Id = 7 }",
            Written(folder).Result
        );
    }

    [Fact]
    public async Task CountsAListAUnionHolds()
    {
        var folder = Folder();
        await new Pictured<OneOf.OneOf<IReadOnlyList<string>, int>>(
            "lists",
            OneOf.OneOf<IReadOnlyList<string>, int>.FromT0(["Hi", "Ho"])
                .AsSeed(),
            folder
        )
            .Yield();
        Assert.Equal(
            "2 Strings",
            Written(folder).Result
        );
    }

    [Fact]
    public async Task CountsAListOfANameThatEndsInSWithoutAnotherS()
    {
        var folder = Folder();
        await new Pictured<IReadOnlyList<PostAndLabels>>(
            "lists",
            new List<PostAndLabels> { new(), new() }
                .AsSeed<IReadOnlyList<PostAndLabels>>(),
            folder
        )
            .Yield();
        Assert.Equal(
            "2 PostAndLabels",
            Written(folder).Result
        );
    }

    [Fact]
    public async Task WritesAGenericValueThatWritesNothingOfItsOwnByItsNameAndTypes()
    {
        var folder = Folder();
        await new Pictured<Boxed<PostAndLabels>>(
            "boxed",
            new Boxed<PostAndLabels>()
                .AsSeed(),
            folder
        )
            .Yield();
        Assert.Equal(
            "Boxed<PostAndLabels>",
            Written(folder).Result
        );
    }

    [Fact]
    public async Task CutsAnIdToItsFirstDigits()
    {
        var folder = Folder();
        await new Pictured<string>("ids", "Post { PostId = 92d65918-d469-49f5-a334-feaaba433dd4 }".AsSeed(), folder)
            .Yield();
        Assert.Equal(
            "Post { PostId = 92d6… }",
            Written(folder).Result
        );
    }

    [Fact]
    public async Task WritesAListInARecordAsWhatItHolds()
    {
        var folder = Folder();
        await new Pictured<string>(
            "lists",
            "Stale { Changes = <>z__ReadOnlySingleElementList`1[Apia.Memory.Branch.Commit.Changed], Answers = Apia.Memory.Branch.Commit.ChangedAnswer[] }".AsSeed(),
            folder
        )
            .Yield();
        Assert.Equal(
            "Stale { Changes = Changed[], Answers = ChangedAnswer[] }",
            Written(folder).Result
        );
    }

    [Fact]
    public async Task WritesTheTitle()
    {
        var folder = Folder();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        )
            .Yield();
        Assert.Equal(
            "doubles",
            Written(folder).Title
        );
    }

    [Fact]
    public async Task WritesTheUseCase()
    {
        var folder = Folder();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        )
            .Yield();
        Assert.Equal(
            typeof(Doubling).FullName,
            Written(folder).UseCase
        );
    }

    [Fact]
    public async Task WritesWhatTheStepsDid()
    {
        var folder = Folder();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        )
            .Yield();
        Assert.Equal(
            ["Doubled Took 21", "Doubled Yielded 42", "Doubling Yielded 42"],
            Written(folder).Passages
                .Select(passage => $"{passage.Step} {passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task WritesTheResult()
    {
        var folder = Folder();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            folder
        )
            .Yield();
        Assert.Equal(
            "42",
            Written(folder).Result
        );
    }

    [Fact]
    public async Task WritesWhatEscaped()
    {
        var folder = Folder();
        await Record.ExceptionAsync(() =>
            new Pictured<int>("breaks", new Breaking(), folder)
                .Yield()
        );
        Assert.Equal(
            "InvalidOperationException",
            Written(folder).Escaped
        );
    }

    [Fact]
    public async Task LetsWhatEscapedCarryOnOutwards() =>
        Assert.IsType<InvalidOperationException>(
            await Record.ExceptionAsync(() =>
                new Pictured<int>("breaks", new Breaking(), Folder())
                    .Yield()
            )
        );

    [Fact]
    public async Task WritesNothingWithoutAFolder()
    {
        var folder = Folder();
        await new Pictured<int>(
            "doubles",
            new Doubling(21),
            ""
        )
            .Yield();
        Assert.Empty(
            Directory.GetFiles(folder)
        );
    }

    [Fact]
    public async Task WritesWhatTheStepsOfTheRunInItsStretchDid()
    {
        var folder = Folder();
        using (new Pictured("doubles", folder))
            await new Doubling(21)
                .Yield();
        Assert.Equal(
            ["Doubled Took 21", "Doubled Yielded 42", "Doubling Yielded 42"],
            Written(folder).Passages
                .Select(passage => $"{passage.Step} {passage.Deed} {passage.Value}")
        );
    }

    [Fact]
    public async Task WritesTheTitleOfItsStretch()
    {
        var folder = Folder();
        using (new Pictured("doubles", folder))
            await new Doubling(21)
                .Yield();
        Assert.Equal(
            "doubles",
            Written(folder).Title
        );
    }

    [Fact]
    public async Task WatchesNothingAfterItsStretch()
    {
        var folder = Folder();
        using (new Pictured("doubles", folder))
        { }
        await new Doubling(21)
            .Yield();
        Assert.Empty(
            Written(folder).Passages
        );
    }

    [Fact]
    public async Task WritesNothingOfAStretchWithoutAFolder()
    {
        var folder = Folder();
        using (new Pictured("doubles", ""))
            await new Doubling(21)
                .Yield();
        Assert.Empty(
            Directory.GetFiles(folder)
        );
    }

    private static string Folder() =>
        Directory.CreateDirectory(
            Path.Combine(Path.GetTempPath(), "eluvion-pictures-" + Guid.NewGuid())
        ).FullName;

    private static Picture Written(string folder) =>
        new DeserializedScalar<Picture>(
            File.ReadAllText(
                Directory.GetFiles(folder)
                    .Single()
            )
        )
            .Value();
}

/// <summary>A craft that hands on twice the number it is given.</summary>
public sealed class Doubled() : CraftEnvelope<int, int>(number => number * 2);

/// <summary>A use case that doubles the given number.</summary>
public sealed class Doubling(int number) : SeedEnvelope<int>(
    number.AsSeed()
        .Craft(new Doubled())
);

/// <summary>A use case whose only step throws.</summary>
public sealed class Breaking() : SeedEnvelope<int>(
    7.AsSeed().Effect(
        new AsEffect<int>(_ => throw new InvalidOperationException("broken"))
    )
);

/// <summary>A value that writes itself as a union does, behind the full name of its type.</summary>
public sealed class Union
{
    public override string ToString() => "Social.Likes.Like: Like { Id = 7 }";
}

public sealed record PostAndLabels;

public sealed class Boxed<T>;

public sealed class Spoken() : CraftEnvelope<int, int>(number => number)
{
    public override string ToString() => "a step that speaks of itself";
}
