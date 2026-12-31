using Eluvion.UseCase;
using Eluvion.Pictures;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Planting;
using Apia.StandIn;
using Apia;
using Apia.Memory.Blobs;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.Deletion;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class TimelineDeletionTests
{
    [Fact]
    public async Task ForgetsThePostsTagsAndAttachmentsWithTheTimeline()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var sunset = Guid.NewGuid();
        var beach = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(
            travel,
            new BelongingPost("Coast", new BelongingTags("sea"), new BelongingAttachment(sunset, 0, "sunset"), new BelongingAttachment(beach, 1, "beach"))
        ).Plant(memory);
        await new TimelineDeletion(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Forgets the posts tags and attachments with the timeline")
            .Yield(new(travel.OwnerId, travel.TimelineId));
        var timelineCount = await memory.Entities<Timeline>()
            .All()
            .CountAsync();
        var postCount = await memory.Entities<Post>()
            .All()
            .CountAsync();
        var tagCount = await memory.Entities<Tag>()
            .All()
            .CountAsync();
        var attachmentCount = await memory.Entities<PostAttachment>()
            .All()
            .CountAsync();
        var sunsetBlob = await memory.Entities<IBlob<Attachment>>()
            .Entity(sunset);
        var beachBlob = await memory.Entities<IBlob<Attachment>>()
            .Entity(beach);
        Assert.Equal(
            (0, 0, 0, 0, 0),
            (
                timelineCount,
                postCount,
                tagCount,
                attachmentCount,
                sunsetBlob.Match(_ => 1, _ => 0) + beachBlob.Match(_ => 1, _ => 0)
            )
        );
    }

    [Fact]
    public async Task KeepsThePostsOfOtherTimelines()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new PlantableEntity<Timeline>(travel, new BelongingPost("Arrived")),
            new PlantableEntity<Timeline>(new Timeline(Guid.NewGuid(), travel.OwnerId, "Recipes"), new BelongingPost("Two eggs"))
        ).Plant(memory);
        await new TimelineDeletion(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Keeps the posts of other timelines")
            .Yield(new(travel.OwnerId, travel.TimelineId));
        Assert.Equal(
            ["Two eggs"],
            await memory.Entities<Post>()
                .All()
                .Select(post => post.Content)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
    {
        Assert.True(
            (await new TimelineDeletion(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Pictured("Is no such timeline for an unknown timeline")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid()))
            ).Match(_ => false, noSuchTimeline => true, _ => false)
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel, new BelongingPost("Arrived"))
            .Plant(memory);
        Assert.True(
            (await new TimelineDeletion(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(travel.OwnerId, travel.TimelineId))
            ).Match(_ => false, _ => false, stale => true)
        );
    }
}
