using Eluvion.Craft;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>
/// Section on a seed, with the outcome of the first refusal that applies, or of its steps if none does.
/// </summary>
public sealed class VerifiedSection<TOrigin, T, TOutcome>(
    ISeed<TOrigin> origin,
    IEnumerable<ICraft<TOrigin, IOptional<TOutcome>>> refusals,
    ICraft<TOrigin, T> steps
) : ISection<T, TOutcome>
{
    public ISection<T, TOutcome> Effect(IEffect<T> effect) =>
        new VerifiedSection<TOrigin, T, TOutcome>(
            origin,
            refusals,
            steps.Effect(effect)
        );

    public ISection<T, TOutcome> Trigger(ITrigger trigger) =>
        new VerifiedSection<TOrigin, T, TOutcome>(
            origin,
            refusals,
            steps.Trigger(trigger)
        );

    public ISection<TNext, TOutcome> Craft<TNext>(ICraft<T, TNext> craft) =>
        new VerifiedSection<TOrigin, TNext, TOutcome>(
            origin,
            refusals,
            steps.Craft(craft)
        );

    public ISeed<TOutcome> Settled(ICraft<T, TOutcome> outcome) =>
        origin.Craft(
            new CraftSwitch<TOrigin, TOutcome>(
                refusals,
                steps.Craft(outcome)
            )
        );

    public TOpened Opened<TOpened>(IOpening<ISection<T, TOutcome>, TOpened> opening) => opening.Opened(this, new Unextending());
}

public static partial class SeedSmarts
{
    /// <summary>
    /// Section on this seed, with the outcome of the first refusal that applies, or of its steps if none does.
    /// </summary>
    public static ISection<TSeed, TOutcome> VerifiedAgainst<TSeed, TOutcome>(
        this ISeed<TSeed> origin, params ICraft<TSeed, IOptional<TOutcome>>[] refusals
    ) =>
        origin.Opened(new VerifiedAgainstOpening<TSeed, TOutcome>(refusals));

    /// <summary>
    /// Section on this seed, with the outcome of the first refusal that applies without looking at the value, or of its
    /// steps if none does.
    /// </summary>
    public static ISection<TSeed, TOutcome> VerifiedAgainst<TSeed, TOutcome>(
        this ISeed<TSeed> origin, params ISeed<IOptional<TOutcome>>[] refusals
    ) =>
        origin.Opened(new VerifiedAgainstOpening<TSeed, TOutcome>(refusals));

    /// <summary>This section, finished, with its value as the outcome.</summary>
    public static ISeed<TOutcome> Settled<TOutcome>(this ISection<TOutcome, TOutcome> section) =>
        section.Settled(new SettledOutcome<TOutcome>());
}
