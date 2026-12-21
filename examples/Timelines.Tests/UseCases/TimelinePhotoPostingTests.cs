using Eluvion.UseCase;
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
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            [
                new JpegBlob("sunset")
            ]
        ).Yield(new(travel.OwnerId, travel.TimelineId, "Sunset"))
        ).Match(
            post => post.PostId,
            _ => Guid.Empty,
            _ => Guid.Empty,
            _ => Guid.Empty
        );
        Assert.Equal(
            "sunset",
            await new StreamReader(
                await (await new PhotoByPost(memory.Recall())
                    .Pictured("Keeps the picture under the post")
                    .Yield(new(travel.OwnerId, postId, 0))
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
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            [
                new JpegBlob("sunset"),
                new JpegBlob("beach")
            ]
        ).Yield(new(travel.OwnerId, travel.TimelineId, "Coast"))
        ).Match(
            post => post.PostId,
            _ => Guid.Empty,
            _ => Guid.Empty,
            _ => Guid.Empty
        );
        Assert.Equal(
            "beach",
            await new StreamReader(
                await (await new PhotoByPost(memory.Recall())
                    .Pictured("Keeps every picture at its position")
                    .Yield(new(travel.OwnerId, postId, 1))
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
        var postId = (await new TimelinePhotoPosting(
            memory.Memorizing()
                .NewBranch(),
            () => 1.AtNoon(),
            [
                new JpegBlob("sunset"),
                new JpegBlob("beach"),
                new JpegBlob("dunes")
            ]
        ).Pictured("Places every picture in the post")
            .Yield(new(travel.OwnerId, travel.TimelineId, "Coast"))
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
        Assert.True(
            (await new TimelinePhotoPosting(
                memory.Memorizing()
                    .NewBranch(),
                () => 1.AtNoon(),
                []
            ).Pictured("Is unacceptable without a picture")
                .Yield(new(travel.OwnerId, travel.TimelineId, "Sunset"))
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
        Assert.True(
            (await new TimelinePhotoPosting(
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
            ).Pictured("Is unacceptable where one picture is no image")
                .Yield(new(travel.OwnerId, travel.TimelineId, "Notes"))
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
        await new TimelinePhotoPosting(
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
        ).Pictured("Keeps no photo where one picture is no image")
            .Yield(new(travel.OwnerId, travel.TimelineId, "Notes"));
        Assert.Empty(
            await memory.Entities<Timelines.UseCases.Posts.Post>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
    {
        Assert.True(
            (await new TimelinePhotoPosting(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch(),
                () => 1.AtNoon(),
                [
                    new JpegBlob("sunset")
                ]
            ).Pictured("Is no such timeline for an unknown timeline")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), "Sunset"))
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
            (await new TimelinePhotoPosting(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () => 1.AtNoon(),
                [
                    new JpegBlob("sunset")
                ]
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(travel.OwnerId, travel.TimelineId, "Sunset"))
            ).Match(
                _ => false,
                _ => false,
                _ => false,
                stale => true
            )
        );
    }
}
