using Apia.Memory;
using Apia.Memory.Scope;

namespace Apia.Query;

/// <summary>Deterministic shortcut to the result of a projection query, with the same result as the query.</summary>
public interface IProjectionWarp<in TTerms, T>
{
    /// <summary>Result for the terms, with each kind of entity narrowed by its scope.</summary>
    Task<T> Result(TTerms terms, IRecall recall, IScopes scopes);
}
