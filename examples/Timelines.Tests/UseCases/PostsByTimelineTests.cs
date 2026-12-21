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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(
                1.AtNoon(),
                "Arrived",
                new BelongingTags("vienna", "austria")
            ),
            new BelongingPost(
                5.AtNoon(),
                "Left"
            )
        ).Plant(memory);
        using var picture = new Pictured("Lists the posts newest first with their labels");
        Assert.Equal(
            ["Left: ", "Arrived: austria, vienna"],
            (await new PostsByTimeline(new(travel.OwnerId, travel.TimelineId), memory.Recall())
                .Yield()
            ).Match(
                posts => posts.Select(listed => $"{listed.Post.Content}: {string.Join(", ", listed.Labels)}"),
                _ => []
            )
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
    {
        using var picture = new Pictured("Is no such timeline for an unknown timeline");
        Assert.True(
            (await new PostsByTimeline(
                new(Guid.NewGuid(), Guid.NewGuid()),
                new StandInMemory(new BlueprintIdentity())
                    .Recall()
            ).Yield()
            ).Match(
                _ => false,
                noSuchTimeline => true
            )
        );
    }
}
