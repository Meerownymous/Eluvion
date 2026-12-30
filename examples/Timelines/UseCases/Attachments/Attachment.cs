namespace Timelines.UseCases.Attachments;

/// <summary>Details of an attachment: its id, its kind and the media type of its raw data.</summary>
public sealed record Attachment(Guid AttachmentId, AttachmentKind Kind, string MediaType);
