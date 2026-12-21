using Apia;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Posts.Deletion;

/// <summary>Every tag on the post staged as deleted in the branch.</summary>
public sealed class TagsGone(IBranch branch) : EffectEnvelope<Deleted>(async gone =>
{
    await foreach (var tag in
        branch.Aggregate(
            new TagsByPostsQuery([gone.Id])
        )
    )
        await branch.Delete<Tag>(tag.TagId);
});
