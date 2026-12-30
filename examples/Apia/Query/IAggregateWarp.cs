using Apia.Memory;
using Apia.Memory.Scope;

namespace Apia.Query;

/// <summary>Deterministic shortcut to the results of an aggregate query, with the same results as the query.</summary>
public interface IAggregateWarp<in TTerms, T>
{
    /// <summary>Results for the terms, with each kind of entity narrowed by its scope before any limit applies.</summary>
    IAsyncEnumerable<T> Results(TTerms terms, IRecall recall, IScopes scopes);
}
