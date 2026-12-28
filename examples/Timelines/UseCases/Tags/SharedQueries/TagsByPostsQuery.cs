using Apia;
using Apia.Memory;
using Apia.Query;

namespace Timelines.UseCases.Tags.SharedQueries;

/// <summary>Every tag on any of the posts.</summary>
public sealed class TagsByPostsQuery(IReadOnlyCollection<Guid> postIds) : AggregateQueryEnvelope<Tag>(recall => TagsOfPosts(recall, postIds.ToHashSet()))
{
    private static IAsyncEnumerable<Tag> TagsOfPosts(IRecall recall, HashSet<Guid> ids) =>
        recall.Entities<Tag>()
            .Matching(tag => ids.Contains(tag.PostId));
}
