using Apia.Identity;
using Apia.StandIn;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.Discussion.UseCases.Likes;
using SocialNetwork.Discussion.UseCases.Posts;
using SocialNetwork.Membership.UseCases.Members;
using SocialNetwork.SocialGraph.UseCases.Follows;

namespace SocialNetwork.Tests.StandIn;

/// <summary>Identity of every entity in SocialNetwork, as defined in its blueprint.</summary>
public sealed class BlueprintIdentity() : IdentityEnvelope<object>(
    new EmptyIdentity()
        .Joined<Post>(post => post.PostId)
        .Joined<Comment>(comment => comment.CommentId)
        .Joined<Like>(like => like.LikeId)
        .Joined<Member>(member => member.MemberId)
        .Joined<Follow>(follow => follow.FollowId)
);
