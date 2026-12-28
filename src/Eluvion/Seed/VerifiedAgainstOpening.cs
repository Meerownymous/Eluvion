using Eluvion.Craft;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>A verified section to open on a seed, whose outcome is that of the first of the given refusals that answers.</summary>
public sealed class VerifiedAgainstOpening<TSeed, TOutcome>(IEnumerable<ICraft<TSeed, IOptional<TOutcome>>> refusals)
    : IOpening<ISeed<TSeed>, ISection<TSeed, TOutcome>>
{
    /// <summary>A verified section to open on a seed, whose refusals are asked without its value.</summary>
    public VerifiedAgainstOpening(IEnumerable<ISeed<IOptional<TOutcome>>> refusals) : this(
        refusals.Select(refusal => new AsCraft<TSeed, IOptional<TOutcome>>(_ => refusal.Yield()))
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
