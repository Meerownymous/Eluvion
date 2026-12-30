using Apia.Identity;

namespace Apia.StandIn;

/// <summary>Identity extended by one more kind of entity, whose id the function makes.</summary>
public sealed class JoinedIdentity<TEntity>(IIdentity<object> inner, Func<TEntity, Guid> entityAsId)
    : IdentityEnvelope<object>(
        new AsIdentity<object>(entity =>
#pragma warning disable SNIP1022_ClassQuestion
            entity is TEntity own ? entityAsId(own) : inner.Of(entity)
#pragma warning restore SNIP1022_ClassQuestion
        )
    );
