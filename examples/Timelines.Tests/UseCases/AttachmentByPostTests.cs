using Eluvion.UseCase;
using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Seeding;
using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Attachments.ByPost;
using Apia.Memory.Blobs;
using Timelines.UseCases.Attachments;
using Timelines.UseCases.Posts;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class AttachmentByPostTests
{
    [Fact]
    public async Task IsNoSuchAttachmentForAPostWithoutOne()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(travel, new BelongingPost(postId, "Arrived"))
            .Plant(memory);
        Assert.True(
            (await new AttachmentByPost(memory.Recall())
                .Pictured("Is no such attachment for a post without one")
                .Yield(new(travel.OwnerId, postId, 0))
            ).Match(_ => false, noSuchAttachment => true)
        );
    }

    [Fact]
    public async Task IsNoSuchAttachmentForAnUnknownPost()
    {
        Assert.True(
            (await new AttachmentByPost(
                new StandInMemory(new BlueprintIdentity())
                    .Recall()
            ).Pictured("Is no such attachment for an unknown post")
                .Yield(new(Guid.NewGuid(), Guid.NewGuid(), 0))
            ).Match(_ => false, noSuchAttachment => true)
        );
    }

    [Fact]
    public async Task IsNoSuchAttachmentBeyondTheLastOne()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var postId = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Seed<Timeline>(
            travel,
            new BelongingPost(postId, "Sunset", new BelongingAttachment(Guid.NewGuid(), 0, "sunset"))
        ).Plant(memory);
        Assert.True(
            (await new AttachmentByPost(memory.Recall())
                .Pictured("Is no such attachment beyond the last one")
                .Yield(new(travel.OwnerId, postId, 1))
            ).Match(_ => false, noSuchAttachment => true)
        );
    }
}
