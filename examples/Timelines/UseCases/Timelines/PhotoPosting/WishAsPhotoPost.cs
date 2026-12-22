using Eluvion.Craft;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The photo post the wish asks for, its caption as content, posted at the moment of every yield.</summary>
public sealed class WishAsPhotoPost(Func<DateTime> now) : CraftEnvelope<TimelinePhotoPosting.Wish, Post>(wish =>
    new Post(Guid.NewGuid(), wish.TimelineId, wish.OwnerId, PostKind.Photo, wish.Caption, now())
);
