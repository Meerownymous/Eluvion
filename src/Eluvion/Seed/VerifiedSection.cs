using Eluvion.Craft;
using Tonga;

namespace Eluvion.Seed;

/// <summary>
/// A section verified against refusals, under construction on the seed it was opened on: the outcome of
/// the first refusal that answers, and where none does, what its steps make.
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
}

public static partial class SeedSmarts
{
    /// <summary>
    /// A section opened on this seed, verified against the refusals in their order, which see its value:
    /// the first one that answers is the outcome, and the steps that follow run only where none does.
    /// </summary>
    public static ISection<TSeed, TOutcome> VerifiedAgainst<TSeed, TOutcome>(
        this ISeed<TSeed> origin, params ICraft<TSeed, IOptional<TOutcome>>[] refusals
    ) =>
        new VerifiedSection<TSeed, TSeed, TOutcome>(
            origin,
            refusals,
            new AsCraft<TSeed, TSeed>(value => value)
        );

    /// <summary>
    /// A section opened on this seed, verified against the refusals in their order, which ask the wish or
    /// the memory they were built with: the first one that answers is the outcome, and the steps that
    /// follow run only where none does.
    /// </summary>
    public static ISection<TSeed, TOutcome> VerifiedAgainst<TSeed, TOutcome>(
        this ISeed<TSeed> origin, params ISeed<IOptional<TOutcome>>[] refusals
    ) =>
        origin.VerifiedAgainst(
            refusals
                .Select(refusal => new AsCraft<TSeed, IOptional<TOutcome>>(_ => refusal.Yield()))
                .ToArray<ICraft<TSeed, IOptional<TOutcome>>>()
        );

    /// <summary>
    /// This section finished, its value being the outcome already: the outcome of the refusal that
    /// answers, and the value where none does.
    /// </summary>
    public static ISeed<TOutcome> Settled<TOutcome>(this ISection<TOutcome, TOutcome> section) =>
        section.Settled(
            new AsCraft<TOutcome, TOutcome>(outcome => outcome)
        );
}
