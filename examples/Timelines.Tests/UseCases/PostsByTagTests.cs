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

public sealed class PostsByTagTests
{
    [Fact]
    public async Task FindsTheTaggedPostsAcrossTimelines()
    {
        var owner = Guid.NewGuid();
        var memory = new StandInMemory(new BlueprintIdentity());
        await new Scenario(
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Travel"),
                new BelongingPost(
                    1.AtNoon(),
                    "Vienna",
                    new BelongingTags("austria")
                )
            ),
            new Seed<Timeline>(
                new Timeline(Guid.NewGuid(), owner, "Recipes"),
                new BelongingPost(
                    2.AtNoon(),
                    "Schnitzel",
                    new BelongingTags("austria")
                ),
                new BelongingPost(
                    3.AtNoon(),
                    "Garden",
                    new BelongingTags("home")
                )
            )
        ).Plant(memory);
        using var picture = new Pictured("Finds the tagged posts across timelines");
        Assert.Equal(
            ["Schnitzel", "Vienna"],
            (await new PostsByTag(new(owner, "austria"), memory.Recall())
                .Yield()
            ).Select(listed => listed.Post.Content)
        );
    }
}
