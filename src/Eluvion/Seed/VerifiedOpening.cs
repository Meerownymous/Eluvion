using Eluvion.Craft;
using Eluvion.Extend;
using Tonga;

namespace Eluvion.Seed;

/// <summary>A verified section to open on a seed, whose outcome is that of the first of the given refusals that answers.</summary>
public sealed class VerifiedOpening<TSeed, TOutcome>(IEnumerable<ICraft<TSeed, IOptional<TOutcome>>> refusals)
    : IOpening<ISeed<TSeed>, ISection<TSeed, TOutcome>>
{
    public ISection<TSeed, TOutcome> Opened(ISeed<TSeed> origin, IExtending extending) =>
        new ExtendedSection<TSeed, TOutcome>(
            new VerifiedSection<TSeed, TSeed, TOutcome>(
                origin,
                refusals.Select(extending.Extended),
                new AsCraft<TSeed, TSeed>(value => value)
            ),
            extending
        );
}
