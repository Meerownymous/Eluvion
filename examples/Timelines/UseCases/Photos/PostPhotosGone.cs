using Apia;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Photos;

/// <summary>Every photo of the posts staged as deleted in the branch, its picture left alone.</summary>
public sealed class PostPhotosGone<TValue>(IBranch branch, Func<TValue, IReadOnlyCollection<Guid>> valueAsPostIds) : EffectEnvelope<TValue>(async value =>
{
    await foreach (var photo in
        branch.Aggregate(
            new PostPhotosQuery(
                valueAsPostIds(value)
            )
        )
    )
        await branch.Delete<PostPhoto>(photo.PhotoId);
});
