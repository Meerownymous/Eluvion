using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Every post of the timeline staged as deleted in the branch.</summary>
public sealed class PostsGone(IBranch branch) : EffectEnvelope<TimelinePosts>(
    new EachGone<TimelinePosts, Post>(
        branch,
        gone => gone.PostIds.ToAsyncEnumerable()
    )
);
