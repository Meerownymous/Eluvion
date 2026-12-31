using Eluvion.UseCase;
using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Planting;
using Apia.StandIn;
using Apia;
using Timelines.Tests.StandIn;
using Apia.Memory.Blobs;
using Timelines.UseCases.Attachments;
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
        await new PlantableEntity<Timeline>(
            travel,
            new BelongingPost(postId, "Arrived", new BelongingTags("travel"))
        ).Plant(memory);
        await new PostDeletion(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Forgets the tags with the post")
            .Yield(new(travel.OwnerId, postId));
        Assert.Empty(
            await memory.Entities<Tag>()
                .All()
                .ToListAsync()
        );
    }

    [Fact]
    public async Task ForgetsEveryAttachmentWithThePost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var sunset = Guid.NewGuid();
        var beach = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(
            travel,
            new BelongingPost(postId, "Coast", new BelongingAttachment(sunset, 0, "sunset"), new BelongingAttachment(beach, 1, "beach"))
        ).Plant(memory);
        await new PostDeletion(
            memory.Memorizing()
                .NewBranch()
        ).Pictured("Forgets every attachment with the post")
            .Yield(new(travel.OwnerId, postId));
        var attachmentCount = await memory.Entities<PostAttachment>()
            .All()
            .CountAsync();
        var sunsetBlob = await memory.Entities<IBlob<Attachment>>()
            .Entity(sunset);
        var beachBlob = await memory.Entities<IBlob<Attachment>>()
            .Entity(beach);
        Assert.Equal(
            (0, 0, 0),
            (attachmentCount, sunsetBlob.Match(_ => 1, _ => 0), beachBlob.Match(_ => 1, _ => 0))
        );
    }

    [Fact]
    public async Task NamesTheDeletedPost()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel, new BelongingPost(postId, "Arrived"))
            .Plant(memory);
        Assert.Equal(
            postId,
            (await new PostDeletion(
                memory.Memorizing()
                    .NewBranch()
            ).Pictured("Names the deleted post")
                .Yield(new(travel.OwnerId, postId))
            ).Match(deleted => deleted.Id, _ => Guid.Empty, _ => Guid.Empty)
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
    {
        Assert.True(
            (await new PostDeletion(
                new StandInMemory(new BlueprintIdentity())
                    .Memorizing()
                    .NewBranch()
            ).Pictured("Is no such post for an unknown post")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid()))
            ).Match(_ => false, noSuchPost => true, _ => false)
        );
    }

    [Fact]
    public async Task IsStaleWhereTheCommitIsStale()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new PlantableEntity<Timeline>(travel, new BelongingPost(postId, "Arrived"))
            .Plant(memory);
        Assert.True(
            (await new PostDeletion(
                new StaleAnsweringMemorizing(memory.Memorizing())
                    .NewBranch()
            ).Pictured("Is stale where the commit is stale")
                .Yield(new(travel.OwnerId, postId))
            ).Match(_ => false, _ => false, stale => true)
        );
    }
}
