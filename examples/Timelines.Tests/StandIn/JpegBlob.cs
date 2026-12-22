using Apia.Memory.Blobs;

namespace Timelines.Tests.StandIn;

/// <summary>An image handed in as JPEG, whose raw data is the given text.</summary>
public sealed class JpegBlob(string raw) : BlobEnvelope<string>(() => "image/jpeg", new TextContent(raw).Stream);
