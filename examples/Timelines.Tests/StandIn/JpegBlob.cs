using Apia.Memory.Blobs;

namespace Timelines.Tests.StandIn;

/// <summary>A picture handed in as a JPEG image, whose raw data is the given text.</summary>
public sealed class JpegBlob(string raw) : IBlob<string>
{
    public string Details() => "image/jpeg";

    public Task<Stream> Stream() =>
        new TextContent(raw)
            .Stream();
}
