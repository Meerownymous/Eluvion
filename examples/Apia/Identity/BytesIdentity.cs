using System.Security.Cryptography;

namespace Apia.Identity;

/// <summary>An identity of bytes by their hash.</summary>
/// <remarks>
/// Copied from Apia's main branch and fitted to the IdentityEnvelope copied here, which answers by a function rather
/// than by an expression: the id is the same.
/// </remarks>
public sealed class BytesIdentity()
    : IdentityEnvelope<byte[]>(bytes =>
        new Guid(
            SHA256
                .HashData(bytes)
                .AsSpan(0, 16)
        )
    );
