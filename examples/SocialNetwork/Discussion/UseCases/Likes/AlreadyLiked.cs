namespace SocialNetwork.Discussion.UseCases.Likes;

/// <summary>Outcome when the member already likes the post.</summary>
public readonly record struct AlreadyLiked(Guid PostId);
