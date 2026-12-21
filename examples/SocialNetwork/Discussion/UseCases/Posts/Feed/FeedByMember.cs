using Apia.Memory;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>The feed of a member: the posts of everyone they follow, newest first.</summary>
public sealed class FeedByMember(FeedByMember.Wish wish, IRecall recall)
    : UseCaseEnvelope<IReadOnlyList<Post>>(
        new FollowedIds(recall, wish.MemberId)
            .Craft(
                new PostsOfAuthors(recall)
            )
    )
{
    /// <summary>A member's wish to read what the members they follow have posted.</summary>
    public sealed record Wish(Guid MemberId);
}
