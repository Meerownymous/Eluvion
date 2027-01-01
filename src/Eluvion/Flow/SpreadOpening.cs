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
