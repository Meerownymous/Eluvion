using Apia.Identity;

namespace Timelines.UseCases.Attachments;

/// <summary>Identity of a post's attachment, which is the id of the attachment.</summary>
public sealed class PostAttachmentIdentity() : IdentityEnvelope<PostAttachment>(entity => entity.AttachmentId);
