using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The pictures of the photos of the timeline's posts staged as deleted in the branch, found through those photos.</summary>
public sealed class TimelinePhotosGone(IBranch branch) : EffectEnvelope<TimelinePosts>(
    new QueriedGone<TimelinePosts, PostPhoto, IBlob<Photo>>(
        branch,
        gone => new PostPhotosQuery(gone.PostIds),
        photo => photo.PhotoId
    )
);
