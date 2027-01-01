using Tonga;
using Tonga.Optional;

namespace Eluvion.Seed;

/// <summary>Seed with the first value a flow spawned, if there was one.</summary>
public sealed class FirstSpawned<T>(IFlow<T> flow) : SeedEnvelope<IOptional<T>>(async cancel =>
{
    IOptional<T> first = new OptEmpty<T>();
    await foreach (var spawned in flow.Yield(cancel))
    {
        first = new OptFull<T>(spawned);
        break;
    }
    return first;
})
{ }
