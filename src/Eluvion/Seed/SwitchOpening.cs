using Eluvion.Craft;
using Eluvion.Opening;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Switch to open on a seed, which transforms its value by the first case that has an answer, or by another craft if none does.</summary>
public sealed class SwitchOpening<T, TCrafted>(
    IEnumerable<ICraft<T, IOptional<TCrafted>>> cases,
    ICraft<T, TCrafted> otherwise
) : OpeningEnvelope<ISeed<T>, ISeed<TCrafted>>((origin, extending) =>
    origin.Craft(
        new CraftSwitch<T, TCrafted>(
            cases.Select(extending.Extended),
            extending.Extended(otherwise)
        )
    )
);

public static partial class SeedSmarts
{
    /// <summary>
    /// This seed, with its value transformed by the first case that has an answer for it, or by another craft if none does.
    /// </summary>
    public static ISeed<TCrafted> Switch<TSeed, TCrafted>(
        this ISeed<TSeed> origin,
        IEnumerable<ICraft<TSeed, IOptional<TCrafted>>> cases,
        ICraft<TSeed, TCrafted> otherwise
    ) =>
        origin.Opened(new SwitchOpening<TSeed, TCrafted>(cases, otherwise));
}
