using Apia.Memory.Blobs;

namespace Timelines.Tests.StandIn;

/// <summary>A picture handed in as an image, its raw data the given text.</summary>
public static class Jpeg
{
    public static IBlob<string> Of(string raw) =>
        new AsBlob<string>(
            "image/jpeg",
            new PictureOf(raw)
        );
}
