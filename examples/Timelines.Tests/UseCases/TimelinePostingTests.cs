using Eluvion.Pictures;
using Apia.Test.Shared.Seeding;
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
            new(travel.OwnerId, travel.TimelineId, PostKind.Place, "Café Central, Vienna"),
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon()
        ).Yield();
        using var picture = new Pictured("Remembers a place");
        Assert.Equal(
            ["Café Central, Vienna"],
            (await new PostsByTimeline(new(travel.OwnerId, travel.TimelineId), memory.Recall())
                .Yield()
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
        using var picture = new Pictured("Keeps the moment of posting");
        Assert.Equal(
            3.AtNoon(),
            (await new TimelinePosting(
                new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Arrived"),
                memory.Memorizing()
                    .NewBranch(),
                () => 3.AtNoon()
            ).Yield()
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
        using var picture = new Pictured("Is no such timeline for an unknown timeline");
        Assert.True(
            (await new TimelinePosting(
                new(Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived"),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Yield()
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
        using var picture = new Pictured("Is unacceptable for a link that is no web address");
        Assert.Equal(
            "A link needs a web address, and \"not a link\" is none.",
            (await new TimelinePosting(
                new(travel.OwnerId, travel.TimelineId, PostKind.Link, "not a link"),
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Yield()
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
        using var picture = new Pictured("Is unacceptable for a photo without its picture");
        Assert.Equal(
            "A photo comes with its picture, so it is posted through photo posting.",
            (await new TimelinePosting(
                new(travel.OwnerId, travel.TimelineId, PostKind.Photo, "Sunset"),
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Yield()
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
        using var picture = new Pictured("Names the missing timeline before the unacceptable content");
        Assert.True(
            (await new TimelinePosting(
                new(Guid.NewGuid(), Guid.NewGuid(), PostKind.Link, "not a link"),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Yield()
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
        using var picture = new Pictured("Is stale where the commit is stale");
        Assert.True(
            (await new TimelinePosting(
                new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Arrived"),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () => 1.AtNoon()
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
