using System.Runtime.CompilerServices;
using Eluvion.Opening;
using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>Selection to open on a flow, which spawns only the values that a fact holds for.</summary>
public sealed class MatchingOpening<T>(IFact<T> fact) : OpeningEnvelope<IFlow<T>, IFlow<T>>((origin, extending) =>
    new ExtendedFlow<T>(
        new AsFlow<T>(cancel => Matched(origin, fact, cancel)),
        extending
    )
)
{
    private static async IAsyncEnumerable<T> Matched(
        IFlow<T> origin, IFact<T> fact, [EnumeratorCancellation] CancellationToken cancel
    )
    {
        await foreach (var spawned in origin.Yield(cancel))
        {
            cancel.ThrowIfCancellationRequested();
            if (fact.Holds(spawned))
                yield return spawned;
        }
    }
}
