using Apia.StandIn;
using Apia;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.Tagging;
using Timelines.UseCases.Tags;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class PostTaggingTests
{
    [Fact]
    public async Task KeepsTheSameLabelOnTheSamePostAsOneTag()
    {
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived", Noon.On(1));
        var memory = await new StandInMemory(TimelinesIds.Of).With(post);
        await new PostTagging(new(post.OwnerId, post.PostId, "travel"), memory.Branches().Branch()).Yield();
        await new PostTagging(new(post.OwnerId, post.PostId, "travel"), memory.Branches().Branch()).Yield();
        Assert.Single(await memory.All<Tag>().ToListAsync());
    }

    [Fact]
    public async Task IsUnacceptableWithoutALabel()
    {
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived", Noon.On(1));
        Assert.True(
            (await new PostTagging(new(post.OwnerId, post.PostId, " "), (await new StandInMemory(TimelinesIds.Of).With(post)).Branches().Branch()).Yield()).IsT2
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
        => Assert.True(
            (await new PostTagging(new(Guid.NewGuid(), Guid.NewGuid(), "travel"), new StandInMemory(TimelinesIds.Of).Branches().Branch()).Yield()).IsT1
        );
}
