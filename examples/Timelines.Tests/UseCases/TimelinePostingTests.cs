using Eluvion.UseCase;
using Eluvion.Pictures;
using Apia.StandIn.Seeding;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon()
        ).Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Place, "Café Central, Vienna"));
        Assert.Equal(
            ["Café Central, Vienna"],
            (await new PostsByTimeline(memory.Recall())
                .Pictured("Remembers a place")
                .Yield(new(travel.OwnerId, travel.TimelineId))
            ).Match(
                posts => posts.Select(listed => listed.Post.Content),
                _ => []
            )
        );
    }

    [Fact]
    public async Task KeepsTheMomentOfPosting()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            3.AtNoon(),
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () => 3.AtNoon()
            ).Pictured("Keeps the moment of posting")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Arrived"))
            ).Match(
                post => post.PostedAt,
                _ => DateTime.MinValue,
                _ => DateTime.MinValue,
                _ => DateTime.MinValue
            )
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
    {
        Assert.True(
            (await new TimelinePosting(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Pictured("Is no such timeline for an unknown timeline")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived"))
            ).Match(
                _ => false,
                noSuchTimeline => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsUnacceptableForALinkThatIsNoWebAddress()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            "A link needs a web address, and \"not a link\" is none.",
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Pictured("Is unacceptable for a link that is no web address")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Link, "not a link"))
            ).Match(
                _ => "",
                _ => "",
                unacceptable => unacceptable.Reason,
                _ => ""
            )
        );
    }

    [Fact]
    public async Task IsUnacceptableForAPhotoWithoutItsPicture()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            "A photo comes with its picture, so it is posted through photo posting.",
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Pictured("Is unacceptable for a photo without its picture")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Photo, "Sunset"))
            ).Match(
                _ => "",
                _ => "",
                unacceptable => unacceptable.Reason,
                _ => ""
            )
        );
    }

    [Fact]
    public async Task NamesTheMissingTimelineBeforeTheUnacceptableContent()
    {
        Assert.True(
            (await new TimelinePosting(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Pictured("Names the missing timeline before the unacceptable content")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), PostKind.Link, "not a link"))
            ).Match(
                _ => false,
                noSuchTimeline => true,
                _ => false,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        Assert.True(
            (await new TimelinePosting(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () => 1.AtNoon()
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Arrived"))
            ).Match(
                _ => false,
                _ => false,
                _ => false,
                stale => true
            )
        );
    }
}
