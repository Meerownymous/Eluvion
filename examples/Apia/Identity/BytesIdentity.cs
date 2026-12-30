using System.Security.Cryptography;

namespace Apia.Identity;

/// <summary>Identity of bytes, based on their hash.</summary>
public sealed class BytesIdentity()
    : IdentityEnvelope<byte[]>(
        new AsIdentity<byte[]>(bytes =>
            new Guid(
                SHA256
                    .HashData(bytes)
                    .AsSpan(0, 16)
            )
        )
    );
