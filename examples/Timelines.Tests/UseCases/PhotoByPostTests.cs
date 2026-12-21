using Eluvion.Pictures;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Arrived")
        ).Plant(memory);
        using var picture = new Pictured("Is no such photo for a post without one");
        Assert.True(
            (await new PhotoByPost(new(travel.OwnerId, postId, 0), memory.Recall())
                .Yield()
            ).Match(
                _ => false,
                noSuchPhoto => true
            )
        );
    }

    [Fact]
    public async Task IsNoSuchPhotoForAnUnknownPost()
    {
        using var picture = new Pictured("Is no such photo for an unknown post");
        Assert.True(
            (await new PhotoByPost(
                new(Guid.NewGuid(), Guid.NewGuid(), 0),
                new StandInMemory(new BlueprintIdentity())
                    .Recall()
            ).Yield()
            ).Match(
                _ => false,
                noSuchPhoto => true
            )
        );
    }

    [Fact]
    public async Task IsNoSuchPhotoBeyondTheLastOne()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(
                postId,
                "Sunset",
                new BelongingPhoto(Guid.NewGuid(), 0, "sunset")
            )
        ).Plant(memory);
        using var picture = new Pictured("Is no such photo beyond the last one");
        Assert.True(
            (await new PhotoByPost(new(travel.OwnerId, postId, 1), memory.Recall())
                .Yield()
            ).Match(
                _ => false,
                noSuchPhoto => true
            )
        );
    }
}
