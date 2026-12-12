using Eluvion.Seed;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The photo post the wish asks for, its caption as content and holding the given number of photos, posted at the moment of every yield.</summary>
public sealed class WishedPhotoPost(TimelinePhotoPosting.Wish wish, Func<DateTime> now, int photos) : SeedEnvelope<Post>(() =>
    Task.FromResult(
        new Post(Guid.NewGuid(), wish.TimelineId, wish.OwnerId, PostKind.Photo, wish.Caption, now(), photos)
    )
);
