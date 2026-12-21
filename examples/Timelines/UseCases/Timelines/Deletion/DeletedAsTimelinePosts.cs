using Apia;
using Apia.Memory.Branch;
using Eluvion.Craft;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The deleted timeline as its timeline posts, the id of every post in it read before anything is deleted.</summary>
public sealed class DeletedAsTimelinePosts(IBranch branch) : CraftEnvelope<Deleted, TimelinePosts>(async gone =>
    new TimelinePosts(
        gone.Id,
        await branch.Aggregate(
            new PostsByTimelineQuery(gone.Id)
        ).Select(post => post.PostId)
            .ToListAsync()
    )
);
