using Apia.Identity;

namespace Apia.StandIn;

/// <summary>The given identity, with the id the function makes of every entity of one more kind.</summary>
public sealed class IdentityWith<TEntity>(IIdentity<object> inner, Func<TEntity, Guid> entityAsId)
    : IdentityEnvelope<object>(
        new AsIdentity<object>(entity =>
            new[] { entity }
                .OfType<TEntity>()
                .Select(entityAsId)
                .Concat(
                    new[] { entity }
                        .Select(inner.Of)
                ).First()
        )
    );
