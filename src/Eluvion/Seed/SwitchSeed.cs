using Tonga;

namespace Eluvion.Seed;

/// <summary>A seed with its value crafted by the first case that answers for it, and by another craft where none does.</summary>
public sealed class SwitchSeed<T, TCrafted>(
    ISeed<T> origin,
    IEnumerable<ICraft<T, IOptional<TCrafted>>> cases,
    ICraft<T, TCrafted> otherwise
) : SeedEnvelope<TCrafted>(
    origin.Opened(
        new SwitchOpening<T, TCrafted>(cases, otherwise)
    )
);
