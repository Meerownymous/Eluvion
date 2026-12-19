using Eluvion.Pictures;
using Timelines.Tests.Scenarios;
using Apia.Test.Shared.Seeding;
using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.ByTimeline;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class PostsByTimelineTests
{
    [Fact]
    public async Task ListsThePostsNewestFirstWithTheirLabels()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(
            travel,
            new BelongingPost(
                Noon.On(1),
                "Arrived",
                new BelongingTags("vienna", "austria")
            ),
            new BelongingPost(
                Noon.On(5),
                "Left"
            )
        )
            .Plant(memory);
        using var picture = new Pictured("Lists the posts newest first with their labels");
        Assert.Equal(
            ["Left: ", "Arrived: austria, vienna"],
            (await new PostsByTimeline(new(travel.OwnerId, travel.TimelineId), memory.Recall())
                .Yield()
            ).AsT0
                .Select(listed => $"{listed.Post.Content}: {string.Join(", ", listed.Labels)}")
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
    {
        using var picture = new Pictured("Is no such timeline for an unknown timeline");
        Assert.True(
            (await new PostsByTimeline(
                new(Guid.NewGuid(), Guid.NewGuid()),
                new StandInMemory(TimelinesIds.Of)
                    .Recall()
            )
                .Yield()
            ).IsT1
        );
    }
}
