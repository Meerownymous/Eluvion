using Apia.Memory.Blobs;
using Timelines.UseCases.Attachments;

namespace Timelines.UseCases.Timelines.Posting;

/// <summary>The raw data as an attachment under the given id: a photo where its media type is an image, a file otherwise.</summary>
public sealed class AttachmentBlob(Guid attachmentId, IBlob<string> rawData)
    : BlobEnvelope<Attachment>(
        () =>
            new Attachment(
                attachmentId,
                Kind(rawData.Details()),
                rawData.Details()
            ),
        rawData.Stream
    )
{
    /// <summary>What an attachment of the media type is, the capitals of the media type aside.</summary>
    private static AttachmentKind Kind(string mediaType) =>
        mediaType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
            ? AttachmentKind.Photo
            : AttachmentKind.File;
}
