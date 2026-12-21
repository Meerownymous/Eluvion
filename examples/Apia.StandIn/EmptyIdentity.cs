using Apia.Identity;

namespace Apia.StandIn;

/// <summary>An identity that knows no entity, and throws InvalidOperationException for each.</summary>
public sealed class EmptyIdentity() : IdentityEnvelope<object>(entity =>
    throw new InvalidOperationException($"No identity for {entity}.")
);
