using Apia.Identity;

namespace Apia.StandIn;

/// <summary>The given identity, with the id the function makes of every entity of one more kind.</summary>
public sealed class JoinedIdentity<TEntity>(IIdentity<object> inner, Func<TEntity, Guid> entityAsId)
    : IdentityEnvelope<object>(
        new AsIdentity<object>(entity =>
#pragma warning disable SNIP1022_ClassQuestion
            entity is TEntity own ? entityAsId(own) : inner.Of(entity)
#pragma warning restore SNIP1022_ClassQuestion
        )
    );
