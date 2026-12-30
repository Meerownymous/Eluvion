using Apia.Memory.Branch;
using Apia.Steps;
using Eluvion.Effect;
using Timelines.UseCases.Posts;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Effect that stages the deletion of every post in the timeline.</summary>
public sealed class DeletedPosts(IBranch branch) : EffectEnvelope<TimelinePosts>(
    new DeletedEntities<TimelinePosts, Post>(
        branch,
        gone => gone.PostIds.ToAsyncEnumerable()
    )
);
