using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.Test.Shared.Seeding;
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
        var memory = new StandInMemory(TimelinesIds.Of);
        await new Scenario(
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Travel"),
                new BelongingPost(
                    Noon.On(1),
                    "Vienna",
                    new BelongingTags("austria")
                )
            ),
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Recipes"),
                new BelongingPost(
                    Noon.On(2),
                    "Schnitzel",
                    new BelongingTags("austria")
                ),
                new BelongingPost(
                    Noon.On(3),
                    "Garden",
                    new BelongingTags("home")
                )
            )
        )
            .Plant(memory);
        using var picture = new Pictured("Finds the tagged posts across timelines");
        Assert.Equal(
            ["Schnitzel", "Vienna"],
            (await new PostsByOwnerAndTag(new(owner, "austria"), memory.Recall())
                .Yield()
            )
                .Select(listed => listed.Post.Content)
        );
    }
}
