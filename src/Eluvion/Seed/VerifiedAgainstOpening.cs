using Eluvion.Craft;
using Eluvion.Opening;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Verified section to open on a seed, with the outcome of the first refusal that applies.</summary>
public sealed class VerifiedAgainstOpening<TSeed, TOutcome>(IEnumerable<ICraft<TSeed, IOptional<TOutcome>>> refusals)
    : OpeningEnvelope<ISeed<TSeed>, ISection<TSeed, TOutcome>>((origin, extending) =>
        new ExtendedSection<TSeed, TOutcome>(
            new VerifiedSection<TSeed, TSeed, TOutcome>(
                origin,
                refusals.Select(extending.Extended)
                    .ToArray(),
                new AsCraft<TSeed, TSeed>(value => value)
            ),
            extending
        )
    )
{
    /// <summary>Verified section to open on a seed, with refusals that don't look at its value.</summary>
    public VerifiedAgainstOpening(IEnumerable<ISeed<IOptional<TOutcome>>> refusals) : this(
        refusals.Select(refusal => new AsCraft<TSeed, IOptional<TOutcome>>((_, cancel) => refusal.Yield(cancel)))
    )
    { }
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
}
