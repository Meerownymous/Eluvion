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

/// <summary>Fluent way to build an identity for any entity: <c>new EmptyIdentity().Joined&lt;Post&gt;(post => post.PostId)</c>.</summary>
public static partial class IdentitySmarts
{
    /// <summary>This identity, extended by one more kind of entity whose id the function makes.</summary>
    public static IIdentity<object> Joined<TEntity>(this IIdentity<object> identity, Func<TEntity, Guid> entityAsId) =>
        new JoinedIdentity<TEntity>(identity, entityAsId);
}
