using System.Linq.Expressions;
using Apia.Memory.Store;
using OneOf;

namespace Apia.Memory.Entities;

/// <summary>Entities that you can read one by id, all at once, or narrowed by conditions.</summary>
public interface IEntities<T>
{
    /// <summary>Entity with this id, or <see cref="NotFound"/> if there is none.</summary>
    Task<OneOf<T, NotFound>> Entity(Guid id);

    /// <summary>
    /// Every entity, sorted by id as 32 hexadecimal digits, which means that all of them are read.
    /// </summary>
    IAsyncEnumerable<T> All();

    /// <summary>Every entity that meets all the conditions, sorted by id, or simply every entity if there are no conditions.</summary>
    /// <remarks>
    /// Throws for a construct outside Apia's condition language, naming it, unless the entity allows unwarped filtering
    /// (docs/adr/0074), and for every <see cref="Blobs.IBlob{T}"/>.
    /// </remarks>
    IAsyncEnumerable<T> Matching(params Expression<Func<T, bool>>[] conditions);
}
