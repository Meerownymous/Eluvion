using Eluvion.Craft;
using Eluvion.Extend;
using Tonga;

namespace Eluvion.Seed;

/// <summary>
/// A section on a seed whose outcome is that of the first refusal that answers, and of its steps where none does.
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
    /// A section on this seed whose outcome is what the first refusal answers, and whose steps run where none does.
    /// </summary>
    public static ISection<TSeed, TOutcome> VerifiedAgainst<TSeed, TOutcome>(
        this ISeed<TSeed> origin, params ICraft<TSeed, IOptional<TOutcome>>[] refusals
    ) =>
        origin.Opened(
            new VerifiedOpening<TSeed, TOutcome>(refusals)
        );

    /// <summary>
    /// A section whose outcome is what the first refusal answers, asked without this seed's value, and whose steps run
    /// where none does.
    /// </summary>
    public static ISection<TSeed, TOutcome> VerifiedAgainst<TSeed, TOutcome>(
        this ISeed<TSeed> origin, params ISeed<IOptional<TOutcome>>[] refusals
    ) =>
        origin.VerifiedAgainst(
            refusals
                .Select(refusal => new AsCraft<TSeed, IOptional<TOutcome>>(_ => refusal.Yield()))
                .ToArray<ICraft<TSeed, IOptional<TOutcome>>>()
        );

    /// <summary>This section finished, where its value is the outcome already.</summary>
    public static ISeed<TOutcome> Settled<TOutcome>(this ISection<TOutcome, TOutcome> section) =>
        section.Settled(
            new AsCraft<TOutcome, TOutcome>(outcome => outcome)
        );
}
