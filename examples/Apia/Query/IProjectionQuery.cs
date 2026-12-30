using Apia.Memory;
using Apia.Memory.Scope;
using OneOf;

namespace Apia.Query;

/// <summary>Deterministic question with exactly one answer, which it finds in a recall by itself.</summary>
public interface IProjectionQuery<T>
{
    /// <summary>Result of this query in the given recall.</summary>
    Task<T> Result(IRecall recall);

    /// <summary>Result of the warp, or <see cref="None"/> if it takes other terms than this query.</summary>
    OneOf<Task<T>, None> Result<TTerms>(IProjectionWarp<TTerms, T> warp, IRecall recall, IScopes scopes);
}
