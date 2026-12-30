using Apia;
using Apia.Memory.Branch;
using Eluvion.Craft;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>Timeline to delete with the ids of all its posts, which are read before anything is deleted.</summary>
public sealed class DeletedAsTimelinePosts(IBranch branch) : CraftEnvelope<Deleted, TimelinePosts>(async gone =>
    new TimelinePosts(
        gone.Id,
        await branch.Aggregate(new PostsByTimelineQuery(gone.Id))
            .Select(post => post.PostId)
            .ToListAsync()
    )
);
