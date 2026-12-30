namespace SocialNetwork.SocialGraph.UseCases.Follows;

/// <summary>Outcome when the member already follows the other one.</summary>
public readonly record struct AlreadyFollowed(Guid FollowedId);
