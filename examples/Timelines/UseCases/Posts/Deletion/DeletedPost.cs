using Apia.Memory.Branch;
using Eluvion.Effect;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Effect that stages the deletion of the post.</summary>
public sealed class DeletedPost(IBranch branch) : EffectEnvelope<Deleted>(gone =>
    branch.Delete<Post>(gone.Id)
);
