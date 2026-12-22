using Eluvion.UseCase;
using Eluvion.Pictures;
using Apia.StandIn.Seeding;
using Apia;
using Apia.Memory.Blobs;
using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Attachments.ByPost;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.ByTimeline;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.Posting;
using Tonga.Text;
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
            ).Match(posts => posts.Select(listed => listed.Post.Content), _ => [])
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
            ).Match(post => post.PostedAt, _ => DateTime.MinValue, _ => DateTime.MinValue, _ => DateTime.MinValue)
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
            ).Match(_ => false, noSuchTimeline => true, _ => false, _ => false)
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
            ).Match(_ => "", _ => "", unacceptable => unacceptable.Reason, _ => "")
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
            ).Match(_ => false, noSuchTimeline => true, _ => false, _ => false)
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
            ).Match(_ => false, _ => false, _ => false, stale => true)
        );
    }

    [Theory]
    [InlineData(PostKind.Place, "Lisbon")]
    [InlineData(PostKind.Link, "https://example.com/lisbon")]
    [InlineData(PostKind.Text, "Arrived")]
    [InlineData(PostKind.Text, "")]
    public async Task KeepsTheAttachmentUnderThePost(PostKind kind, string content)
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            new JpegBlob("sunset")
        ).Yield(new(travel.OwnerId, travel.TimelineId, kind, content))
        ).Match(post => post.PostId, _ => Guid.Empty, _ => Guid.Empty, _ => Guid.Empty);
        Assert.Equal(
            "sunset",
            new AsText(
                await (await new AttachmentByPost(memory.Recall())
                    .Yield(new(travel.OwnerId, postId, 0))
                ).Match(attachment => attachment.Stream(), _ => Task.FromResult(Stream.Null))
            ).Str()
        );
    }

    [Fact]
    public async Task KeepsEveryAttachmentAtItsPosition()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            new JpegBlob("sunset"),
            new JpegBlob("beach")
        ).Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Coast"))
        ).Match(post => post.PostId, _ => Guid.Empty, _ => Guid.Empty, _ => Guid.Empty);
        Assert.Equal(
            "beach",
            new AsText(
                await (await new AttachmentByPost(memory.Recall())
                    .Pictured("Keeps every attachment at its position")
                    .Yield(new(travel.OwnerId, postId, 1))
                ).Match(attachment => attachment.Stream(), _ => Task.FromResult(Stream.Null))
            ).Str()
        );
    }

    [Fact]
    public async Task PlacesEveryAttachmentInThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            new JpegBlob("sunset"),
            new JpegBlob("beach"),
            new AsBlob<string>("application/pdf", new TextContent("map"))
        ).Pictured("Places every attachment in the post")
            .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Coast"))
        ).Match(post => post.PostId, _ => Guid.Empty, _ => Guid.Empty, _ => Guid.Empty);
        Assert.Equal(
            [(postId, 0), (postId, 1), (postId, 2)],
            await memory.Entities<PostAttachment>()
                .All()
                .Select(attachment => (attachment.PostId, attachment.Position))
                .OrderBy(place => place.Position)
                .ToListAsync()
        );
    }

    [Theory]
    [InlineData("image/jpeg", AttachmentKind.Photo)]
    [InlineData("IMAGE/PNG", AttachmentKind.Photo)]
    [InlineData("application/pdf", AttachmentKind.File)]
    public async Task TellsAPhotoFromAFile(string mediaType, AttachmentKind kind)
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            new AsBlob<string>(mediaType, new TextContent("coast"))
        ).Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Coast"))
        ).Match(post => post.PostId, _ => Guid.Empty, _ => Guid.Empty, _ => Guid.Empty);
        Assert.Equal(
            [kind],
            (await new AttachmentByPost(memory.Recall())
                .Yield(new(travel.OwnerId, postId, 0))
            ).Match<AttachmentKind[]>(attachment => [attachment.Details().Kind], _ => [])
        );
    }

    [Fact]
    public async Task IsUnacceptableForAnEmptyTextAlone()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            "A text needs some words or an attachment.",
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon()
            ).Pictured("Is unacceptable for an empty text alone")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, " "))
            ).Match(_ => "", _ => "", unacceptable => unacceptable.Reason, _ => "")
        );
    }

    [Theory]
    [InlineData(PostKind.Place)]
    [InlineData(PostKind.Link)]
    public async Task NeedsItsContentBesideAnAttachment(PostKind kind)
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        Assert.True(
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon(),
                new JpegBlob("sunset")
            ).Yield(new(travel.OwnerId, travel.TimelineId, kind, ""))
            ).Match(_ => false, _ => false, unacceptable => true, _ => false)
        );
    }

    [Fact]
    public async Task KeepsNothingOfAnUnacceptablePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            new JpegBlob("sunset")
        ).Pictured("Keeps nothing of an unacceptable post")
            .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Link, "not a link"));
        Assert.Equal(
            (0, 0),
            (
                await memory.Entities<Post>()
                    .All()
                    .CountAsync(),
                await memory.Entities<PostAttachment>()
                    .All()
                    .CountAsync()
            )
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnAttachmentToo()
    {
        Assert.True(
            (await new TimelinePosting(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 1.AtNoon(),
                new JpegBlob("sunset")
            ).Pictured("Is no such timeline for an attachment too")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Sunset"))
            ).Match(_ => false, noSuchTimeline => true, _ => false, _ => false)
        );
    }

    [Fact]
    public async Task IsStaleForAnAttachmentToo()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        Assert.True(
            (await new TimelinePosting(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () => 1.AtNoon(),
                new JpegBlob("sunset")
            ).Pictured("Is stale for an attachment too")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Sunset"))
            ).Match(_ => false, _ => false, _ => false, stale => true)
        );
    }

    [Fact]
    public async Task KeepsNoAttachmentWithoutTheCommit()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        await new TimelinePosting(
            new StaleAnsweringMemorizing(memory.Memorizing())
                .NewBranch(),
            () => 1.AtNoon(),
            new JpegBlob("sunset")
        ).Pictured("Keeps no attachment without the commit")
            .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Sunset"));
        Assert.Empty(
            await memory.Entities<PostAttachment>()
                .All()
                .ToListAsync()
        );
    }
}
