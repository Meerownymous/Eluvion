using System.Runtime.CompilerServices;
using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>Selection to open on a flow, which spawns only the values that a fact holds for.</summary>
public sealed class MatchingOpening<T>(IFact<T> fact) : IOpening<IFlow<T>, IFlow<T>>
{
    public IFlow<T> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedFlow<T>(
            new AsFlow<T>(ct => Matched(origin, ct)),
            extending
        );

    private async IAsyncEnumerable<T> Matched(IFlow<T> origin, [EnumeratorCancellation] CancellationToken ct)
    {
        await foreach (var spawned in origin.Yield(ct))
            if (fact.Holds(spawned))
                yield return spawned;
    }
}
