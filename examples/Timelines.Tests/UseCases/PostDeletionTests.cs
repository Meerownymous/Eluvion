using Apia;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.Deletion;
using Timelines.UseCases.Tags;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class PostDeletionTests
{
    [Fact]
    public async Task ForgetsTheTagsWithThePost()
    {
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived", Noon.On(1));
        var memory = await (await new StandInMemory().With(post)).With(new Tag(Guid.NewGuid(), post.PostId, post.OwnerId, "travel"));
        await new PostDeletion(new(post.OwnerId, post.PostId), memory.Branches().Branch()).Yield();
        Assert.Empty(await memory.All<Tag>().ToListAsync());
    }

    [Fact]
    public async Task NamesTheDeletedPost()
    {
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived", Noon.On(1));
        Assert.Equal(
            post.PostId,
            (await new PostDeletion(new(post.OwnerId, post.PostId), (await new StandInMemory().With(post)).Branches().Branch()).Yield()).AsT0.Id
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
        => Assert.True(
            (await new PostDeletion(new(Guid.NewGuid(), Guid.NewGuid()), new StandInMemory().Branches().Branch()).Yield()).IsT1
        );
}
