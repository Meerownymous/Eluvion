using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.Test.Shared.Seeding;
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
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Arrived")).Plant(memory);
        await new PostTagging(new(travel.OwnerId, postId, "travel"), memory.Branches().Branch()).Yield();
        await new PostTagging(new(travel.OwnerId, postId, "travel"), memory.Branches().Branch()).Pictured("Keeps the same label on the same post as one tag").Yield();
        Assert.Single(await memory.All<Tag>().ToListAsync());
    }

    [Fact]
    public async Task IsUnacceptableWithoutALabel()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Arrived")).Plant(memory);
        Assert.True(
            (await new PostTagging(new(travel.OwnerId, postId, " "), memory.Branches().Branch()).Pictured("Is unacceptable without a label").Yield()).IsT2
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
        => Assert.True(
            (await new PostTagging(new(Guid.NewGuid(), Guid.NewGuid(), "travel"), new StandInMemory(TimelinesIds.Of).Branches().Branch()).Pictured("Is no such post for an unknown post").Yield()).IsT1
        );

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Arrived")).Plant(memory);
        Assert.True(
            (await new PostTagging(new(travel.OwnerId, postId, "travel"), new StaleBranches(memory.Branches()).Branch()).Pictured("Is stale where the commit is stale").Yield()).IsT3
        );
    }
}
