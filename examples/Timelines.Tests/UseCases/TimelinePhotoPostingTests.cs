using Timelines.Tests.StandIn;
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
        var memory = await new StandInMemory().With(travel);
        var post = (await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Sunset", "image/jpeg"), memory.Branches().Branch(), () => Noon.On(1), new PictureOf("sunset")).Yield()).AsT0;
        Assert.Equal(
            "sunset",
            await new StreamReader(await (await new PhotoByPost(new(travel.OwnerId, post.PostId), memory.Recall()).Yield()).AsT0.Stream()).ReadToEndAsync()
        );
    }

    [Fact]
    public async Task IsUnacceptableForRawDataThatIsNoImage()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        Assert.True(
            (await new TimelinePhotoPosting(new(travel.OwnerId, travel.TimelineId, "Notes", "text/plain"), (await new StandInMemory().With(travel)).Branches().Branch(), () => Noon.On(1), new PictureOf("notes")).Yield()).IsT2
        );
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
        => Assert.True(
            (await new TimelinePhotoPosting(new(Guid.NewGuid(), Guid.NewGuid(), "Sunset", "image/jpeg"), new StandInMemory().Branches().Branch(), () => Noon.On(1), new PictureOf("sunset")).Yield()).IsT1
        );
}
