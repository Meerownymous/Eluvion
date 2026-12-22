using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Every photo of the post staged as deleted in the branch, its picture left alone.</summary>
public sealed class PostPhotosGone(IBranch branch) : EffectEnvelope<Deleted>(
    new QueriedGone<Deleted, PostPhoto, PostPhoto>(
        branch,
        gone => new PostPhotosQuery([gone.Id]),
        photo => photo.PhotoId
    )
);
