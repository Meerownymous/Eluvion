using Apia.Query;
using Eluvion.Craft;
using Timelines.UseCases.Posts.SharedQueries;

namespace Timelines.UseCases.Posts.ByOwnerTag;

/// <summary>Query for the posts that the owner tagged with the label in the wish, each with all its labels.</summary>
public sealed class WishAsPostsQuery() : CraftEnvelope<PostsByOwnerTag.Wish, IAggregateQuery<PostAndLabels>>(wish =>
    new PostsAndLabelsQuery(new OwnerTaggedPostsQuery(wish.OwnerId, wish.Label))
);
