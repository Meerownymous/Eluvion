using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Every post of the timeline staged as deleted in the branch.</summary>
public sealed class DeletedPosts(IBranch branch) : EffectEnvelope<TimelinePosts>(
    new DeletedEntities<TimelinePosts, Post>(
        branch,
        gone => gone.PostIds.ToAsyncEnumerable()
    )
);
