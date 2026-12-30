using Apia.Identity;

namespace Timelines.UseCases.Attachments;

/// <summary>Identity of an attachment, which is its own id.</summary>
public sealed class AttachmentIdentity() : IdentityEnvelope<Attachment>(attachment => attachment.AttachmentId);
