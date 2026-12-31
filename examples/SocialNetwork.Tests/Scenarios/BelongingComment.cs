using Apia.StandIn.Planting;
using SocialNetwork.Discussion.UseCases.Comments;
using SocialNetwork.Discussion.UseCases.Posts;

namespace SocialNetwork.Tests.Scenarios;

/// <summary>Comment on a post, written at the given moment.</summary>
public sealed class BelongingComment(string text, DateTime commentedAt)
    : BelongingEnvelope<Post>(post =>
        new PlantableEntity<Comment>(new Comment(Guid.NewGuid(), post.PostId, Guid.NewGuid(), text, commentedAt))
    );
