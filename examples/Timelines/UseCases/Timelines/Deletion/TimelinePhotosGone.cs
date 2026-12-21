using Apia;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The pictures of the photos of the timeline's posts staged as deleted in the branch, found through those photos.</summary>
public sealed class TimelinePhotosGone(IBranch branch) : EffectEnvelope<TimelinePosts>(async gone =>
{
    await foreach (var photo in
        branch.Aggregate(
            new PostPhotosQuery(gone.PostIds)
        )
    )
        await branch.Delete<IBlob<Photo>>(photo.PhotoId);
});
