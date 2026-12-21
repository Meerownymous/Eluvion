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
        var memory = new StandInMemory(SocialNetworkIds.Of);
        var author = Guid.NewGuid();
        using var picture = new Pictured("Posts the text of the member at this moment");
        await new PostCreation(
            new(author, "Hello"),
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(2)
        )
            .Yield();
        Assert.Equal(
            [
                (author, "Hello", Noon.On(2))
            ],
            await memory.All<Post>()
                .Select(post => (post.AuthorId, post.Text, post.PostedAt))
                .ToListAsync()
        );
    }

    [Fact]
    public async Task PostsOneTextTwiceWhenTheMemberWishesItTwice()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        var wish = new PostCreation.Wish(Guid.NewGuid(), "Hello");
        await new PostCreation(
            wish,
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(2)
        )
            .Yield();
        using var picture = new Pictured("Posts one text twice when the member wishes it twice");
        await new PostCreation(
            wish,
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(2)
        )
            .Yield();
        Assert.Equal(
            2,
            await memory.All<Post>()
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
                new StandInMemory(SocialNetworkIds.Of)
                    .Memorizing()
                    .NewBranch(),
                () => Noon.On(2)
            )
                .Yield()
            ).IsT1
        );
    }

    [Fact]
    public async Task LeavesNoPostWhenTheTextIsBlank()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        using var picture = new Pictured("Leaves no post when the text is blank");
        await new PostCreation(
            new(Guid.NewGuid(), " "),
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(2)
        )
            .Yield();
        Assert.Empty(
            await memory.All<Post>()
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
                    new StandInMemory(SocialNetworkIds.Of)
                        .Memorizing()
                )
                    .NewBranch(),
                () => Noon.On(2)
            )
                .Yield()
            ).IsT2
        );
    }
}
