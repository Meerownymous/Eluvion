using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>The post staged as deleted in the branch.</summary>
public sealed class DeletedPost(IBranch branch) : EffectEnvelope<Deleted>(gone =>
    branch.Delete<Post>(gone.Id)
);
