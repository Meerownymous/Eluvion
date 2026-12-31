using Eluvion.Craft;

namespace Eluvion.Reversible;

/// <summary>Finished section, as a craft that takes the value the section starts with.</summary>
public sealed class Settled<TOrigin, T>(Func<TOrigin, CancellationToken, Task<IReachedValue<T>>> originAsReachedValue)
    : CraftEnvelope<TOrigin, T>(async (origin, cancel) =>
        (await originAsReachedValue(origin, cancel))
            .Value()
    )
{ }
