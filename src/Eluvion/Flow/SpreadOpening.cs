using Eluvion.Opening;
using Eluvion.Watch;

namespace Eluvion.Flow;

/// <summary>Flow to open on a seed of many values, which spawns each of them.</summary>
public sealed class SpreadOpening<T>() : OpeningEnvelope<ISeed<IEnumerable<T>>, IFlow<T>>((origin, extending) =>
    new ExtendedFlow<T>(
        extending.Extended(new Spread<T>(origin)),
        extending
    )
);

public static partial class FlowSmarts
{
    /// <summary>Flow that spawns every item this seed yielded.</summary>
    public static IFlow<T> Spread<T>(this ISeed<IEnumerable<T>> origin) =>
        origin.Opened(new SpreadOpening<T>());
}
