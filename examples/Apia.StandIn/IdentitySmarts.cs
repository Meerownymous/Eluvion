using Apia.Identity;

namespace Apia.StandIn;

/// <summary>Fluent composition of an identity of any entity: <c>new EmptyIdentity().With&lt;Post&gt;(post => post.PostId)</c>.</summary>
public static class IdentitySmarts
{
    /// <summary>This identity, with the id the function makes of every entity of one more kind.</summary>
    public static IIdentity<object> With<TEntity>(this IIdentity<object> identity, Func<TEntity, Guid> entityAsId) =>
        new IdentityWith<TEntity>(identity, entityAsId);
}
