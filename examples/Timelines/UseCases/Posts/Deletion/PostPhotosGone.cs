using Apia;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Photos.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Every photo of the post staged as deleted in the branch, its picture left alone.</summary>
public sealed class PostPhotosGone(IBranch branch) : EffectEnvelope<Deleted>(async gone =>
{
    await foreach (var photo in
        branch.Aggregate(
            new PostPhotosQuery([gone.Id])
        )
    )
        await branch.Delete<PostPhoto>(photo.PhotoId);
});
