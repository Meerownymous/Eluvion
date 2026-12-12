using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.Discussion.UseCases.Likes;
using SocialNetwork.Discussion.UseCases.Posts;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.SocialGraph.UseCases.Follows;

namespace SocialNetwork.Tests.StandIn;

/// <summary>The id an entity is kept under, as the SocialNetwork blueprint names it.</summary>
public static class SocialNetworkIds
{
    public static Guid Of(object entity) =>
        entity switch
        {
            Post post => post.PostId,
            Comment comment => comment.CommentId,
            Like like => like.LikeId,
            Member member => member.MemberId,
            Follow follow => follow.FollowId,
            _ => throw new InvalidOperationException($"No identity for {entity.GetType().Name}.")
        };
}
