using System.Text;
using Apia.Memory.Blobs;

namespace Timelines.Tests.StandIn;

/// <summary>A picture whose raw data is the given text, a fresh stream on every read.</summary>
public sealed class PictureOf(string raw) : IContent
{
    public Task<Stream> Stream() =>
        Task.FromResult<Stream>(
            new MemoryStream(
                Encoding.UTF8.GetBytes(raw)
            )
        );
}
