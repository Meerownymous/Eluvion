using System.Runtime.CompilerServices;
using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>Selection to open on a flow, which spawns only the values that a fact holds for.</summary>
public sealed class MatchingOpening<T>(IFact<T> fact) : IOpening<IFlow<T>, IFlow<T>>
{
    public IFlow<T> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedFlow<T>(
            new AsFlow<T>(cancel => Matched(origin, cancel)),
            extending
        );

    private async IAsyncEnumerable<T> Matched(IFlow<T> origin, [EnumeratorCancellation] CancellationToken cancel)
    {
        await foreach (var spawned in origin.Yield(cancel))
        {
            cancel.ThrowIfCancellationRequested();
            if (fact.Holds(spawned))
                yield return spawned;
        }
    }
}
