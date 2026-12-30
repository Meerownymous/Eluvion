namespace Apia.Identity;

/// <summary>Identity made of a function, whose statement is a call to that function.</summary>
public sealed class AsIdentity<TEntity>(Func<TEntity, Guid> entityAsId)
    : IdentityEnvelope<TEntity>(() =>
        new EntityId<TEntity>(entity => entityAsId(entity), entityAsId)
    );
