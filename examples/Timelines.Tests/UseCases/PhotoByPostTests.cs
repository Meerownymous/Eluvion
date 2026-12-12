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
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Text, "Arrived", Noon.On(1));
        Assert.True(
            (await new PhotoByPost(new(post.OwnerId, post.PostId, 0), (await new StandInMemory(TimelinesIds.Of).With(post)).Recall()).Yield()).IsT1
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
        var post = new Post(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), PostKind.Photo, "Sunset", Noon.On(1), 1);
        var memory = await (await new StandInMemory(TimelinesIds.Of).With(post)).With(new AsBlob<Photo>(new Photo(post.PostId, 0, "image/jpeg"), new PictureOf("sunset")));
        Assert.True(
            (await new PhotoByPost(new(post.OwnerId, post.PostId, 1), memory.Recall()).Yield()).IsT1
        );
    }
}
