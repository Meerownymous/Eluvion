using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The post's photos staged in the branch, each at its position on the post.</summary>
public sealed class PostPhotosInBranch(IBranch branch) : EffectEnvelope<PicturedPost>(async post =>
{
    foreach (var (photoId, position) in post.PhotoIds.Select((photoId, position) => (photoId, position)))
        await branch.Save(
            new PostPhoto(photoId, post.Post.PostId, position)
        );
});
