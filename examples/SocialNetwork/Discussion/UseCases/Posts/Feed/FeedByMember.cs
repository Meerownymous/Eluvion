using Apia.Memory;
using Eluvion.Seed;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>Lists the posts of everyone a member follows, newest first.</summary>
public sealed class FeedByMember(FeedByMember.Wish wish, IRecall recall)
    : SeedEnvelope<IReadOnlyList<Post>>(
        new FollowedIds(recall, wish.MemberId)
            .Craft(
                new PostsOfAuthors(recall)
            )
    )
{
    /// <summary>A member's wish to read what the members they follow have posted.</summary>
    public sealed record Wish(Guid MemberId);
}
