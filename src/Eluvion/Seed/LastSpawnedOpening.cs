using Eluvion.Opening;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Seed to open on a flow, with the last value the flow spawns, if there is one.</summary>
public sealed class LastSpawnedOpening<T>() : OpeningEnvelope<IFlow<T>, ISeed<IOptional<T>>>((origin, extending) =>
    new ExtendedSeed<IOptional<T>>(new LastSpawned<T>(origin), extending)
);
