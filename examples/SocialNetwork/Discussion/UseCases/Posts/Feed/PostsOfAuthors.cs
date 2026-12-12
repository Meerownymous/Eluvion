using Apia.Memory;
using Eluvion.Craft;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>Every post by any of the authors, newest first.</summary>
public sealed class PostsOfAuthors(IRecall recall) : CraftEnvelope<IReadOnlyCollection<Guid>, IReadOnlyList<Post>>(async authorIds =>
    await recall.Aggregate(
        new PostsByAuthorsQuery(authorIds)
    )
        .ToListAsync()
);
