namespace Timelines.UseCases.Posts;

/// <summary>One thing to remember in a timeline.</summary>
public sealed record Post(
    Guid PostId,
    Guid TimelineId,
    Guid OwnerId,
    PostKind Kind,
    string Content,
    DateTime PostedAt
);
