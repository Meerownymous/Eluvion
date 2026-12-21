using Apia;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The pictures of the post's photos staged as deleted in the branch, found through the post's photos.</summary>
public sealed class PhotosGone(IBranch branch) : EffectEnvelope<Deleted>(async gone =>
{
    await foreach (var photo in
        branch.Aggregate(
            new PostPhotosQuery([gone.Id])
        )
    )
        await branch.Delete<IBlob<Photo>>(photo.PhotoId);
});
