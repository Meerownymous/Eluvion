using Apia.Memory;
using Eluvion.Craft;
using Eluvion.Seed;
using Eluvion.UseCase;

namespace Timelines.UseCases.Timelines.ByOwner;

/// <summary>The timelines of a person, by title.</summary>
public sealed class TimelinesByOwner(TimelinesByOwner.Wish wish, IRecall recall)
    : UseCaseEnvelope<IReadOnlyList<Timeline>>(
        new OwnedTimelines(recall, wish.OwnerId)
            .Drained()
            .Craft(new TimelinesByTitle())
    )
{
    /// <summary>A person's wish to see all their timelines.</summary>
    public sealed record Wish(Guid OwnerId);
}
