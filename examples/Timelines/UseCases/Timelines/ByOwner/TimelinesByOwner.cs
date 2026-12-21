using Apia.Memory;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>The timelines of a person, by title.</summary>
public sealed class TimelinesByOwner(IRecall recall)
    : UseCaseEnvelope<TimelinesByOwner.Wish, IReadOnlyList<Timeline>>(seed =>
        seed
            .Craft(
                new OwnedTimelines(recall)
            ).Spread()
            .Drained()
            .Craft(new TimelinesByTitle())
    )
{
    /// <summary>A person's wish to see all their timelines.</summary>
    public sealed record Wish(Guid OwnerId);
}
