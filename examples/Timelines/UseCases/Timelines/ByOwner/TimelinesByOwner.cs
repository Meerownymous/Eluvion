using Apia.Memory;
using Eluvion.Flow;
using Eluvion.Seed;
using Eluvion.UseCase;
using Tonga;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>Timelines of a person, sorted by title.</summary>
public sealed class TimelinesByOwner(IRecall recall)
    : UseCaseEnvelope<TimelinesByOwner.Wish, IReadOnlyList<Timeline>>(seed =>
        seed
            .Craft(new OwnedTimelines(recall))
            .Spread()
            .Drained()
            .Craft(new TimelinesByTitle())
    )
{
    /// <summary>Wish of a person to see all their timelines.</summary>
    public sealed record Wish(Guid OwnerId);
}
