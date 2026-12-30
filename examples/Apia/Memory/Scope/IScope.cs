using System.Linq.Expressions;
using OneOf;

namespace Apia.Memory.Scope;

/// <summary>Rule for which entities can be seen, written and deleted.</summary>
public interface IScope<T>
{
    /// <summary>Whether the entity may be read, because otherwise it counts as not found.</summary>
    bool CanRead(T entity);

    /// <summary>Whether the entity may be saved.</summary>
    bool CanWrite(T entity);

    /// <summary>Whether the entity may be removed.</summary>
    bool CanDelete(T entity);

    /// <summary>
    /// Rule of <see cref="CanRead"/> in Apia's condition language, or <see cref="None"/> if that can't express it, as for
    /// every rule over an <see cref="Blobs.IBlob{T}"/>.
    /// </summary>
    OneOf<Expression<Func<T, bool>>, None> Condition();
}
