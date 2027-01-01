using Eluvion.Opening;
using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>Seed to open on a flow, with everything the flow spawns.</summary>
public sealed class DrainedOpening<T>() : OpeningEnvelope<IFlow<T>, ISeed<IEnumerable<T>>>((origin, extending) =>
    new ExtendedSeed<IEnumerable<T>>(new Drained<T>(origin), extending)
);

public static partial class SeedSmarts
{
    /// <summary>Seed with everything this flow spawns.</summary>
    public static ISeed<IEnumerable<T>> Drained<T>(this IFlow<T> flow) =>
        flow.Opened(new DrainedOpening<T>());
}
