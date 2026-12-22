using Apia.Memory.Blobs;
using Timelines.UseCases.Attachments;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>The raw data handed in, as an attachment under the given id.</summary>
public sealed class AttachmentBlob(Guid attachmentId, IBlob<string> handedIn)
    : BlobEnvelope<Attachment>(() => new Attachment(attachmentId, handedIn.Details()), handedIn.Stream);
