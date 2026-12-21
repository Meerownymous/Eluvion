using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Seeding;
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
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(
                postId,
                "Arrived",
                new BelongingTags("travel")
            )
        ).Plant(memory);
        using var picture = new Pictured("Forgets the tags with the post");
        await new PostDeletion(
            new(travel.OwnerId, postId),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Empty(
            await memory.Entities<Tag>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task ForgetsEveryPhotoWithThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var sunset = Guid.NewGuid();
        var beach = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(
                postId,
                "Coast",
                new BelongingPhoto(sunset, 0, "sunset"),
                new BelongingPhoto(beach, 1, "beach")
            )
        ).Plant(memory);
        using var picture = new Pictured("Forgets every photo with the post");
        await new PostDeletion(
            new(travel.OwnerId, postId),
            memory.Memorizing()
                .NewBranch()
        ).Yield();
        Assert.Equal(
            0,
            await memory.Entities<PostPhoto>()
                .All()
                .CountAsync()
                + (
                    await memory.Entities<IBlob<Photo>>()
                        .Entity(sunset)
                ).Match(_ => 1, _ => 0)
                + (
                    await memory.Entities<IBlob<Photo>>()
                        .Entity(beach)
                ).Match(_ => 1, _ => 0)
        );
    }

    [Fact]
    public async Task NamesTheDeletedPost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Arrived")
        ).Plant(memory);
        using var picture = new Pictured("Names the deleted post");
        Assert.Equal(
            postId,
            (await new PostDeletion(
                new(travel.OwnerId, postId),
                memory.Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                deleted => deleted.Id,
                _ => Guid.Empty,
                _ => Guid.Empty
            )
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
    {
        using var picture = new Pictured("Is no such post for an unknown post");
        Assert.True(
            (await new PostDeletion(
                new(Guid.NewGuid(), Guid.NewGuid()),
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                noSuchPost => true,
                _ => false
            )
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Arrived")
        ).Plant(memory);
        using var picture = new Pictured("Is stale where the commit is stale");
        Assert.True(
            (await new PostDeletion(
                new(travel.OwnerId, postId),
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Yield()
            ).Match(
                _ => false,
                _ => false,
                stale => true
            )
        );
    }
}
