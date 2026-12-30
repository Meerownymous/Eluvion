namespace SocialNetwork.Discussion.UseCases.Posts;

/// <summary>Text that a member posted.</summary>
public sealed record Post(Guid PostId, Guid AuthorId, string Text, DateTime PostedAt);
