using Apia.StandIn;
using Apia;
using Apia.Memory.Blobs;
using Timelines.Tests.StandIn;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Timelines;
using Timelines.UseCases.Timelines.Deletion;
using Xunit;

namespace Timelines.Tests.UseCases;

public sealed class TimelineDeletionTests
{
    [Fact]
    public async Task ForgetsThePostsTagsAndPhotosWithTheTimeline()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var post = new Post(Guid.NewGuid(), travel.TimelineId, travel.OwnerId, PostKind.Photo, "Coast", Noon.On(1), 2);
        var memory = await (await (await (await new StandInMemory(TimelinesIds.Of).With(travel)).With(post)).With(new Tag(Guid.NewGuid(), post.PostId, travel.OwnerId, "sea"))).With(
            new AsBlob<Photo>(new Photo(post.PostId, 0, "image/jpeg"), new PictureOf("sunset")),
            new AsBlob<Photo>(new Photo(post.PostId, 1, "image/jpeg"), new PictureOf("beach"))
        );
        await new TimelineDeletion(new(travel.OwnerId, travel.TimelineId), memory.Branches().Branch()).Yield();
        Assert.Equal(
            (0, 0, 0, 0),
            (
                await memory.All<Timeline>().CountAsync(),
                await memory.All<Post>().CountAsync(),
                await memory.All<Tag>().CountAsync(),
                (await memory.Entity<AsBlob<Photo>>(PhotoAt.Id(post.PostId, 0))).Match(_ => 1, _ => 0)
                    + (await memory.Entity<AsBlob<Photo>>(PhotoAt.Id(post.PostId, 1))).Match(_ => 1, _ => 0)
            )
        );
    }

    [Fact]
    public async Task KeepsThePostsOfOtherTimelines()
    {
        var travel = new Timeline(Guid.NewGuid(), Guid.NewGuid(), "Travel");
        var recipes = new Timeline(Guid.NewGuid(), travel.OwnerId, "Recipes");
        var memory = await (await new StandInMemory(TimelinesIds.Of).With(travel, recipes)).With(
            new Post(Guid.NewGuid(), travel.TimelineId, travel.OwnerId, PostKind.Text, "Arrived", Noon.On(1)),
            new Post(Guid.NewGuid(), recipes.TimelineId, travel.OwnerId, PostKind.Text, "Two eggs", Noon.On(1))
        );
        await new TimelineDeletion(new(travel.OwnerId, travel.TimelineId), memory.Branches().Branch()).Yield();
        Assert.Equal(["Two eggs"], await memory.All<Post>().Select(post => post.Content).ToListAsync());
    }

    [Fact]
    public async Task IsNoSuchTimelineForAnUnknownTimeline()
        => Assert.True(
            (await new TimelineDeletion(new(Guid.NewGuid(), Guid.NewGuid()), new StandInMemory(TimelinesIds.Of).Branches().Branch()).Yield()).IsT1
        );
}
