using Eluvion.Craft;
using Tonga;
using Tonga.Enumerable;

namespace Eluvion.Seed;

/// <summary>A section on a seed whose outcome is what the first refusal answers, and whose steps run where none does.</summary>
public sealed class VerifiedAgainstRefusalsSection<TSeed, TOutcome>(
    ISeed<TSeed> origin,
    IEnumerable<ICraft<TSeed, IOptional<TOutcome>>> refusals
) : SectionEnvelope<TSeed, TOutcome>(
    origin.Opened(
        new VerifiedOpening<TSeed, TOutcome>(refusals)
    )
)
{
    /// <summary>A section whose refusals are asked without the value of the seed.</summary>
    public VerifiedAgainstRefusalsSection(ISeed<TSeed> origin, IEnumerable<ISeed<IOptional<TOutcome>>> refusals) : this(
        origin,
        refusals.AsMapped<ISeed<IOptional<TOutcome>>, ICraft<TSeed, IOptional<TOutcome>>>(refusal =>
            new AsCraft<TSeed, IOptional<TOutcome>>(_ => refusal.Yield())
        ).ToArray()
    )
    { }
}
