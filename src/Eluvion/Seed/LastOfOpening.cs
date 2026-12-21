using Eluvion.Extend;
using Tonga;

namespace Eluvion.Seed;

/// <summary>A seed to open on a flow, holding the last value the flow spawns, if it spawns one.</summary>
public sealed class LastOfOpening<T>(CancellationToken ct = default) : IOpening<IFlow<T>, ISeed<IOptional<T>>>
{
    public ISeed<IOptional<T>> Opened(IFlow<T> origin, IExtending extending) =>
        new ExtendedSeed<IOptional<T>>(
            new LastOf<T>(origin, ct),
            extending
        );
}
