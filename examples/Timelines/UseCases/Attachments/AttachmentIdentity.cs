using Apia.Identity;

namespace Timelines.UseCases.Attachments;

/// <summary>The identity of an attachment: its own id.</summary>
public sealed class AttachmentIdentity() : IdentityEnvelope<Attachment>(attachment => attachment.AttachmentId);
