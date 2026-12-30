using Apia.Memory;
using Apia.Memory.Scope;
using OneOf;

namespace Apia.Query;

/// <summary>Deterministic question with many answers, which it finds in a recall by itself.</summary>
public interface IAggregateQuery<T>
{
    /// <summary>Results of this query in the given recall.</summary>
    IAsyncEnumerable<T> Results(IRecall recall);

    /// <summary>Results of the warp, or <see cref="None"/> if it takes other terms than this query.</summary>
    OneOf<IAsyncEnumerable<T>, None> Results<TTerms>(IAggregateWarp<TTerms, T> warp, IRecall recall, IScopes scopes);
}
