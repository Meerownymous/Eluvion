using Apia.Identity;

namespace Timelines.UseCases.Attachments;

/// <summary>The identity of a post's attachment: the id of the attachment.</summary>
public sealed class PostAttachmentIdentity() : IdentityEnvelope<PostAttachment>(entity => entity.AttachmentId);
