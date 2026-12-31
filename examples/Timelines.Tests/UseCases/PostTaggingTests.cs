using Eluvion.UseCase;
using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Planting;
using Apia.StandIn;
using Apia;
using Apia.Memory.Branch.Commit;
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
        await new PlantableEntity<Timeline>(travel, new BelongingPost(postId, "Arrived"))
            .Plant(memory);
        await new PostTagging(memory.Memorizing())
            .Yield(new(travel.OwnerId, postId, "travel"));
        await new PostTagging(memory.Memorizing())
            .Pictured("Keeps the same label on the same post as one tag")
            .Yield(new(travel.OwnerId, postId, "travel"));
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
        await new PlantableEntity<Timeline>(travel, new BelongingPost(postId, "Arrived"))
            .Plant(memory);
        Assert.True(
            (await new PostTagging(memory.Memorizing())
                .Pictured("Is unacceptable without a label")
                .Yield(new(travel.OwnerId, postId, " "))
            ).Match(_ => false, _ => false, unacceptable => true, _ => false)
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
    {
        Assert.True(
            (await new PostTagging(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
            ).Pictured("Is no such post for an unknown post")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), "travel"))
            ).Match(_ => false, noSuchPost => true, _ => false, _ => false)
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel, new BelongingPost(postId, "Arrived"))
            .Plant(memory);
        Assert.True(
            (await new PostTagging(
                new StaleAnsweringMemorizing(memory.Memorizing())
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(travel.OwnerId, postId, "travel"))
            ).Match(_ => false, _ => false, _ => false, stale => true)
        );
    }

    [Fact]
    public async Task TagsThePostInTheNextRunIfTheFirstCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel, new BelongingPost(postId, "Arrived"))
            .Plant(memory);
        await new PostTagging(
            new OvertakenMemorizing(memory.Memorizing())
        ).RetryingWhen(outcome => outcome is { Value: Stale }, attempts: 2)
            .Yield(new(travel.OwnerId, postId, "travel"));
        Assert.Single(
            await memory.Entities<Tag>()
                .All()
                .ToListAsync()
        );
    }
}
