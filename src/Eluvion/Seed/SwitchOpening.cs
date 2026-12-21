using Eluvion.Craft;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>A switch to open on a seed, crafting its value by the first case that answers, and by another craft where none does.</summary>
public sealed class SwitchOpening<T, TCrafted>(
    IEnumerable<ICraft<T, IOptional<TCrafted>>> cases,
    ICraft<T, TCrafted> otherwise
) : IOpening<ISeed<T>, ISeed<TCrafted>>
{
    public ISeed<TCrafted> Plain(ISeed<T> origin) =>
        origin.Craft(
            new CraftSwitch<T, TCrafted>(cases, otherwise)
        );

    public ISeed<TCrafted> Watched(ISeed<T> origin, IRecording recording) =>
        new SwitchOpening<T, TCrafted>(
            cases.Select(cse => new WatchedCraft<T, IOptional<TCrafted>>(cse, recording)),
            new WatchedCraft<T, TCrafted>(otherwise, recording)
        ).Plain(
            new WatchedSeed<T>(origin, recording)
        );
}
