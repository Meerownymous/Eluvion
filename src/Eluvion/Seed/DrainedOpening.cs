using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>Seed to open on a flow, with everything the flow spawns.</summary>
public sealed class DrainedOpening<T> : IOpening<IFlow<T>, ISeed<IEnumerable<T>>>
{
    public ISeed<IEnumerable<T>> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedSeed<IEnumerable<T>>(new Drained<T>(origin), extending);
}
