using Apia;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Photos;

/// <summary>The pictures of the posts' photos staged as deleted in the branch, found through the posts' photos.</summary>
public sealed class DeletedPictures<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(
    new DeletedEntities<TValue, IBlob<Photo>>(
        branch,
        value =>
            branch.Aggregate(
                new PostPhotosQuery(
                    valueAsPostIds(value)
                )
            ).Select(photo => photo.PhotoId)
    )
);
