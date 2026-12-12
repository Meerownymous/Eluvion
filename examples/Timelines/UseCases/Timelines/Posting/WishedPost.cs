using Eluvion.Seed;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>The post the wish asks for, under an id of its own and posted at the moment of every yield.</summary>
public sealed class WishedPost(TimelinePosting.Wish wish, Func<DateTime> now) : SeedEnvelope<Post>(() =>
    Task.FromResult(
        new Post(Guid.NewGuid(), wish.TimelineId, wish.OwnerId, wish.Kind, wish.Content, now())
    )
);
