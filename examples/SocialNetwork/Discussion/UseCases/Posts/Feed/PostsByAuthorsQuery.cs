using Apia;
using Apia.Memory;
using Apia.Query;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>Every post by any of the authors, newest first.</summary>
public sealed class PostsByAuthorsQuery(IReadOnlyCollection<Guid> authorIds) : AggregateQueryEnvelope<Post>(recall => PostsByAuthors(recall, authorIds.ToHashSet()))
{
    private static IAsyncEnumerable<Post> PostsByAuthors(IRecall recall, HashSet<Guid> ids) =>
        recall.Entities<Post>()
            .Matching(post => ids.Contains(post.AuthorId))
            .OrderByDescending(post => post.PostedAt)
            .ThenBy(post => post.PostId);
}
