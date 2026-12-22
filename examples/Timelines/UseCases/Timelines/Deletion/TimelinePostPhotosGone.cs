using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Every photo of a post of the timeline staged as deleted in the branch, its picture left alone.</summary>
public sealed class TimelinePostPhotosGone(IBranch branch) : EffectEnvelope<TimelinePosts>(
    new QueriedGone<TimelinePosts, PostPhoto, PostPhoto>(
        branch,
        gone => new PostPhotosQuery(gone.PostIds),
        photo => photo.PhotoId
    )
);
