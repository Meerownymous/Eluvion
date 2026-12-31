using Eluvion.UseCase;
using Eluvion.Pictures;
using Apia.StandIn.Planting;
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
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(1)
                    .Value()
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
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            new JanuaryNoon(3)
                .Value(),
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(3)
                        .Value()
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
                () =>
                    new JanuaryNoon(1)
                        .Value()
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
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            "A link needs a web address, and \"not a link\" is none.",
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(1)
                        .Value()
            ).Pictured("Is unacceptable for a link that is no web address")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Link, "not a link"))
            ).Match(_ => "", _ => "", unacceptable => $"{unacceptable.Content()}", _ => "")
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
                () =>
                    new JanuaryNoon(1)
                        .Value()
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
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        Assert.True(
            (await new TimelinePosting(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () =>
                    new JanuaryNoon(1)
                        .Value()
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
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(1)
                    .Value(),
            new JpegBlob("sunset")
        ).Yield(new(travel.OwnerId, travel.TimelineId, kind, content))
        ).Match(post => post.PostId, _ => Guid.Empty, _ => Guid.Empty, _ => Guid.Empty);
        var attachment = await new AttachmentByPost(memory.Recall())
            .Yield(new(travel.OwnerId, postId, 0));
        Assert.Equal(
            "sunset",
            new AsText(
                await attachment.Match(found => found.Stream(), _ => Task.FromResult(Stream.Null))
            ).Str()
        );
    }

    [Fact]
    public async Task KeepsEveryAttachmentAtItsPosition()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(1)
                    .Value(),
            new JpegBlob("sunset"),
            new JpegBlob("beach")
        ).Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Coast"))
        ).Match(post => post.PostId, _ => Guid.Empty, _ => Guid.Empty, _ => Guid.Empty);
        var attachment = await new AttachmentByPost(memory.Recall())
            .Pictured("Keeps every attachment at its position")
            .Yield(new(travel.OwnerId, postId, 1));
        Assert.Equal(
            "beach",
            new AsText(
                await attachment.Match(found => found.Stream(), _ => Task.FromResult(Stream.Null))
            ).Str()
        );
    }

    [Fact]
    public async Task PlacesEveryAttachmentInThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(1)
                    .Value(),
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
    [InlineData("video/mp4", AttachmentKind.File)]
    public async Task TellsAPhotoFromAFile(string mediaType, AttachmentKind kind)
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(1)
                    .Value(),
            new AsBlob<string>(mediaType, new TextContent("coast"))
        ).Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, "Coast"))
        ).Match(post => post.PostId, _ => Guid.Empty, _ => Guid.Empty, _ => Guid.Empty);
        Assert.Equal(
            [(kind, mediaType)],
            (await new AttachmentByPost(memory.Recall())
                .Yield(new(travel.OwnerId, postId, 0))
            ).Match<(AttachmentKind, string)[]>(
                attachment => [(attachment.Details().Kind, attachment.Details().MediaType)],
                _ => []
            )
        );
    }

    [Fact]
    public async Task IsUnacceptableForAnEmptyTextAlone()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            "A text needs some words or an attachment.",
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(1)
                        .Value()
            ).Pictured("Is unacceptable for an empty text alone")
                .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Text, " "))
            ).Match(_ => "", _ => "", unacceptable => $"{unacceptable.Content()}", _ => "")
        );
    }

    [Theory]
    [InlineData(PostKind.Place, "A place needs some words.")]
    [InlineData(PostKind.Link, "A link needs a web address, and \"\" is none.")]
    public async Task NeedsItsContentBesideAnAttachment(PostKind kind, string reason)
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        Assert.Equal(
            reason,
            (await new TimelinePosting(
                memory.Memorizing()
                    .NewBranch(),
                () =>
                    new JanuaryNoon(1)
                        .Value(),
                new JpegBlob("sunset")
            ).Yield(new(travel.OwnerId, travel.TimelineId, kind, ""))
            ).Match(_ => "", _ => "", unacceptable => $"{unacceptable.Content()}", _ => "")
        );
    }

    [Fact]
    public async Task KeepsNothingOfAnUnacceptablePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel)
            .Plant(memory);
        await new TimelinePosting(
            memory.Memorizing()
                .NewBranch(),
            () =>
                new JanuaryNoon(1)
                    .Value(),
            new JpegBlob("sunset")
        ).Pictured("Keeps nothing of an unacceptable post")
            .Yield(new(travel.OwnerId, travel.TimelineId, PostKind.Link, "not a link"));
        var postCount = await memory.Entities<Post>()
            .All()
            .CountAsync();
        Assert.Equal(
            (0, 0),
            (
                postCount,
                await memory.Entities<PostAttachment>()
                    .All()
                    .CountAsync()
            )
        );
    }
}
