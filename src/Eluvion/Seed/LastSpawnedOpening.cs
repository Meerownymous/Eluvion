using Eluvion.Watch;
using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>A seed to open on a flow, holding the last value the flow spawns, if it spawns one.</summary>
public sealed class LastSpawnedOpening<T>(CancellationToken ct = default) : IOpening<IFlow<T>, ISeed<IOptional<T>>>
{
    public ISeed<IOptional<T>> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedSeed<IOptional<T>>(
            new AsSeed<IOptional<T>>(() => LastSpawned(origin)),
            extending
        );

    private async Task<IOptional<T>> LastSpawned(IFlow<T> origin)
    {
        IOptional<T> last = new OptEmpty<T>();
        await foreach (var spawned in origin.Yield(ct))
            last = new OptFull<T>(spawned);
        return last;
    }
}
