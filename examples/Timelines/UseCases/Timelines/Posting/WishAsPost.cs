using Eluvion.Craft;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>Post that the wish asks for, with a new id and the current time at every yield.</summary>
public sealed class WishAsPost(Func<DateTime> now) : CraftEnvelope<TimelinePosting.Wish, Post>(wish =>
    new Post(Guid.NewGuid(), wish.TimelineId, wish.OwnerId, wish.Kind, wish.Content, now())
);
