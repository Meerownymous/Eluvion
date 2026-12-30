namespace SocialNetwork.Membership.UseCases.Members;

/// <summary>Outcome when the network has no such member.</summary>
public readonly record struct NoSuchMember(Guid MemberId);
