using Apia.StandIn;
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
        new StandInIds()
            .With<Post>(post => post.PostId)
            .With<Comment>(comment => comment.CommentId)
            .With<Like>(like => like.LikeId)
            .With<Member>(member => member.MemberId)
            .With<Follow>(follow => follow.FollowId)
            .Of(entity);
}
