namespace Eluvion.Seed;

/// <summary>A seed of many values with one of two effects applied, picked by whether it holds the bound of values or more.</summary>
public sealed class AtLeastSeed<T>(
    ISeed<IEnumerable<T>> origin,
    int bound,
    IEffect<IEnumerable<T>> onMet,
    IEffect<IEnumerable<T>> onShort
) : SeedEnvelope<IEnumerable<T>>(
    origin.Opened(
        new AtLeastOpening<T>(bound, onMet, onShort)
    )
);
