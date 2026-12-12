namespace Timelines.UseCases.Posts;

/// <summary>One remembered thing in a timeline, with the number of photos it holds.</summary>
public sealed record Post(
    Guid PostId,
    Guid TimelineId,
    Guid OwnerId,
    PostKind Kind,
    string Content,
    DateTime PostedAt,
    int Photos = 0
);
