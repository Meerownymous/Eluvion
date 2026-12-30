namespace Timelines.UseCases.Attachments;

/// <summary>Outcome when the person's post has no attachment at this position.</summary>
public readonly record struct NoSuchAttachment(Guid PostId, int Position);
