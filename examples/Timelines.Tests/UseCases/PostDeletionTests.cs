using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.Test.Shared.Seeding;
using Apia.StandIn;
using Apia;
using Timelines.Tests.StandIn;
using Apia.Memory.Blobs;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.Deletion;
using Timelines.UseCases.Tags;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class PostDeletionTests
{
    [Fact]
    public async Task ForgetsTheTagsWithThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Arrived", new BelongingTags("travel"))).Plant(memory);
        await new PostDeletion(new(travel.OwnerId, postId), memory.Branches().Branch()).Yield();
        Assert.Empty(await memory.All<Tag>().ToListAsync());
    }

    [Fact]
    public async Task ForgetsEveryPhotoWithThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var sunset = Guid.NewGuid();
        var beach = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Coast", new BelongingPhoto(sunset, 0, "sunset"), new BelongingPhoto(beach, 1, "beach"))
        ).Plant(memory);
        await new PostDeletion(new(travel.OwnerId, postId), memory.Branches().Branch()).Yield();
        Assert.Equal(
            0,
            await memory.All<PostPhoto>().CountAsync()
                + (await memory.Entity<AsBlob<Photo>>(sunset)).Match(_ => 1, _ => 0)
                + (await memory.Entity<AsBlob<Photo>>(beach)).Match(_ => 1, _ => 0)
        );
    }

    [Fact]
    public async Task NamesTheDeletedPost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Arrived")).Plant(memory);
        Assert.Equal(
            postId,
            (await new PostDeletion(new(travel.OwnerId, postId), memory.Branches().Branch()).Yield()).AsT0.Id
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
        => Assert.True(
            (await new PostDeletion(new(Guid.NewGuid(), Guid.NewGuid()), new StandInMemory(TimelinesIds.Of).Branches().Branch()).Yield()).IsT1
        );
}
