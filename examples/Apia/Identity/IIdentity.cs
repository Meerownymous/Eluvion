using System.Linq.Expressions;

namespace Apia.Identity;

/// <summary>Id of an entity.</summary>
public interface IIdentity<T>
{
    /// <summary>Id of the entity, which never changes during the entity's life and is never all zeroes.</summary>
    Guid Of(T entity);

    /// <summary>Identity as an expression over the entity, which is a member access if the entity stores its id in a member.</summary>
    Expression<Func<T, Guid>> Statement();
}
