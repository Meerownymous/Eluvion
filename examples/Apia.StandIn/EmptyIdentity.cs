using Apia.Identity;

namespace Apia.StandIn;

/// <summary>An identity that knows no entity, and throws InvalidOperationException for each.</summary>
public sealed class EmptyIdentity() : IdentityEnvelope<object>(
    new AsIdentity<object>(entity =>
        throw new InvalidOperationException($"No identity for {entity}.")
    )
);
