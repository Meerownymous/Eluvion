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
