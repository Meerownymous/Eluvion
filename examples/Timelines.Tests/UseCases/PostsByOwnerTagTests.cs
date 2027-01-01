using Eluvion.UseCase;
using Eluvion.Pictures;
using Timelines.UseCases.Timelines;
using Timelines.Tests.Scenarios;
using Apia.StandIn.Planting;
using Apia.StandIn;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.ByOwnerTag;
using Timelines.UseCases.Tags;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class PostsByTagTests
{
    [Fact]
    public async Task FindsTheTaggedPostsAcrossTimelines()
    {
        var owner = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new PlantableEntity<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Travel"),
                new BelongingPost(
                    new JanuaryNoon(1)
                        .Value(),
                    "Vienna",
                    new BelongingTags("austria")
                )
            ),
            new PlantableEntity<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Recipes"),
                new BelongingPost(
                    new JanuaryNoon(2)
                        .Value(),
                    "Schnitzel",
                    new BelongingTags("austria")
                ),
                new BelongingPost(
                    new JanuaryNoon(3)
                        .Value(),
                    "Garden",
                    new BelongingTags("home")
                )
            )
        ).Plant(memory);
        Assert.Equal(
            ["Schnitzel", "Vienna"],
            (await new PostsByOwnerTag(memory.Recall())
                .Pictured("Finds the tagged posts across timelines")
                .Yield(new(owner, "austria"))
            ).Select(listed => listed.Post.Content)
        );
    }
}
