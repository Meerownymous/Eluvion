using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.ByOwnerAndTag;
using Timelines.UseCases.Tags;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class PostsByOwnerAndTagTests
{
    [Fact]
    public async Task FindsTheTaggedPostsAcrossTimelines()
    {
        var owner = Guid.NewGuid();
        var vienna = new Post(Guid.NewGuid(), Guid.NewGuid(), owner, PostKind.Place, "Vienna", Noon.On(1));
        var schnitzel = new Post(Guid.NewGuid(), Guid.NewGuid(), owner, PostKind.Text, "Schnitzel", Noon.On(2));
        var garden = new Post(Guid.NewGuid(), Guid.NewGuid(), owner, PostKind.Text, "Garden", Noon.On(3));
        var memory = await (await new StandInMemory(TimelinesIds.Of).With(vienna, schnitzel, garden)).With(
            new Tag(Guid.NewGuid(), vienna.PostId, owner, "austria"),
            new Tag(Guid.NewGuid(), schnitzel.PostId, owner, "austria"),
            new Tag(Guid.NewGuid(), garden.PostId, owner, "home")
        );
        Assert.Equal(
            ["Schnitzel", "Vienna"],
            (await new PostsByOwnerAndTag(new(owner, "austria"), memory.Recall()).Yield()).Select(listed => listed.Post.Content)
        );
    }
}
