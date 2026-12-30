using Apia.Memory.Blobs;

namespace Timelines.Tests.StandIn;

/// <summary>JPEG image with a text as its raw data.</summary>
public sealed class JpegBlob(string raw) : BlobEnvelope<string>(() => "image/jpeg", new TextContent(raw).Stream);
