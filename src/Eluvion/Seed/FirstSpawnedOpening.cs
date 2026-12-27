using Eluvion.Watch;
using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>A seed to open on a flow, holding the first value the flow spawns, if it spawns one.</summary>
public sealed class FirstSpawnedOpening<T>(CancellationToken ct = default) : IOpening<IFlow<T>, ISeed<IOptional<T>>>
{
    public ISeed<IOptional<T>> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedSeed<IOptional<T>>(
            new AsSeed<IOptional<T>>(() => FirstSpawned(origin)),
            extending
        );

    private async Task<IOptional<T>> FirstSpawned(IFlow<T> origin)
    {
        IOptional<T> first = new OptEmpty<T>();
        await foreach (var spawned in origin.Yield(ct))
        {
            first = new OptFull<T>(spawned);
            break;
        }
        return first;
    }
}
