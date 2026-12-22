namespace Timelines.UseCases.Attachments;

/// <summary>The outcome that the person has no attachment at the position of the post.</summary>
public readonly record struct NoSuchAttachment(Guid PostId, int Position);
