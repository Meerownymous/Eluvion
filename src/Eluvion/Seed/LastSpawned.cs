using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>Seed with the last value a flow spawned, if there was one.</summary>
public sealed class LastSpawned<T>(IFlow<T> flow) : SeedEnvelope<IOptional<T>>(async cancel =>
{
    IOptional<T> last = new OptEmpty<T>();
    await foreach (var spawned in flow.Yield(cancel))
    {
        cancel.ThrowIfCancellationRequested();
        last = new OptFull<T>(spawned);
    }
    return last;
})
{ }
