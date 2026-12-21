using Apia.Memory;
using Eluvion.UseCase;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>The feed of a member: the posts of everyone they follow, newest first.</summary>
public sealed class FeedByMember(IRecall recall)
    : UseCaseEnvelope<FeedByMember.Wish, IReadOnlyList<Post>>(seed =>
        seed
            .Craft(
                new FollowedIds(recall)
            ).Craft(
                new PostsOfAuthors(recall)
            )
    )
{
    /// <summary>A member's wish to read what the members they follow have posted.</summary>
    public sealed record Wish(Guid MemberId);
}
