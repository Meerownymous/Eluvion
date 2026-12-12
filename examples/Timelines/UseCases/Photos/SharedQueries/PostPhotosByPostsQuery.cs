using Apia;
using Apia.Memory;
using Apia.Query;

namespace Timelines.UseCases.Photos.SharedQueries;

/// <summary>The photos of the posts, as the posts hold them.</summary>
public sealed class PostPhotosByPostsQuery(IReadOnlyCollection<Guid> postIds) : AggregateQueryEnvelope<PostPhoto>(
    recall => PostPhotos(recall, postIds.ToHashSet())
)
{
    /// <summary>The photos of the posts, each asked of the ids at a constant cost.</summary>
    private static IAsyncEnumerable<PostPhoto> PostPhotos(IRecall recall, HashSet<Guid> ids) =>
        recall.Matching<PostPhoto>(photo => ids.Contains(photo.PostId));
}
