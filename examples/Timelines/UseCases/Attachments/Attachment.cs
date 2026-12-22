namespace Timelines.UseCases.Attachments;

/// <summary>The details of an attachment: its own id, and the media type of its raw data.</summary>
public sealed record Attachment(Guid AttachmentId, string MediaType);
