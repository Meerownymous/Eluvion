using Eluvion.Craft;

namespace Eluvion.Seed;

/// <summary>Craft to open on a seed, tried up to the given number of times.</summary>
public sealed class CraftOrRetryOpening<T, TCrafted>(ICraft<T, TCrafted> craft, int attempts)
    : IOpening<ISeed<T>, ISeed<TCrafted>>
{
    public ISeed<TCrafted> Opened(ISeed<T> origin, IExtending extending) =>
        origin.Craft(
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        );
}

/// <summary>Craft to open on a section, tried up to the given number of times.</summary>
public sealed class CraftOrRetryOpening<T, TCrafted, TOutcome>(ICraft<T, TCrafted> craft, int attempts)
    : IOpening<ISection<T, TOutcome>, ISection<TCrafted, TOutcome>>
{
    public ISection<TCrafted, TOutcome> Opened(ISection<T, TOutcome> origin, IExtending extending) =>
        origin.Craft(
            new Retrying<T, TCrafted>(
                extending.Extended(craft),
                attempts
            )
        );
}
