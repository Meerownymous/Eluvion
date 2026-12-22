using Apia;
using Apia.Query;

namespace Timelines.UseCases.Photos.SharedQueries;

/// <summary>The ids of the photos of the posts.</summary>
public sealed class PostPhotoIdsQuery(IReadOnlyCollection<Guid> postIds) : AggregateQueryEnvelope<Guid>(recall =>
    recall.Aggregate(new PostPhotosQuery(postIds))
        .Select(photo => photo.PhotoId)
);
