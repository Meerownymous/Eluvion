using Apia.Memory;
using Apia.Memory.Entities;
using Apia.Memory.Scope;
using Apia.Query;

namespace Apia.StandIn;

/// <summary>Content of a stand-in memory, limited to what all the given scopes allow.</summary>
public sealed class StandInRecall(
    Func<IReadOnlyDictionary<(Type, Guid), object>> entries,
    IReadOnlyList<IScopes> scopes
) : IRecall
{
    public IAsyncEnumerable<T> Aggregate<T>(IAggregateQuery<T> query) => query.Results(this);

    public Task<T> Projection<T>(IProjectionQuery<T> query) => query.Result(this);

    public IEntities<T> Entities<T>() => new StandInEntities<T>(entries, scopes);
}
