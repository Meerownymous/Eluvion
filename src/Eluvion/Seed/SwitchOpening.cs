using Eluvion.Craft;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Switch to open on a seed, which transforms its value by the first case that has an answer, or by another craft if none does.</summary>
public sealed class SwitchOpening<T, TCrafted>(
    IEnumerable<ICraft<T, IOptional<TCrafted>>> cases,
    ICraft<T, TCrafted> otherwise
) : IOpening<ISeed<T>, ISeed<TCrafted>>
{
    public ISeed<TCrafted> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Craft(
            new CraftSwitch<T, TCrafted>(
                cases.Select(extending.Extended),
                extending.Extended(otherwise)
            )
        );
}
