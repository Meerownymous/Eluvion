using Apia.Memory;
using Eluvion.Craft;
using Eluvion.Seed;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>Lists all timelines of a person, by title.</summary>
public sealed class TimelinesByOwner(TimelinesByOwner.Wish wish, IRecall recall)
    : SeedEnvelope<IReadOnlyList<Timeline>>(
        new OwnedTimelines(recall, wish.OwnerId)
            .Drained()
            .Craft(new TimelinesByTitle())
    )
{
    /// <summary>A person's wish to see all their timelines.</summary>
    public sealed record Wish(Guid OwnerId);
}
