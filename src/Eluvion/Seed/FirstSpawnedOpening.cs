using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Seed to open on a flow, with the first value the flow spawns, if there is one.</summary>
public sealed class FirstSpawnedOpening<T>(CancellationToken ct = default) : IOpening<IFlow<T>, ISeed<IOptional<T>>>
{
    public ISeed<IOptional<T>> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedSeed<IOptional<T>>(new FirstSpawned<T>(origin, ct), extending);
}
