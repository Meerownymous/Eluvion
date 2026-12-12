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
        await Posts(branch.Recall(), gone.Id)
    );
})
{
    /// <summary>Every post in the timeline, gathered before anything is deleted.</summary>
    private static async Task<IReadOnlyList<Post>> Posts(IRecall recall, Guid timelineId) => await
        recall.Aggregate(
            new PostsByTimelineQuery(timelineId)
        )
            .ToListAsync();

    /// <summary>Deletes each of the posts with its photos, then every tag on any of them.</summary>
    private static async Task PostsGone(IBranch branch, IReadOnlyList<Post> posts)
    {
        foreach (var post in posts)
        {
            await branch.Delete<Post>(post.PostId);
            foreach (var position in Enumerable.Range(0, post.Photos))
                await branch.Delete<AsBlob<Photo>>(new PhotoPlaceIdentity().Of(new PhotoPlace(post.PostId, position)));
        }
        await foreach (var tag in branch.Aggregate(new TagsByPostsQuery(posts.Select(post => post.PostId).ToList())))
            await branch.Delete<Tag>(tag.TagId);
    }
}
