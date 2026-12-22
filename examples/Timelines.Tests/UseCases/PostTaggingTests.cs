using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Seeding;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Arrived")
        ).Plant(memory);
        await new PostTagging(
            new(travel.OwnerId, postId, "travel"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        using var picture = new Pictured("Keeps the same label on the same post as one tag");
        await new PostTagging(
            new(travel.OwnerId, postId, "travel"),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Single(
            await memory.Entities<Tag>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWithoutALabel()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Arrived")
        ).Plant(memory);
        using var picture = new Pictured("Is unacceptable without a label");
        Assert.True(
            (await new PostTagging(
                new(travel.OwnerId, postId, " "),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
    {
        using var picture = new Pictured("Is no such post for an unknown post");
        Assert.True(
            (await new PostTagging(
                new(Guid.NewGuid(), Guid.NewGuid(), "travel"),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                noSuchPost => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Arrived")
        ).Plant(memory);
        using var picture = new Pictured("Is stale where the commit is stale");
        Assert.True(
            (await new PostTagging(
                new(travel.OwnerId, postId, "travel"),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                _ => false,
                stale => true
            )
        );
    }
}
