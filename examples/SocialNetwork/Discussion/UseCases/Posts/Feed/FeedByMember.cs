using Apia.Memory;
using Eluvion.UseCase;
using Tonga;

namespace SocialNetwork.Discussion.UseCases.Posts.Feed;

/// <summary>Feed of a member, with the posts of everyone they follow, newest first.</summary>
public sealed class FeedByMember(IRecall recall)
    : UseCaseEnvelope<FeedByMember.Wish, IReadOnlyList<Post>>(seed =>
        seed
            .Craft(new FollowedIds(recall))
            .Craft(new PostsOfAuthors(recall))
    )
{
    /// <summary>Wish of a member to read the posts of everyone they follow.</summary>
    public sealed record Wish(Guid MemberId);
}
