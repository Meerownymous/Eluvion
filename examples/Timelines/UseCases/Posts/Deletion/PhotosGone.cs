using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The pictures of the post's photos staged as deleted in the branch, found through the post's photos.</summary>
public sealed class PhotosGone(IBranch branch) : EffectEnvelope<Deleted>(
    new QueriedGone<Deleted, PostPhoto, IBlob<Photo>>(
        branch,
        gone => new PostPhotosQuery([gone.Id]),
        photo => photo.PhotoId
    )
);
