using Apia.Identity;

namespace Apia.StandIn;

/// <summary>Fluent way to build an identity for any entity: <c>new EmptyIdentity().Joined&lt;Post&gt;(post => post.PostId)</c>.</summary>
public static class IdentitySmarts
{
    /// <summary>This identity, extended by one more kind of entity whose id the function makes.</summary>
    public static IIdentity<object> Joined<TEntity>(this IIdentity<object> identity, Func<TEntity, Guid> entityAsId) =>
        new JoinedIdentity<TEntity>(identity, entityAsId);
}
