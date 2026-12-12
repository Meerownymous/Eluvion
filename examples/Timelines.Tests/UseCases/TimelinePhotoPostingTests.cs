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
        var memory = await new StandInMemory(TimelinesIds.Of).With(travel);
        var post = (await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Sunset"), memory.Branches().Branch(), () => Noon.On(1), [Jpeg.Of("sunset")]).Yield()).AsT0;
        Assert.Equal(
            "sunset",
            await new StreamReader(await (await new PhotoByPost(new(travel.OwnerId, post.PostId, 0), memory.Recall()).Yield()).AsT0.Stream()).ReadToEndAsync()
        );
    }

    [Fact]
    public async Task KeepsEveryPictureAtItsPosition()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = await new StandInMemory(TimelinesIds.Of).With(travel);
        var post = (await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Coast"), memory.Branches().Branch(), () => Noon.On(1), [Jpeg.Of("sunset"), Jpeg.Of("beach")]).Yield()).AsT0;
        Assert.Equal(
            "beach",
            await new StreamReader(await (await new PhotoByPost(new(travel.OwnerId, post.PostId, 1), memory.Recall()).Yield()).AsT0.Stream()).ReadToEndAsync()
        );
    }

    [Fact]
    public async Task CountsThePhotosOfThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = await new StandInMemory(TimelinesIds.Of).With(travel);
        Assert.Equal(
            3,
            (await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Coast"), memory.Branches().Branch(), () => Noon.On(1), [Jpeg.Of("sunset"), Jpeg.Of("beach"), Jpeg.Of("dunes")]).Yield()).AsT0.Photos
        );
    }

    [Fact]
    public async Task IsUnacceptableWithoutAPicture()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.True(
            (await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Sunset"), (await new StandInMemory(TimelinesIds.Of).With(travel)).Branches().Branch(), () => Noon.On(1), []).Yield()).IsT2
        );
    }

    [Fact]
    public async Task IsUnacceptableWhereOnePictureIsNoImage()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.True(
            (await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Notes"), (await new StandInMemory(TimelinesIds.Of).With(travel)).Branches().Branch(), () => Noon.On(1), [Jpeg.Of("sunset"), new AsBlob<string>("text/plain", new PictureOf("notes"))]).Yield()).IsT2
        );
    }

    [Fact]
    public async Task KeepsNoPhotoWhereOnePictureIsNoImage()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var memory = await new StandInMemory(TimelinesIds.Of).With(travel);
        await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Notes"), memory.Branches().Branch(), () => Noon.On(1), [Jpeg.Of("sunset"), new AsBlob<string>("text/plain", new PictureOf("notes"))]).Yield();
        Assert.Empty(await memory.All<Timelines.UseCases.Posts.Post>().ToListAsync());
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
        => Assert.True(
            (await new TimelinePhotoPosting(new(Guid.NewGuid(), Guid.NewGuid(), "Sunset"), new StandInMemory(TimelinesIds.Of).Branches().Branch(), () => Noon.On(1), [Jpeg.Of("sunset")]).Yield()).IsT1
        );
}
