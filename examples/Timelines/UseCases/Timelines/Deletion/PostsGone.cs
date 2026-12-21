using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Every post of the timeline staged as deleted in the branch.</summary>
public sealed class PostsGone(IBranch branch) : EffectEnvelope<TimelinePosts>(async gone =>
{
    foreach (var postId in gone.PostIds)
        await branch.Delete<Post>(postId);
});
