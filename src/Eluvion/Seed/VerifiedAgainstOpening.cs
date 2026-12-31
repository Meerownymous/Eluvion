using Eluvion.Craft;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>Verified section to open on a seed, with the outcome of the first refusal that applies.</summary>
public sealed class VerifiedAgainstOpening<TSeed, TOutcome>(IEnumerable<ICraft<TSeed, IOptional<TOutcome>>> refusals)
    : IOpening<ISeed<TSeed>, ISection<TSeed, TOutcome>>
{
    /// <summary>Verified section to open on a seed, with refusals that don't look at its value.</summary>
    public VerifiedAgainstOpening(IEnumerable<ISeed<IOptional<TOutcome>>> refusals) : this(
        refusals.Select(refusal => new AsCraft<TSeed, IOptional<TOutcome>>((_, cancel) => refusal.Yield(cancel)))
    )
    { }

    public ISection<TSeed, TOutcome> Opened(ISeed<TSeed> origin, IExtending extending) =>
        new ExtendedSection<TSeed, TOutcome>(
            new VerifiedSection<TSeed, TSeed, TOutcome>(
                origin,
                refusals.Select(extending.Extended)
                    .ToArray(),
                new AsCraft<TSeed, TSeed>(value => value)
            ),
            extending
        );
}
