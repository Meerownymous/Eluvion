using Eluvion.Pictures;
using Apia;
using Apia.StandIn;
using SocialNetwork.Tests.StandIn;
using Xunit;
using SocialNetwork.Discussion.UseCases.Posts;
using SocialNetwork.Discussion.UseCases.Posts.Creation;

namespace SocialNetwork.Tests.UseCases;

public sealed class PostCreationTests
{
    [Fact]
    public async Task PostsTheTextOfTheMemberAtThisMoment()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        var author = Guid.NewGuid();
        using var picture = new Pictured("Posts the text of the member at this moment");
        await new PostCreation(
            new(author, "Hello"),
            memory.Memorizing()
                .NewBranch(),
            () => 2.AtNoon()
        ).Yield();
        Assert.Equal(
            [
                (author, "Hello", 2.AtNoon())
            ],
            await memory.Entities<Post>()
                .All()
                .Select(post => (post.AuthorId, post.Text, post.PostedAt))
                .ToListAsync()
        );
    }

    [Fact]
    public async Task PostsOneTextTwiceWhenTheMemberWishesItTwice()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        var wish = new PostCreation.Wish(Guid.NewGuid(), "Hello");
        await new PostCreation(
            wish,
            memory.Memorizing()
                .NewBranch(),
            () => 2.AtNoon()
        ).Yield();
        using var picture = new Pictured("Posts one text twice when the member wishes it twice");
        await new PostCreation(
            wish,
            memory.Memorizing()
                .NewBranch(),
            () => 2.AtNoon()
        ).Yield();
        Assert.Equal(
            2,
            await memory.Entities<Post>()
                .All()
                .CountAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWhenTheTextIsBlank()
    {
        using var picture = new Pictured("Is unacceptable when the text is blank");
        Assert.True(
            (await new PostCreation(
                new(Guid.NewGuid(), " "),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 2.AtNoon()
            ).Yield()
            ).Match(
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task LeavesNoPostWhenTheTextIsBlank()
    {
        var memory = new StandInMemory(new BlueprintIdentity());
        using var picture = new Pictured("Leaves no post when the text is blank");
        await new PostCreation(
            new(Guid.NewGuid(), " "),
            memory.Memorizing()
                .NewBranch(),
            () => 2.AtNoon()
        ).Yield();
        Assert.Empty(
            await memory.Entities<Post>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        using var picture = new Pictured("Is stale where the commit is stale");
        Assert.True(
            (await new PostCreation(
                new(Guid.NewGuid(), "Hello"),
                new StaleAnsweringMemorizing(
                    new StandInMemory(new BlueprintIdentity())
                        .Memorizing()
                ).NewBranch(),
                () => 2.AtNoon()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                stale => true
            )
        );
    }
}
