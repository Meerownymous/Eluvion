using Timelines.Tests.StandIn;
using Timelines.UseCases.Photos.ByPost;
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
            (await new PhotoByPost(new(post.OwnerId, post.PostId), (await new StandInMemory().With(post)).Recall()).Yield()).IsT1
        );
    }

    [Fact]
    public async Task IsNoSuchPhotoForAnUnknownPost()
        => Assert.True(
            (await new PhotoByPost(new(Guid.NewGuid(), Guid.NewGuid()), new StandInMemory().Recall()).Yield()).IsT1
        );
}
