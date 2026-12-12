using Apia;
using Apia.Memory;
using Apia.Memory.Blobs;
using Apia.Memory.Branch;
using Eluvion.Effect;
using Timelines.UseCases.Photos;
using Timelines.UseCases.Posts;
using Timelines.UseCases.Posts.SharedQueries;
using Timelines.UseCases.Tags;
using Timelines.UseCases.Tags.SharedQueries;

namespace Timelines.UseCases.Timelines.Deletion;

/// <summary>The timeline staged as deleted in the branch, with every post in it, their tags and their photos.</summary>
public sealed class TimelineGone(IBranch branch) : EffectEnvelope<Deleted>(async gone =>
{
    await branch.Delete<Timeline>(gone.Id);
    await PostsGone(
        branch,
        await PostIds(branch.Recall(), gone.Id)
    );
})
{
    /// <summary>The id of every post in the timeline, gathered before anything is deleted.</summary>
    private static async Task<IReadOnlyCollection<Guid>> PostIds(IRecall recall, Guid timelineId) => await
        recall.Aggregate(
            new PostsByTimelineQuery(timelineId)
        )
            .Select(post => post.PostId)
            .ToListAsync();

    /// <summary>Deletes each of the posts with its photo, then every tag on any of them.</summary>
    private static async Task PostsGone(IBranch branch, IReadOnlyCollection<Guid> postIds)
    {
        foreach (var postId in postIds)
        {
            await branch.Delete<Post>(postId);
            await branch.Delete<AsBlob<Photo>>(postId);
        }
        await foreach (var tag in branch.Aggregate(new TagsByPostsQuery(postIds)))
            await branch.Delete<Tag>(tag.TagId);
    }
}
