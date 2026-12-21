using Eluvion.Pictures;
using Apia.Test.Shared.Seeding;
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
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var post = (await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Sunset"),
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(1),
            [
                Jpeg.Of("sunset")
            ]
        )
            .Yield()
        ).AsT0;
        using var picture = new Pictured("Keeps the picture under the post");
        Assert.Equal(
            "sunset",
            await new StreamReader(
                await (await new PhotoByPost(new(travel.OwnerId, post.PostId, 0), memory.Recall())
                    .Yield()
                ).AsT0
                    .Stream()
            )
                .ReadToEndAsync()
        );
    }

    [Fact]
    public async Task KeepsEveryPictureAtItsPosition()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel)
            .Plant(memory);
        var post = (await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Coast"),
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(1),
            [
                Jpeg.Of("sunset"),
                Jpeg.Of("beach")
            ]
        )
            .Yield()
        ).AsT0;
        using var picture = new Pictured("Keeps every picture at its position");
        Assert.Equal(
            "beach",
            await new StreamReader(
                await (await new PhotoByPost(new(travel.OwnerId, post.PostId, 1), memory.Recall())
                    .Yield()
                ).AsT0
                    .Stream()
            )
                .ReadToEndAsync()
        );
    }

    [Fact]
    public async Task PlacesEveryPictureInThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Places every picture in the post");
        var post = (await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Coast"),
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(1),
            [
                Jpeg.Of("sunset"),
                Jpeg.Of("beach"),
                Jpeg.Of("dunes")
            ]
        )
            .Yield()
        ).AsT0;
        Assert.Equal(
            [(post.PostId, 0), (post.PostId, 1), (post.PostId, 2)],
            await memory.All<PostPhoto>()
                .Select(photo => (photo.PostId, photo.Position))
                .OrderBy(place => place.Position)
                .ToListAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableWithoutAPicture()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Is unacceptable without a picture");
        Assert.True(
            (await new TimelinePhotoPosting(
                new(travel.OwnerId, travel.TimelineId, "Sunset"),
                memory.Memorizing()
                    .NewBranch(),
                () => Noon.On(1),
                []
            )
                .Yield()
            ).IsT2
        );
    }

    [Fact]
    public async Task IsUnacceptableWhereOnePictureIsNoImage()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Is unacceptable where one picture is no image");
        Assert.True(
            (await new TimelinePhotoPosting(
                new(travel.OwnerId, travel.TimelineId, "Notes"),
                memory.Memorizing()
                    .NewBranch(),
                () => Noon.On(1),
                [
                    Jpeg.Of("sunset"),
                    new AsBlob<string>(
                        "text/plain",
                        new PictureOf("notes")
                    )
                ]
            )
                .Yield()
            ).IsT2
        );
    }

    [Fact]
    public async Task KeepsNoPhotoWhereOnePictureIsNoImage()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Keeps no photo where one picture is no image");
        await new TimelinePhotoPosting(
            new(travel.OwnerId, travel.TimelineId, "Notes"),
            memory.Memorizing()
                .NewBranch(),
            () => Noon.On(1),
            [
                Jpeg.Of("sunset"),
                new AsBlob<string>(
                    "text/plain",
                    new PictureOf("notes")
                )
            ]
        )
            .Yield();
        Assert.Empty(
            await memory.All<Timelines.UseCases.Posts.Post>()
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
                new StandInMemory(TimelinesIds.Of)
                    .Memorizing()
                    .NewBranch(),
                () => Noon.On(1),
                [
                    Jpeg.Of("sunset")
                ]
            )
                .Yield()
            ).IsT1
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel)
            .Plant(memory);
        using var picture = new Pictured("Is stale where the commit is stale");
        Assert.True(
            (await new TimelinePhotoPosting(
                new(travel.OwnerId, travel.TimelineId, "Sunset"),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch(),
                () => Noon.On(1),
                [
                    Jpeg.Of("sunset")
                ]
            )
                .Yield()
            ).IsT3
        );
    }
}
