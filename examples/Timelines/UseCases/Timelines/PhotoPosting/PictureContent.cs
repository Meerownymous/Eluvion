using Apia.Memory.Blobs;

namespace Timelines.UseCases.Timelines.PhotoPosting;

/// <summary>The raw data of a picture handed in, kept as a photo's content.</summary>
public sealed class PictureContent(IBlob<string> picture) : IContent
{
    public Task<Stream> Stream() => picture.Stream();
}
