using Eluvion.Opening;
using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>Flow to open on a seed of an async sequence, which spawns each of its values.</summary>
public sealed class AsyncSpreadOpening<T>() : OpeningEnvelope<ISeed<IAsyncEnumerable<T>>, IFlow<T>>((origin, extending) =>
    new ExtendedFlow<T>(
        extending.Extended(new Spread<T>(origin)),
        extending
    )
);

public static partial class FlowSmarts
{
    /// <summary>Flow that spawns every value of the async sequence this seed yielded.</summary>
    public static IFlow<T> Spread<T>(this ISeed<IAsyncEnumerable<T>> origin) =>
        origin.Opened(new AsyncSpreadOpening<T>());
}
