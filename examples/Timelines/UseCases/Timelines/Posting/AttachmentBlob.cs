using Apia.Memory.Blobs;
using Timelines.UseCases.Attachments;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>Raw data as an attachment with this id, which is a photo if the media type is an image and a file otherwise.</summary>
public sealed class AttachmentBlob(Guid attachmentId, IBlob<string> rawData)
    : BlobEnvelope<Attachment>(
        () =>
            new Attachment(
                attachmentId,
                KindOfMedia(rawData.Details()),
                rawData.Details()
            ),
        rawData.Stream
    )
{
    private static AttachmentKind KindOfMedia(string mediaType) =>
        mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
            ? AttachmentKind.Photo
            : AttachmentKind.File;
}
