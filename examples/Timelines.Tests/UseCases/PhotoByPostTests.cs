using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.Test.Shared.Seeding;
using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Photos.ByPost;
using Apia.Memory.Blobs;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class PhotoByPostTests
{
    [Fact]
    public async Task IsNoSuchPhotoForAPostWithoutOne()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Arrived")).Plant(memory);
        Assert.True(
            (await new PhotoByPost(new(travel.OwnerId, postId, 0), memory.Recall()).Yield()).IsT1
        );
    }

    [Fact]
    public async Task IsNoSuchPhotoForAnUnknownPost()
        => Assert.True(
            (await new PhotoByPost(new(Guid.NewGuid(), Guid.NewGuid(), 0), new StandInMemory(TimelinesIds.Of).Recall()).Yield()).IsT1
        );

    [Fact]
    public async Task IsNoSuchPhotoBeyondTheLastOne()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Sunset", new BelongingPhoto(Guid.NewGuid(), 0, "sunset"))).Plant(memory);
        Assert.True(
            (await new PhotoByPost(new(travel.OwnerId, postId, 1), memory.Recall()).Yield()).IsT1
        );
    }
}
