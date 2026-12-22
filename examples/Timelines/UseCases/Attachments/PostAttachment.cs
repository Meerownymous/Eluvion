namespace Timelines.UseCases.Attachments;

/// <summary>That an attachment belongs to a post, at a position among its attachments from nought.</summary>
public sealed record PostAttachment(Guid AttachmentId, Guid PostId, int Position);
