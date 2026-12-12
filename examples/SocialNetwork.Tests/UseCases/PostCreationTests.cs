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
        await new PostCreation(new(author, "Hello"), memory.Branches().Branch(), () => Noon.On(2)).Pictured("Posts the text of the member at this moment").Yield();
        Assert.Equal(
            [(author, "Hello", Noon.On(2))],
            await memory.All<Post>().Select(post => (post.AuthorId, post.Text, post.PostedAt)).ToListAsync()
        );
    }

    [Fact]
    public async Task PostsOneTextTwiceWhenTheMemberWishesItTwice()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        var wish = new PostCreation.Wish(Guid.NewGuid(), "Hello");
        await new PostCreation(wish, memory.Branches().Branch(), () => Noon.On(2)).Yield();
        await new PostCreation(wish, memory.Branches().Branch(), () => Noon.On(2)).Pictured("Posts one text twice when the member wishes it twice").Yield();
        Assert.Equal(2, await memory.All<Post>().CountAsync());
    }

    [Fact]
    public async Task IsUnacceptableWhenTheTextIsBlank()
        => Assert.True(
            (await new PostCreation(new(Guid.NewGuid(), " "), new StandInMemory(SocialNetworkIds.Of).Branches().Branch(), () => Noon.On(2)).Pictured("Is unacceptable when the text is blank").Yield()).IsT1
        );

    [Fact]
    public async Task LeavesNoPostWhenTheTextIsBlank()
    {
        var memory = new StandInMemory(SocialNetworkIds.Of);
        await new PostCreation(new(Guid.NewGuid(), " "), memory.Branches().Branch(), () => Noon.On(2)).Pictured("Leaves no post when the text is blank").Yield();
        Assert.Empty(await memory.All<Post>().ToListAsync());
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
        => Assert.True(
            (await new PostCreation(new(Guid.NewGuid(), "Hello"), new StaleBranches(new StandInMemory(SocialNetworkIds.Of).Branches()).Branch(), () => Noon.On(2)).Pictured("Is stale where the commit is stale").Yield()).IsT2
        );
}
