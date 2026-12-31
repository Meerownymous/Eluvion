using Eluvion.Watch;

namespace Eluvion.Seed;

/// <summary>Seed with its value transformed by a craft.</summary>
public sealed class CraftedSeed<TSeed, TCrafted>(ISeed<TSeed> inner, ICraft<TSeed, TCrafted> craft) : ISeed<TCrafted>
{
    public async Task<TCrafted> Yield(CancellationToken cancel = default)
    {
        var seeded = await inner.Yield(cancel);
        cancel.ThrowIfCancellationRequested();
        return await craft.Yield(seeded, cancel);
    }

    public ISeed<TCrafted> Trigger(ITrigger trigger) =>
        new SeedLink<TCrafted>(this, trigger);

    public ISeed<TCrafted> Effect(IEffect<TCrafted> effect) =>
        new SeedLink<TCrafted>(this, effect);

    public ISeed<TNext> Craft<TNext>(ICraft<TCrafted, TNext> next) =>
        new CraftedSeed<TCrafted, TNext>(this, next);

    public TOpened Opened<TOpened>(IOpening<ISeed<TCrafted>, TOpened> opening) => opening.Opened(this, new Unextending());
}
