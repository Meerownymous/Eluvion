using Apia;
using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Photos;

/// <summary>Every photo of the posts staged as deleted in the branch, its picture left alone.</summary>
public sealed class DeletedPostPhotos<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(
    new DeletedEntities<TValue, PostPhoto>(
        branch,
        value =>
            branch.Aggregate(
                new PostPhotosQuery(
                    valueAsPostIds(value)
                )
            ).Select(photo => photo.PhotoId)
    )
);
