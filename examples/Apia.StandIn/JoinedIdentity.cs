using Apia.Identity;

namespace Apia.StandIn;

/// <summary>The given identity, with the id the function makes of every entity of one more kind.</summary>
public sealed class JoinedIdentity<TEntity>(IIdentity<object> inner, Func<TEntity, Guid> entityAsId)
    : IdentityEnvelope<object>(
        new AsIdentity<object>(entity =>
            // The identity takes any entity and this class adds one kind, so only the type tells whether it fits.
#pragma warning disable STRICT1022
            entity is TEntity own ? entityAsId(own) : inner.Of(entity)
#pragma warning restore STRICT1022
        )
    );
