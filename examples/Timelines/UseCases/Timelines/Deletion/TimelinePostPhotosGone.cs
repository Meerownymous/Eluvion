using Apia;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Every photo of a post of the timeline staged as deleted in the branch, its picture left alone.</summary>
public sealed class TimelinePostPhotosGone(IBranch branch) : EffectEnvelope<TimelinePosts>(async gone =>
{
    await foreach (var photo in
        branch.Aggregate(
            new PostPhotosQuery(gone.PostIds)
        )
    )
        await branch.Delete<PostPhoto>(photo.PhotoId);
});
