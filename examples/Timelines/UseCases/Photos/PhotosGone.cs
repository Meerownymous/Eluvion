using Apia;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Photos;

/// <summary>The pictures of the posts' photos staged as deleted in the branch, found through the posts' photos.</summary>
public sealed class PhotosGone<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(async value =>
{
    await foreach (var photo in
        branch.Aggregate(
            new PostPhotosQuery(
                valueAsPostIds(value)
            )
        )
    )
        await branch.Delete<IBlob<Photo>>(photo.PhotoId);
});
