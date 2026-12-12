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
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived", Noon.On(1));
        var memory = await (await new StandInMemory(TimelinesIds.Of).With(post)).With(new Tag(Guid.NewGuid(), post.PostId, post.OwnerId, "travel"));
        await new PostDeletion(new(post.OwnerId, post.PostId), memory.Branches().Branch()).Yield();
        Assert.Empty(await memory.All<Tag>().ToListAsync());
    }

    [Fact]
    public async Task ForgetsEveryPhotoWithThePost()
    {
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Photo, "Coast", Noon.On(1), 2);
        var memory = await (await new StandInMemory(TimelinesIds.Of).With(post)).With(
            new AsBlob<Photo>(new Photo(post.PostId, 0, "image/jpeg"), new PictureOf("sunset")),
            new AsBlob<Photo>(new Photo(post.PostId, 1, "image/jpeg"), new PictureOf("beach"))
        );
        await new PostDeletion(new(post.OwnerId, post.PostId), memory.Branches().Branch()).Yield();
        Assert.Equal(
            0,
            (await memory.Entity<AsBlob<Photo>>(PhotoAt.Id(post.PostId, 0))).Match(_ => 1, _ => 0)
                + (await memory.Entity<AsBlob<Photo>>(PhotoAt.Id(post.PostId, 1))).Match(_ => 1, _ => 0)
        );
    }

    [Fact]
    public async Task NamesTheDeletedPost()
    {
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived", Noon.On(1));
        Assert.Equal(
            post.PostId,
            (await new PostDeletion(new(post.OwnerId, post.PostId), (await new StandInMemory(TimelinesIds.Of).With(post)).Branches().Branch()).Yield()).AsT0.Id
        );
    }

    [Fact]
    public async Task IsNoSuchPostForAnUnknownPost()
        => Assert.True(
            (await new PostDeletion(new(Guid.NewGuid(), Guid.NewGuid()), new StandInMemory(TimelinesIds.Of).Branches().Branch()).Yield()).IsT1
        );
}
