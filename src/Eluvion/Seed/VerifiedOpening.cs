using Eluvion.Craft;
using Eluvion.Watch;
using Tonga;

namespace Eluvion.Seed;

/// <summary>A verified section to open on a seed, whose outcome is that of the first of the given refusals that answers.</summary>
public sealed class VerifiedOpening<TSeed, TOutcome>(IEnumerable<ICraft<TSeed, IOptional<TOutcome>>> refusals)
    : IOpening<ISeed<TSeed>, ISection<TSeed, TOutcome>>
{
    public ISection<TSeed, TOutcome> Plain(ISeed<TSeed> origin) =>
        new VerifiedSection<TSeed, TSeed, TOutcome>(
            origin,
            refusals,
            new AsCraft<TSeed, TSeed>(value => value)
        );

    public ISection<TSeed, TOutcome> Watched(ISeed<TSeed> origin, IRecording recording) =>
        new WatchedSection<TSeed, TOutcome>(
            new VerifiedOpening<TSeed, TOutcome>(
                refusals.Select(refusal => new WatchedCraft<TSeed, IOptional<TOutcome>>(refusal, recording))
            ).Plain(
                new WatchedSeed<TSeed>(origin, recording)
            ),
            recording
        );
}
