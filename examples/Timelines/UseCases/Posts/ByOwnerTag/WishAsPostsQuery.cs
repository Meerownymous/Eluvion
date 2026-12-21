using Apia.Query;
using Eluvion.Craft;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Posts.ByOwnerTag;

/// <summary>The wish as the query of the posts its owner tagged with its label, each with its labels.</summary>
public sealed class WishAsPostsQuery() : CraftEnvelope<PostsByOwnerTag.Wish, IAggregateQuery<PostAndLabels>>(wish =>
    new PostsAndLabelsQuery(
        new OwnerTaggedPostsQuery(wish.OwnerId, wish.Label)
    )
);
