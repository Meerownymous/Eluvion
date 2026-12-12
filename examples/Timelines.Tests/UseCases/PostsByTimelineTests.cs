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
        var arrived = new Post(Guid.NewGuid(), travel.TimelineId, travel.OwnerId, PostKind.Text, "Arrived", Noon.On(1));
        var left = new Post(Guid.NewGuid(), travel.TimelineId, travel.OwnerId, PostKind.Text, "Left", Noon.On(5));
        var memory = await (await (await new StandInMemory(TimelinesIds.Of).With(travel)).With(arrived, left)).With(
            new Tag(Guid.NewGuid(), arrived.PostId, travel.OwnerId, "vienna"),
            new Tag(Guid.NewGuid(), arrived.PostId, travel.OwnerId, "austria")
        );
        Assert.Equal(
            ["Left: ", "Arrived: austria, vienna"],
            (await new PostsByTimeline(new(travel.OwnerId, travel.TimelineId), memory.Recall()).Yield()).AsT0
                .Select(listed => $"{listed.Post.Content}: {string.Join(", ", listed.Labels)}")
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
        => Assert.True(
            (await new PostsByTimeline(new(Guid.NewGuid(), Guid.NewGuid()), new StandInMemory(TimelinesIds.Of).Recall()).Yield()).IsT1
        );
}
