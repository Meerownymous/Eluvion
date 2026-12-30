namespace Apia.Memory.Blobs;

/// <summary>Blob made of its details and its content.</summary>
public sealed class AsBlob<TDetails>(TDetails details, IContent content)
    : BlobEnvelope<TDetails>(() => details, content.Stream);
