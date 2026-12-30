using Apia.Memory.Entities;
using Apia.Query;

namespace Apia.Memory;

/// <summary>Stored entities, read through queries or one by one.</summary>
public interface IRecall
{
    /// <summary>Results of the aggregate query.</summary>
    IAsyncEnumerable<T> Aggregate<T>(IAggregateQuery<T> query);

    /// <summary>Result of the projection query.</summary>
    Task<T> Projection<T>(IProjectionQuery<T> query);

    /// <summary>Entities of one kind, or an InvalidOperationException if they have no identity.</summary>
    IEntities<T> Entities<T>();
}
