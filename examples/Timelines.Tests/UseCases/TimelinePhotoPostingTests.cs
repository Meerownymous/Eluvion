using Eluvion.Pictures;
using Apia.StandIn.Seeding;
using Apia;
using Apia.Memory.Blobs;
using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.ByPost;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.PhotoPosting;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class TimelinePhotoPostingTests
{
    [Fact]
    public async Task KeepsThePictureUnderThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Sunset"),
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            [
                new JpegBlob("sunset")
            ]
        ).Yield()
        ).Match(
            post => post.PostId,
            _ => Guid.Empty,
            _ => Guid.Empty,
            _ => Guid.Empty
        );
        using var picture = new Pictured("Keeps the picture under the post");
        Assert.Equal(
            "sunset",
            await new StreamReader(
                await (await new PhotoByPost(new(travel.OwnerId, postId, 0), memory.Recall())
                    .Yield()
                ).Match(
                    photo => photo.Stream(),
                    _ => Task.FromResult(Stream.Null)
                )
            ).ReadToEndAsync()
        );
    }

    [Fact]
    public async Task KeepsEveryPictureAtItsPosition()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var postId = (await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Coast"),
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            [
                new JpegBlob("sunset"),
                new JpegBlob("beach")
            ]
        ).Yield()
        ).Match(
            post => post.PostId,
            _ => Guid.Empty,
            _ => Guid.Empty,
            _ => Guid.Empty
        );
        using var picture = new Pictured("Keeps every picture at its position");
        Assert.Equal(
            "beach",
            await new StreamReader(
                await (await new PhotoByPost(new(travel.OwnerId, postId, 1), memory.Recall())
                    .Yield()
                ).Match(
                    photo => photo.Stream(),
                    _ => Task.FromResult(Stream.Null)
                )
            ).ReadToEndAsync()
        );
    }

    [Fact]
    public async Task PlacesEveryPictureInThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Places every picture in the post");
        var postId = (await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Coast"),
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            [
                new JpegBlob("sunset"),
                new JpegBlob("beach"),
                new JpegBlob("dunes")
            ]
        ).Yield()
        ).Match(
            post => post.PostId,
            _ => Guid.Empty,
            _ => Guid.Empty,
            _ => Guid.Empty
        );
        Assert.Equal(
            [(postId, 0), (postId, 1), (postId, 2)],
            await memory.Entities<PostPhoto>()
                .All()
                .Select(photo => (photo.PostId, photo.Position))
                .OrderBy(place => place.Position)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWithoutAPicture()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Is unacceptable without a picture");
        Assert.True(
            (await new TimelinePhotoPosting(
                new(travel.OwnerId, travel.TimelineId, "Sunset"),
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon(),
                []
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsUnacceptableWhereOnePictureIsNoImage()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Is unacceptable where one picture is no image");
        Assert.True(
            (await new TimelinePhotoPosting(
                new(travel.OwnerId, travel.TimelineId, "Notes"),
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon(),
                [
                    new JpegBlob("sunset"),
                    new AsBlob<string>(
                        "text/plain",
                        new TextContent("notes")
                    )
                ]
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                unacceptable => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task KeepsNoPhotoWhereOnePictureIsNoImage()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Keeps no photo where one picture is no image");
        await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Notes"),
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            [
                new JpegBlob("sunset"),
                new AsBlob<string>(
                    "text/plain",
                    new TextContent("notes")
                )
            ]
        ).Yield();
        Assert.Empty(
            await memory.Entities<Timelines.UseCases.Posts.Post>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
    {
        using var picture = new Pictured("Is no such timeline for an unknown timeline");
        Assert.True(
            (await new TimelinePhotoPosting(
                new(Guid.NewGuid(), Guid.NewGuid(), "Sunset"),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 1.AtNoon(),
                [
                    new JpegBlob("sunset")
                ]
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
            (await new TimelinePhotoPosting(
                new(travel.OwnerId, travel.TimelineId, "Sunset"),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () => 1.AtNoon(),
                [
                    new JpegBlob("sunset")
                ]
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
