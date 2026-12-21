using Eluvion.UseCase;
using Eluvion.Pictures;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Seeding;
using Apia.StandIn;
using Apia;
using Apia.Memory.Blobs;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.Deletion;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class TimelineDeletionTests
{
    [Fact]
    public async Task ForgetsThePostsTagsAndPhotosWithTheTimeline()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var sunset = Guid.NewGuid();
        var beach = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(
                "Coast",
                new BelongingTags("sea"),
                new BelongingPhoto(sunset, 0, "sunset"),
                new BelongingPhoto(beach, 1, "beach")
            )
        ).Plant(memory);
        await new TimelineDeletion(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Forgets the posts tags and photos with the timeline")
            .Yield(new(travel.OwnerId, travel.TimelineId));
        Assert.Equal(
            (0, 0, 0, 0, 0),
            (
                await memory.Entities<Timeline>()
                    .All()
                    .CountAsync(),
                await memory.Entities<Post>()
                    .All()
                    .CountAsync(),
                await memory.Entities<Tag>()
                    .All()
                    .CountAsync(),
                await memory.Entities<PostPhoto>()
                    .All()
                    .CountAsync(),
                (
                    await memory.Entities<IBlob<Photo>>()
                        .Entity(sunset)
                ).Match(_ => 1, _ => 0)
                    + (
                        await memory.Entities<IBlob<Photo>>()
                            .Entity(beach)
                    ).Match(_ => 1, _ => 0)
            )
        );
    }

    [Fact]
    public async Task KeepsThePostsOfOtherTimelines()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new Seed<Timeline>(
                travel,
                new BelongingPost("Arrived")
            ),
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), travel.OwnerId, "Recipes"),
                new BelongingPost("Two eggs")
            )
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
            ).Match(
                _ => false,
                noSuchTimeline => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost("Arrived")
        ).Plant(memory);
        Assert.True(
            (await new TimelineDeletion(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(travel.OwnerId, travel.TimelineId))
            ).Match(
                _ => false,
                _ => false,
                stale => true
            )
        );
    }
}
