namespace Timelines.UseCases.Attachments;

/// <summary>Link between an attachment and its post, with the attachment's position, counted from zero.</summary>
public sealed record PostAttachment(Guid AttachmentId, Guid PostId, int Position);
