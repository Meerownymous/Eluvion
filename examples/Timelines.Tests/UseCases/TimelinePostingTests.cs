using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.ByTimeline;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.Posting;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class TimelinePostingTests
{
    [Fact]
    public async Task RemembersAPlace()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = await new StandInMemory(TimelinesIds.Of).With(travel);
        await new TimelinePosting(new(travel.OwnerId, travel.TimelineId, PostKind.Place, "Café Central, Vienna"), memory.Branches().Branch(), () => Noon.On(1)).Yield();
        Assert.Equal(
            ["Café Central, Vienna"],
            (await new PostsByTimeline(new(travel.OwnerId, travel.TimelineId), memory.Recall()).Yield()).AsT0.Select(listed => listed.Post.Content)
        );
    }

    [Fact]
    public async Task KeepsTheMomentOfPosting()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.Equal(
            Noon.On(3),
            (await new TimelinePosting(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Arrived"), (await new StandInMemory(TimelinesIds.Of).With(travel)).Branches().Branch(), () => Noon.On(3)).Yield()).AsT0.PostedAt
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
        => Assert.True(
            (await new TimelinePosting(new(Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived"), new StandInMemory(TimelinesIds.Of).Branches().Branch(), () => Noon.On(1)).Yield()).IsT1
        );

    [Fact]
    public async Task IsUnacceptableForALinkThatIsNoWebAddress()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.True(
            (await new TimelinePosting(new(travel.OwnerId, travel.TimelineId, PostKind.Link, "not a link"), (await new StandInMemory(TimelinesIds.Of).With(travel)).Branches().Branch(), () => Noon.On(1)).Yield()).IsT2
        );
    }

    [Fact]
    public async Task IsUnacceptableForAPhotoWithoutItsPicture()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.True(
            (await new TimelinePosting(new(travel.OwnerId, travel.TimelineId, PostKind.Photo, "Sunset"), (await new StandInMemory(TimelinesIds.Of).With(travel)).Branches().Branch(), () => Noon.On(1)).Yield()).IsT2
        );
    }

    [Fact]
    public async Task NamesTheMissingTimelineBeforeTheUnacceptableContent()
        => Assert.True(
            (await new TimelinePosting(new(Guid.NewGuid(), Guid.NewGuid(), PostKind.Link, "not a link"), new StandInMemory(TimelinesIds.Of).Branches().Branch(), () => Noon.On(1)).Yield()).IsT1
        );

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.True(
            (await new TimelinePosting(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Arrived"), new StaleBranches((await new StandInMemory(TimelinesIds.Of).With(travel)).Branches()).Branch(), () => Noon.On(1)).Yield()).IsT3
        );
    }
}
