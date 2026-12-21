using Apia.Identity;
using Apia.StandIn;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.Discussion.UseCases.Likes;
using SocialNetwork.Discussion.UseCases.Posts;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.SocialGraph.UseCases.Follows;

namespace SocialNetwork.Tests.StandIn;

/// <summary>The identity of every entity of SocialNetwork, as its blueprint names it.</summary>
public sealed class BlueprintIdentity() : IdentityEnvelope<object>(
    new EmptyIdentity()
        .With<Post>(post => post.PostId)
        .With<Comment>(comment => comment.CommentId)
        .With<Like>(like => like.LikeId)
        .With<Member>(member => member.MemberId)
        .With<Follow>(follow => follow.FollowId)
);
